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
    public class ServiceChmabre : Service<Chambre>,IServiceChambre
    {
        public ServiceChmabre(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public double PourcentageChambres(Clinique clinique)
        {
           return GetMany(p => p.CliniqueFK == clinique.CliniqueId && p.TypeChambre == TypeChambre.SIMPLE).Count()
            /     GetMany(p=>p.CliniqueFK.Equals(clinique.CliniqueId)).Count()*100;
        }

        public double recette(Clinique clinique, int Annee)
        {
            throw new NotImplementedException();
        }
    }
}
