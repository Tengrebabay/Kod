# 📚 Kitap Okuma Takip Uygulaması

.NET MAUI + ASP.NET Core + SQLite ile yapılmış modern bir kitap okuma takip uygulaması.

## Özellikler

✅ Google ile giriş
✅ Kitap ekleme ve yönetme
✅ Okuma ilerlemesi takibi
✅ Haftalık istatistikler ve grafikler
✅ Liderlik tablosu
✅ Dark mode desteği
✅ Cross-platform (Android, iOS, Masaüstü)

## Teknolojiler

- **Frontend:** .NET MAUI (C# + XAML)
- **Backend:** ASP.NET Core
- **Database:** SQLite
- **Auth:** Google Firebase
- **Architecture:** MVVM

## Kurulum

### Backend
```bash
cd BookTracker.API
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

### Frontend
```bash
cd BookTracker.Mobile
dotnet build -t:Run -f net8.0-android
```

## API Endpoints

- `POST /api/auth/google-login` - Google ile giriş
- `GET /api/books/user/{userId}` - Kullanıcı kitapları
- `POST /api/books/add` - Kitap ekle
- `POST /api/readingprogress/add` - Okuma ilerlemesi ekle
- `GET /api/readingprogress/weekly/{userId}` - Haftalık istatistikler
- `GET /api/leaderboard/weekly` - Liderlik tablosu