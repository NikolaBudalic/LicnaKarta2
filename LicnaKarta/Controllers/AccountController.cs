using System.Linq;
using System.Web.Mvc;
using LicnaKarta.ViewModels;

namespace LicnaKarta.Controllers
{
    public class AccountController : Controller
    {
        private readonly RVS2026LicnaKartaV1Entities db =
            new RVS2026LicnaKartaV1Entities();

        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            Korisnik korisnik = db.Korisniks.FirstOrDefault(k =>
                k.KorisnickoIme == model.KorisnickoIme &&
                k.Sifra == model.Sifra);

            if (korisnik == null)
            {
                ModelState.AddModelError("", "Pogrešno korisničko ime ili lozinka.");
                return View(model);
            }

            Session["IDKorisnika"] = korisnik.IDKorisnika;
            Session["KorisnickoIme"] = korisnik.KorisnickoIme;
            Session["Ime"] = korisnik.Ime;
            Session["Prezime"] = korisnik.Prezime;
            Session["Uloga"] = korisnik.Uloga;

            return RedirectToAction("Index", "Zahtev");
        }

        public ActionResult Logout()
        {
            Session.Clear();
            Session.Abandon();

            return RedirectToAction("Login");
        }
    }
}