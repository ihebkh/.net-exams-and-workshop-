using AM.ApplicationCore.Interfaces;
using Examen.ApplicationCore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.ApplicationCore.Interfaces
{
    public interface IProduitService:IService<Produit>
    {
        IEnumerable<Fournisseur> GetFournissesByCategorie(Categorie cat);
        IEnumerable<Chimique> Get5Chimiques();
        Double MoyennePrix(Categorie cat);
    }

}
