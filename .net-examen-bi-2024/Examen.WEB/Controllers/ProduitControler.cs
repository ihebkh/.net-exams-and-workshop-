using Examen.ApplicationCore.Domain;
using Examen.ApplicationCore.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Examen.WEB.Controllers
{
    public class ProduitControler : Controller
    {
        IProduitService sp;
        ICategorieService sc;
        //injection par constructeur : click droite sur les deux lignes pres  e t quick action generate constructeur
        public ProduitControler(IProduitService sp, ICategorieService sc)
        {
            this.sp = sp;
            this.sc = sc;
        }


        // GET: ProduitControler
        public ActionResult Index(string? Name)

        {
            if(Name == null)
            return View(sp.GetAll());
            return View(sp.GetMany(p => p.Nom.Equals(Name)));
        }

        // GET: ProduitControler/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: ProduitControler/Create
        public ActionResult Create()
        {
            ViewBag.CategorieList = new SelectList(sc.GetAll(), "Id", "Nom");

            return View();
        }

        // POST: ProduitControler/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Produit produit)
        {
            try
            {
                sp.Add(produit);
                sp.Commit();
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ProduitControler/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ProduitControler/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ProduitControler/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ProduitControler/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
