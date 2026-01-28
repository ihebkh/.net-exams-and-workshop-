using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.ApplicationCore.Domain
{
    public class Artiste
    {
        public int ArtisteId { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        [NotMapped]
        public string NomComplet { get { return Nom + "" + Prenom; } }
        public string Contact { get; set; }
        public string Nationalite { get; set; }
        public DateTime DateNaissance  { get; set; }
        public virtual IList<Concert> Concerts { get; set; }
        public virtual IList<Chanson> Chansons { get; set; }
    }
}
