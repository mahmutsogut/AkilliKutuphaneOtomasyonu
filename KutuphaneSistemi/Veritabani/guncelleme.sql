-- Eski kurulumlarda da parola özetleri ve üye silme kuralı uygulanır.
ALTER TABLE hesap ALTER COLUMN parola TYPE TEXT;
ALTER TABLE odunc ALTER COLUMN uye_id DROP NOT NULL;

-- Üye silinirse ödünç kaydı kalır, yalnızca üye bağlantısı boşalır.
DO $$
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM pg_constraint
        WHERE conrelid = 'odunc'::regclass AND conname = 'odunc_uye_id_fkey' AND confdeltype = 'n'
    ) THEN
        ALTER TABLE odunc DROP CONSTRAINT IF EXISTS odunc_uye_id_fkey;
        ALTER TABLE odunc ADD CONSTRAINT odunc_uye_id_fkey
            FOREIGN KEY (uye_id) REFERENCES hesap(id) ON DELETE SET NULL;
    END IF;
END;
$$;

-- Açık ödüncü bulunan üye silinemez.
CREATE OR REPLACE FUNCTION fn_uyeyi_silmeyi_kontrol_et() RETURNS TRIGGER
LANGUAGE plpgsql AS $$
BEGIN
    IF EXISTS (SELECT 1 FROM odunc WHERE uye_id = OLD.id AND iade IS NULL) THEN
        RAISE EXCEPTION 'Üyenin iade edilmemiş kitabı var. Önce iadeyi alın.';
    END IF;
    RETURN OLD;
END;
$$;

DROP TRIGGER IF EXISTS trg_uye_silme_kontrol ON hesap;
CREATE TRIGGER trg_uye_silme_kontrol
BEFORE DELETE ON hesap
FOR EACH ROW EXECUTE FUNCTION fn_uyeyi_silmeyi_kontrol_et();

-- Ödünç verirken hesabın üye olduğunu da kontrol et.
CREATE OR REPLACE PROCEDURE odunc_ver(p_kitap_id INT, p_uye_id INT)
LANGUAGE plpgsql AS $$
DECLARE
    v_stok INT;
BEGIN
    PERFORM 1 FROM hesap WHERE id = p_uye_id AND rol = 'Uye' FOR UPDATE;
    IF NOT FOUND THEN
        RAISE EXCEPTION 'Geçerli bir üye seçin.';
    END IF;

    SELECT stok INTO v_stok FROM kitap WHERE id = p_kitap_id FOR UPDATE;
    IF v_stok IS NULL OR v_stok < 1 THEN
        RAISE EXCEPTION 'Bu kitaptan rafta kalmadı!';
    END IF;

    IF EXISTS (SELECT 1 FROM odunc WHERE kitap_id = p_kitap_id AND uye_id = p_uye_id AND iade IS NULL) THEN
        RAISE EXCEPTION 'Bu kitap zaten bu üyede ödünçte!';
    END IF;

    INSERT INTO odunc(kitap_id, uye_id, verilme, son_iade)
    VALUES (p_kitap_id, p_uye_id, CURRENT_DATE, CURRENT_DATE + 14);
END;
$$;
