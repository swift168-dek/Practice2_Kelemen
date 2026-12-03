
// Створення об'єкта для налаштування вебзастосунку
var builder = WebApplication.CreateBuilder(args);

// Додавання підтримки Razor Pages
builder.Services.AddRazorPages();

// Створення вебзастосунку
var app = builder.Build();

// Перевірка режиму роботи застосунку
if (!app.Environment.IsDevelopment())
{
    // Налаштування сторінки обробки помилок
    app.UseExceptionHandler("/Error");

    // Увімкнення захисту HSTS
    app.UseHsts();
}

// Перенаправлення з HTTP на HTTPS
app.UseHttpsRedirection();

// Увімкнення маршрутизації
app.UseRouting();

// Увімкнення авторизації
app.UseAuthorization();

// Підключення статичних файлів CSS, JS та зображень
app.MapStaticAssets();

// Підключення маршрутів Razor Pages
app.MapRazorPages()
    // Підключення статичних ресурсів до сторінок
    .WithStaticAssets();

// Створення кінцевої точки для перевірки сервера
app.MapGet("/ping", () => "Pong! Сервер працює");

// Запуск вебзастосунку
app.Run();
