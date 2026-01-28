using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.ApplicationCore.Domain
{
    public class Patient
    {
        public NomComplet NomComplet { get; set; }
        [DataType(DataType.EmailAddress)]
        String AdresseEmail { get; set; }

        [Key]
        [StringLength(7)]
        public string CIN { get; set; }
        public DateTime DateTime { get; set; }
        
        public int NumDossier { get; set; }
        public int NumTel { get; set; }
       
        public virtual IList<Admission> Admissions { get; set; }
    }
}
