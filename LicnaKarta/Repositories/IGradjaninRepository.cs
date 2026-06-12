using System.Collections.Generic;

namespace LicnaKarta.Repositories
{
    public interface IGradjaninRepository
    {
        List<Gradjanin> DajSve();
        Gradjanin DajPoJMBG(string jmbg);
        void Dodaj(Gradjanin gradjanin);
        void Izmeni(Gradjanin gradjanin);
        void Obrisi(string jmbg);
    }
}