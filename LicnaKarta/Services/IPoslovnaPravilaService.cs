using System;

namespace LicnaKarta.Services
{
    public interface IPoslovnaPravilaService
    {
        int DajStarosnuGranicu();

        bool DaLiJeMaloletan(DateTime datumRodjenja);

        bool DaLiSuPotrebniPodaciRoditelja(DateTime datumRodjenja);
    }
}