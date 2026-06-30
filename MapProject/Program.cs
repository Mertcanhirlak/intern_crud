using Microsoft.EntityFrameworkCore;
using MapProject.Models; 

var builder = WebApplication.CreateBuilder(args);

// Controller desteğini ekliyoruz
builder.Services.AddControllers();

// Swagger (Görsel Arayüz) için gereken servisleri ekliyoruz
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); 

// Veritabanı ve PostGIS (NetTopologySuite) bağlantısı
builder.Services.AddDbContext<MapDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        o => o.UseNetTopologySuite() 
    ));

var app = builder.Build();

// Geliştirme ortamındaysak Swagger arayüzünü aktif et
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); 
}

// ŞİMDİLİK KAPATTIK: HTTP'den HTTPS'e yönlendirme yapmaya çalıştığı için konsolda uyarı veriyordu
// app.UseHttpsRedirection();

// Gelen istekleri Controller sınıflarımıza yönlendirir
app.MapControllers();

app.Run();