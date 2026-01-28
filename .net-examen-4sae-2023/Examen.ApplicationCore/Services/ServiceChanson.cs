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
    public class ServiceChanson : Service<Chanson>, IServiceChanson

    {
        public ServiceChanson(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }

        public IEnumerable<Concert> GetConcerts(StyleMusical s)
        {
            return GetMany(p => p.StyleMusical == s)
                 .SelectMany(p => p.Artiste.Concerts);
        }

        public IEnumerable<string> GetTitres(Artiste a)
        {
            //return a.Chansons
            //    .Where(p=>p.DateSortie.Year - DateTime.Now.Year<2)
            //.OrderByDescending(p => p.VuesYoutube)
            //       //     .Take(5).Select(p => p.Titre);

            //       return GetMany
            //(p=>p.Artiste==a && p.DateSortie.Year 
            //- DateTime.Now.Year < 2)

            //      .OrderByDescending(p => p.VuesYoutube)
            //           .Take(5).Select(p => p.Titre);

            var query = from p in GetAll()
                        where p.Artiste == a && p.DateSortie.Year < DateTime.Now.Year + 2
                        orderby p.VuesYoutube descending
                        select p.Titre;
            return query.Take(5);

        }
    }
}
