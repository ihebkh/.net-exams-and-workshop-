using AM.ApplicationCore.Interfaces;
using AM.ApplicationCore.Services;
using Examen.ApplicationCore.Domain;
using Examen.ApplicationCore.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.ApplicationCore.Services
{
    public class ServiceProduit : Service<Produit>, IProduitService
    {
        public ServiceProduit(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IEnumerable<Chimique> Get5Chimiques()
        {
          return GetAll().OfType<Chimique>().OrderBy(p=>p.Price).Take(5);
        }

        public IEnumerable<Fournisseur> GetFournissesByCategorie(Categorie cat)
        {
            return cat.Produits.SelectMany(p => p.Fournisseurs);
    

        }

        public double MoyennePrix(Categorie c)
        {
            return GetAll().OfType<Biologie>().Where(p => p.Categorie.Equals(c))
                .Average(p => p.Price);
            
        }
    }
}
