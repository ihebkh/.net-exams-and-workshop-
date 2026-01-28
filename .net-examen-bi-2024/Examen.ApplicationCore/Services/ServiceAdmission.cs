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
    public class ServiceAdmission : Service<Admission>, IServiceAdmission
    {
        public ServiceAdmission(IUnitOfWork unitOfWork) : base(unitOfWork)
        {
        }
    }
}
