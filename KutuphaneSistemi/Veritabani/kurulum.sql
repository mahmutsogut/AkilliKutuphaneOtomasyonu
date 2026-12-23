-- Tablolar
CREATE TABLE IF NOT EXISTS yazar (
    id SERIAL PRIMARY KEY,
    ad VARCHAR(100) NOT NULL
);

CREATE TABLE IF NOT EXISTS kitap (
    id SERIAL PRIMARY KEY,
    ad VARCHAR(150) NOT NULL,
    yazar_id INT NOT NULL REFERENCES yazar(id),
    tur VARCHAR(50) NOT NULL,
    stok INT NOT NULL DEFAULT 1 CHECK (stok >= 0)
);

CREATE TABLE IF NOT EXISTS hesap (
    id SERIAL PRIMARY KEY,
    ad VARCHAR(100) NOT NULL,
    eposta VARCHAR(150) NOT NULL UNIQUE,
    parola TEXT NOT NULL,
    rol VARCHAR(20) NOT NULL CHECK (rol IN ('Gorevli', 'Uye'))
);

CREATE TABLE IF NOT EXISTS odunc (
    id SERIAL PRIMARY KEY,
    kitap_id INT NOT NULL REFERENCES kitap(id),
    uye_id INT REFERENCES hesap(id) ON DELETE SET NULL,
    verilme DATE NOT NULL DEFAULT CURRENT_DATE,
    son_iade DATE NOT NULL,
    iade DATE NULL
);

CREATE TABLE IF NOT EXISTS iade_hareketi (
    odunc_id INT PRIMARY KEY REFERENCES odunc(id),
    geciken_gun INT NOT NULL DEFAULT 0,
    ceza_tutari NUMERIC(10,2) NOT NULL DEFAULT 0,
    kayit_zamani TIMESTAMP NOT NULL DEFAULT NOW()
);

-- Ödünç verme prosedürü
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

-- Ödünç verilince stoğu düşüren trigger
CREATE OR REPLACE FUNCTION fn_odunc_stok_dusur() RETURNS TRIGGER
LANGUAGE plpgsql AS $$
BEGIN
    UPDATE kitap SET stok = stok - 1 WHERE id = NEW.kitap_id;
    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_odunc_stok_dusur ON odunc;
CREATE TRIGGER trg_odunc_stok_dusur
AFTER INSERT ON odunc
FOR EACH ROW
EXECUTE FUNCTION fn_odunc_stok_dusur();

-- İade alınınca stoğu artıran ve gecikme cezası kaydeden trigger
CREATE OR REPLACE FUNCTION fn_iade_islemleri() RETURNS TRIGGER
LANGUAGE plpgsql AS $$
DECLARE
    v_geciken INT := 0;
    v_ceza NUMERIC(10,2) := 0;
BEGIN
    UPDATE kitap SET stok = stok + 1 WHERE id = NEW.kitap_id;

    IF NEW.iade > NEW.son_iade THEN
        v_geciken := NEW.iade - NEW.son_iade;
        v_ceza := v_geciken * 5.00;
    END IF;

    INSERT INTO iade_hareketi(odunc_id, geciken_gun, ceza_tutari, kayit_zamani)
    VALUES (NEW.id, v_geciken, v_ceza, NOW())
    ON CONFLICT (odunc_id) DO NOTHING;

    RETURN NEW;
END;
$$;

DROP TRIGGER IF EXISTS trg_iade_islemleri ON odunc;
CREATE TRIGGER trg_iade_islemleri
AFTER UPDATE OF iade ON odunc
FOR EACH ROW
WHEN (OLD.iade IS NULL AND NEW.iade IS NOT NULL)
EXECUTE FUNCTION fn_iade_islemleri();

