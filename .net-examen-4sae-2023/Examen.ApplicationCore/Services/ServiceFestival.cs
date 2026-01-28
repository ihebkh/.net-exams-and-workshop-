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
    public class ServiceFestival : Service<Festival>, IServiceFestival
    {
        public ServiceFestival(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public double PlusHautCachet(Festival F)
        {
            return F.Concerts
                .Where(p => p.DateConcert.Year == DateTime.Now.Year)
                 .Max(p => p.Cachet);
        }
    }
}
