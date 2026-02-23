# ✓ Todo App — .NET MVC

ASP.NET Core MVC, HTML, CSS ve JavaScript ile geliştirilmiş Todo uygulaması.

## Özellikler

- Görev ekleme
- Görev tamamlama / geri alma
- Görev silme
- Tamamlananları toplu temizleme
- Filtreleme: Tümü / Aktif / Tamamlananlar
- İstatistik sayaçları

## Teknolojiler

| Katman | Teknoloji |
|--------|-----------|
| Backend | ASP.NET Core MVC (.NET 10) |
| Frontend | Razor Views, Bootstrap 5, CSS3, JavaScript |
| Mimari | MVC + Service katmanı |
| Veri saklama | Bellek içi liste (Singleton servis) |

## Proje Yapısı

```
netMvcTodo/
├── Controllers/
│   └── TodoController.cs      # HTTP isteklerini yönetir
├── Models/
│   └── TodoItem.cs            # Veri modeli
├── Services/
│   └── TodoService.cs         # İş mantığı katmanı
├── Views/
│   ├── Todo/
│   │   └── Index.cshtml       # Ana sayfa (Razor View)
│   └── Shared/
│       └── _Layout.cshtml     # Ortak sayfa şablonu
├── wwwroot/
│   ├── css/site.css           # Özel stiller
│   └── js/todo.js             # JavaScript
└── Program.cs                 # Uygulama başlangıç noktası
```

## Çalıştırma

```bash
dotnet run --project netMvcTodo/netMvcTodo.csproj
```

Tarayıcıda `http://localhost:5149` adresine gidin.

## MVC Mimarisi

- **Model**: Verinin şeklini tanımlar (`TodoItem.cs`)
- **View**: Kullanıcı arayüzünü oluşturur (`.cshtml` dosyaları)
- **Controller**: İstekleri alır, servisi çağırır, view'a veri gönderir
