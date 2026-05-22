# 📡 REST API Endpoints

## Books

### Kitapları Getir
```
GET /api/books/user/{userId}
```

### Kitap Ekle
```
POST /api/books/add
Body: { userId, title, author, totalPages, coverImageUrl }
```

## Reading Progress

### Okuma Ilerlemesi Ekle
```
POST /api/readingprogress/add
Body: { userId, bookId, pagesRead }
```