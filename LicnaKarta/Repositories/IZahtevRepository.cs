using System.Collections.Generic;

namespace LicnaKarta.Repositories
{
    public interface IZahtevRepository
    {
        List<Zahtev> DajSve();

        Zahtev DajPoId(int id);

        void Dodaj(Zahtev zahtev);

        void Izmeni(Zahtev zahtev);

        void Obrisi(int id);
    }
}