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
    public class ServicePatient : Service<Patient>, IServicePatient
    {
        public ServicePatient(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IList<NomComplet> occup(Chambre chambre, DateTime datedebut)
        {
            return (IList<NomComplet>)chambre.Admissions.Where(p => DateTime.Compare(p.DateAdmission, datedebut) > 0)
                .Select(p => p.Patient.NomComplet);
        }
        public Double recette(Clinique clinique,int Annee )
        {
            return Annee;
          /*  return GetMany(p=>p.DateAdmission.Year==Annee)&&
                p.Chambre.CliniqueFK==clinique.CliniqueId)
                .Sum(p=>p.Chambre.Prix*p.Nbjours)
       */
            }
    }
}
