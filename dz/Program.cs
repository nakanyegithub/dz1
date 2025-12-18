using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddTransient<RandomNumberService>();

var app = builder.Build();


app.MapGet("/", (RandomNumberService service) =>
{
    return Results.Text($@"
    <!DOCTYPE html>
    <html>
    <head>
        <title>Главная страница</title>
        <style>
            body {{ font-family: Arial, sans-serif; padding: 20px; }}
            .number {{ 
                font-size: 48px; 
                color: blue; 
                font-weight: bold;
                margin: 20px 0;
            }}
            a {{ 
                display: inline-block; 
                margin-top: 20px; 
                padding: 10px 20px; 
                background: #007bff; 
                color: white; 
                text-decoration: none;
                border-radius: 5px;
            }}
        </style>
    </head>
    <body>
        <h1>Главная страница</h1>
        <p>Случайное число на этой странице:</p>
        <div class='number'>{service.Number}</div>
        <p>ID сервиса: {service.Id}</p>
        <a href='/test'>Перейти на страницу /test</a>
        <br>
        <small>Обнови страницу (F5) чтобы увидеть новое число</small>
    </body>
    </html>", "text/html");
});


app.MapGet("/test", (RandomNumberService service) =>
{
    return Results.Text($@"
    <!DOCTYPE html>
    <html>
    <head>
        <title>Тестовая страница</title>
        <style>
            body {{ font-family: Arial, sans-serif; padding: 20px; }}
            .number {{ 
                font-size: 48px; 
                color: red; 
                font-weight: bold;
                margin: 20px 0;
            }}
            a {{ 
                display: inline-block; 
                margin-top: 20px; 
                padding: 10px 20px; 
                background: #28a745; 
                color: white; 
                text-decoration: none;
                border-radius: 5px;
            }}
        </style>
    </head>
    <body>
        <h1>Тестовая страница (/test)</h1>
        <p>Случайное число на этой странице:</p>
        <div class='number'>{service.Number}</div>
        <p>ID сервиса: {service.Id}</p>
        <a href='/'>Вернуться на главную</a>
        <br>
        <small>Обнови страницу (F5) чтобы увидеть новое число</small>
    </body>
    </html>", "text/html");
});

app.Run();


public class RandomNumberService
{
    public int Number { get; }
    public Guid Id { get; }  

    
    public RandomNumberService()
    {
        Random rnd = new Random();
        Number = rnd.Next(1, 101);  
        Id = Guid.NewGuid();  
        Console.WriteLine($"Создан новый RandomNumberService. ID: {Id}, Число: {Number}");
    }
}