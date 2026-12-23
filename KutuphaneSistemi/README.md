# Kütüphane Sistemi

BMT-311 Veri Tabanı Yönetim Sistemleri dersi için C# (Windows Forms) ve PostgreSQL ile geliştirilmiş masaüstü kütüphane otomasyonu.

## Özellikler
- PostgreSQL bağlantısı (`Npgsql`) ve ilk açılışta otomatik veritabanı/tablo kurulumu
- Görevli ve Üye olmak üzere 2 kullanıcı rolü ve giriş ekranı
- Kitaplar, Yazarlar ve Üyeler için CRUD (Ekleme, Listeleme, Güncelleme, Silme)
- SQL tabanlı kitap/yazar arama, tür ve stok filtreleme
- `odunc_ver` saklı yordamı (Stored Procedure) ile 14 günlük ödünç verme
- `trg_odunc_stok_dusur` ve `trg_iade_islemleri` tetikleyicileri (Trigger) ile otomatik stok güncelleme ve günlük 5 TL gecikme cezası kaydı
- Parolalar PBKDF2-SHA256 ile özetlenerek saklanır.
- Açık ödüncü olan üye silinemez. Tüm kitapları iade edildikten sonra üye silinebilir. Ödünç ve iade kayıtları korunur, geçmişte üye adı “Silinmiş üye” görünür.

## Çalıştırma
1. PostgreSQL servisinin çalıştığından emin olun.
2. Proje klasörünü Visual Studio veya VS Code ile açıp `dotnet run` (veya `F5`) ile başlatın.
3. İlk açılışta `kutuphane_sistemi_v2` veritabanı otomatik oluşturulur. Şifreniz farklıysa açılan bağlantı ekranından kendi bilgilerinizi girebilirsiniz.
4. Önceki sürümün veritabanı varsa uygulama ilk açılışta gerekli değişiklikleri yapar ve eski parolaları özetler. Güncelleme için veritabanı sahibi veya tablo değiştirme yetkisi olan hesap kullanın. Önemli veriniz varsa önceden PostgreSQL yedeğini alın.

## Test Hesapları
- **Görevli:** `gorevli@kutuphane.test` / `1234`
- **Üye:** `uye@kutuphane.test` / `1234`
