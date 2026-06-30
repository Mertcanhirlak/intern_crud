using MapProject.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
// WKT Okuma ve Yazma işlemleri için gerekli kütüphane
using NetTopologySuite.IO; 

namespace MapProject.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly MapDbContext _context;

    public LocationsController(MapDbContext context)
    {
        _context = context;
    }

    // 1. Görev: Geometriden Enlem ve Boylama (X, Y) Çevirme İşlemi
    [HttpGet]
    public async Task<IActionResult> GetLocations()
    {
        var locations = await _context.Locations.ToListAsync();

        var result = locations.Select(loc => new
        {
            Id = loc.Id,
            Name = loc.Name,
            X = loc.Coordinates?.X, // Geometriden X'i (Boylam) çıkarıyoruz
            Y = loc.Coordinates?.Y  // Geometriden Y'yi (Enlem) çıkarıyoruz
        });

        return Ok(result);
    }

    // 2. Görev: Backend veriyi alıp WKT'ye çevirecek ve DB'ye öyle yazacak
    [HttpPost]
    public async Task<IActionResult> AddLocationWithWkt([FromBody] LocationCreateDto request)
    {
        // A) Backend veriyi alır ve WKT formatında bir string'e çevirir (Örn: "POINT(32.85 39.92)")
        // Nokta (.) virgül karışıklığını önlemek için InvariantCulture kullanıyoruz
        string wktString = $"POINT({request.X.ToString(System.Globalization.CultureInfo.InvariantCulture)} {request.Y.ToString(System.Globalization.CultureInfo.InvariantCulture)})";

        // B) Hazırladığımız WKT string'ini okuyup geometri nesnesine dönüştürüyoruz
        var wktReader = new WKTReader();
        var geometry = wktReader.Read(wktString);
        
        // C) Koordinat sistemimizi (WGS84 - GPS) belirtiyoruz
        geometry.SRID = 4326; 

        // Veritabanı objemizi hazırlıyoruz
        var newLocation = new Location
        {
            Name = request.Name,
            // Geometriyi Point tipine cast ederek (dönüştürerek) atıyoruz
            Coordinates = (NetTopologySuite.Geometries.Point)geometry 
        };

        // D) Veritabanına yazıyoruz
        _context.Locations.Add(newLocation);
        await _context.SaveChangesAsync();

        return Ok(new 
        { 
            Message = "Lokasyon WKT çevrimiyle başarıyla eklendi!", 
            GeneratedWKT = wktString, // Test ederken Swagger'da ürettiğimiz WKT'yi de görelim
            LocationId = newLocation.Id 
        });
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateLocation(int id, [FromBody] LocationCreateDto request)
    {
        // 1. Veritabanından o ID'ye ait kaydı bul
        var location = await _context.Locations.FindAsync(id);
        if (location == null)
        {
            return NotFound(new { Message = "Güncellenecek lokasyon bulunamadı." });
        }

        // 2. İsmi güncelle
        location.Name = request.Name;

        // 3. Gelen yeni X ve Y değerlerinden tekrar WKT oluştur ve NTS Point nesnesine çevir
        string wktString = $"POINT({request.X.ToString(System.Globalization.CultureInfo.InvariantCulture)} {request.Y.ToString(System.Globalization.CultureInfo.InvariantCulture)})";
        var wktReader = new WKTReader();
        var geometry = wktReader.Read(wktString);
        geometry.SRID = 4326;

        location.Coordinates = (NetTopologySuite.Geometries.Point)geometry;

        // 4. Veritabanını güncelle ve kaydet
        _context.Locations.Update(location);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Lokasyon başarıyla güncellendi!" });
    }
    
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteLocation(int id)
    {
        // 1. Veritabanından o ID'ye ait kaydı bul
        var location = await _context.Locations.FindAsync(id);
        if (location == null)
        {
            return NotFound(new { Message = "Silinecek lokasyon bulunamadı." });
        }

        // 2. Kaydı sil ve değişiklikleri kaydet
        _context.Locations.Remove(location);
        await _context.SaveChangesAsync();

        return Ok(new { Message = "Lokasyon başarıyla silindi!" });
    }
}

public class LocationCreateDto
{
    public required string Name { get; set; }
    public double X { get; set; } 
    public double Y { get; set; } 
}