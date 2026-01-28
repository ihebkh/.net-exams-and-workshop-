using AM.ApplicationCore.Interfaces;
using Examen.ApplicationCore.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.ApplicationCore.Interfaces
{
    public interface IServiceChambre:IService<Chambre>
    {
        Double PourcentageChambres(Clinique clinique);
        Double recette(Clinique clinique, int Annee);

    }
}