-- Örnek veriler
INSERT INTO yazar(ad) VALUES
 ('Sabahattin Ali'),
 ('Halide Edib Adıvar'),
 ('Ahmet Hamdi Tanpınar'),
 ('Sait Faik Abasıyanık'),
 ('Reşat Nuri Güntekin'),
 ('Fyodor Dostoyevski'),
 ('Frank Herbert'),
 ('J. R. R. Tolkien'),
 ('Stefan Zweig'),
 ('Franz Kafka'),
 ('Yaşar Kemal'),
 ('Oğuz Atay'),
 ('Peyami Safa'),
 ('George Orwell'),
 ('Isaac Asimov'),
 ('Jules Verne'),
 ('Victor Hugo'),
 ('Agatha Christie');

INSERT INTO kitap(ad, yazar_id, tur, stok) VALUES
 ('Kürk Mantolu Madonna', 1, 'Roman', 8),
 ('Kuyucaklı Yusuf', 1, 'Roman', 6),
 ('Sinekli Bakkal', 2, 'Roman', 5),
 ('Saatleri Ayarlama Enstitüsü', 3, 'Roman', 7),
 ('Huzur', 3, 'Roman', 4),
 ('Semaver', 4, 'Öykü', 9),
 ('Çalıkuşu', 5, 'Roman', 10),
 ('Suç ve Ceza', 6, 'Roman', 11),
 ('Karamazov Kardeşler', 6, 'Roman', 5),
 ('Dune', 7, 'Bilimkurgu', 6),
 ('Hobbit', 8, 'Fantastik', 8),
 ('Yüzüklerin Efendisi', 8, 'Fantastik', 7),
 ('Satranç', 9, 'Öykü', 12),
 ('Dönüşüm', 10, 'Öykü', 9),
 ('İnce Memed', 11, 'Roman', 10),
 ('Tutunamayanlar', 12, 'Roman', 6),
 ('Bir Bilim Adamının Romanı', 12, 'Biyografi', 5),
 ('Dokuzuncu Hariciye Koğuşu', 13, 'Roman', 7),
 ('1984', 14, 'Bilimkurgu', 11),
 ('Hayvan Çiftliği', 14, 'Roman', 10),
 ('Ben, Robot', 15, 'Bilimkurgu', 8),
 ('Denizler Altında 20 Bin Fersah', 16, 'Macera', 7),
 ('Sefiller', 17, 'Roman', 6),
 ('Şark Ekspresinde Cinayet', 18, 'Polisiye', 8);

INSERT INTO hesap(ad, eposta, parola, rol) VALUES
 ('Kütüphane Görevlisi', 'gorevli@kutuphane.test', 'pbkdf2-sha256$210000$GcpqvwR6/e57B2w08Eik/w==$k5PBUcf6I5KIwX3w/3weSNrhXwRFhtu5MrGZARKr4/4=', 'Gorevli'),
 ('Deniz Yılmaz', 'uye@kutuphane.test', 'pbkdf2-sha256$210000$uWp7+KtmZKEkrfse2eaiNw==$+21vY3HfUAHWVY32x5OqMphfdeceB+/ipNtyBOVE6IQ=', 'Uye'),
 ('Ece Kaya', 'ece@kutuphane.test', 'pbkdf2-sha256$210000$XiBG+68/S18xA6eSQI8iSA==$cJ3cCBUnmwgiR8XOhdR+U5s9gB7hz2BuKhzqsp5wzpE=', 'Uye'),
 ('Mert Aydın', 'mert@kutuphane.test', 'pbkdf2-sha256$210000$7krquwamtitSHTzIKEnK4g==$mGUUcXQkKdqOKzJ6UU/Zv10onOMiCSe5iRf9ztP2cws=', 'Uye');

-- Örnek ödünç kayıtları
INSERT INTO odunc(kitap_id, uye_id, verilme, son_iade) VALUES
 (3, 2, CURRENT_DATE - 16, CURRENT_DATE - 2),
 (10, 3, CURRENT_DATE - 5, CURRENT_DATE + 9),
 (19, 4, CURRENT_DATE - 19, CURRENT_DATE - 5);
