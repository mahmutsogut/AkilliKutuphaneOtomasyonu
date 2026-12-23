# Kütüphane Otomasyonu

BMT-311 Veri Tabanı Yönetim Sistemleri dersi için C# (Windows Forms) ve PostgreSQL ile geliştirdiğim masaüstü uygulaması.

Üyeler kitap arayabilir, raftaki kitapları 14 günlüğüne ödünç alabilir ve iade tarihlerini görebilir. Görevliler kitap, yazar ve üye kayıtlarını yönetebilir, iadeleri alabilir ve geciken kitapları takip edebilir.

## Çalıştırma

1. Windows'ta .NET 8 SDK ve PostgreSQL kurulu olmalı. PostgreSQL servisini başlatın.
2. Visual Studio'da `KutuphaneSistemi/KutuphaneSistemi.sln` dosyasını açıp **F5**'e basın.
3. Bağlantı ekranında kendi PostgreSQL kullanıcı adınızı ve parolanızı girip **Bağlan**'a tıklayın. İlk açılışta veritabanı ve örnek kayıtlar otomatik oluşturulur. Bunun için hesabın veritabanı oluşturma yetkisi olmalıdır.

## Örnek hesaplar

Kütüphane giriş ekranında iki hesabın da başlangıç parolası `1234`'tür.

- Görevli — `gorevli@kutuphane.test`
- Üye — `uye@kutuphane.test`
