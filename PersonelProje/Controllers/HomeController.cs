using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonelProje.Models;


namespace PersonelProje.Controllers
{
    public class HomeController : Controller
    {
        private readonly VeriTabaniContext _db = new VeriTabaniContext();

        public IActionResult Index()
        {
            // Veritabaný yoksa oluþturur (Þifreyi doðru yazarsan burayý geçer)
            _db.Database.EnsureCreated();

            // Verileri çek
            var liste = _db.Personeller.ToList();

            // Eðer liste null ise boþ bir liste gönder ki sayfa patlamasýn
            if (liste == null)
            {
                liste = new List<Personel>();
            }

            return View(liste);
        }
        [HttpPost]
        public IActionResult PersonelEkle(Personel yeni)
        {
            if (yeni != null)
            {
                _db.Personeller.Add(yeni);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Sil(int id)
        {
            var kisi = _db.Personeller.Find(id);
            if (kisi != null)
            {
                _db.Personeller.Remove(kisi);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Guncelle(Personel p)
        {
            if (p != null)
            {
                var eskiVeri = _db.Personeller.Find(p.Id);
                if (eskiVeri != null)
                {
                    eskiVeri.Ad = p.Ad ?? "";
                    eskiVeri.Soyad = p.Soyad ?? "";
                    eskiVeri.Departman = p.Departman ?? "";
                    _db.SaveChanges();
                }
            }
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

    }
}