using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace LicnaKarta.Repositories
{
    public class ZahtevRepository : IZahtevRepository
    {
        private readonly RVS2026LicnaKartaV1Entities db;

        public ZahtevRepository()
        {
            db = new RVS2026LicnaKartaV1Entities();
        }

        public List<Zahtev> DajSve()
        {
            return db.Zahtevs
                     .Include(z => z.Gradjanin)
                     .ToList();
        }

        public Zahtev DajPoId(int id)
        {
            return db.Zahtevs
                     .Include(z => z.Gradjanin)
                     .FirstOrDefault(z => z.IDZahteva == id);
        }

        public void Dodaj(Zahtev zahtev)
        {
            db.Zahtevs.Add(zahtev);
            db.SaveChanges();
        }

        public void Izmeni(Zahtev zahtev)
        {
            db.Entry(zahtev).State = EntityState.Modified;
            db.SaveChanges();
        }

        public void Obrisi(int id)
        {
            Zahtev zahtev = db.Zahtevs.Find(id);

            if (zahtev != null)
            {
                db.Zahtevs.Remove(zahtev);
                db.SaveChanges();
            }
        }
    }
}