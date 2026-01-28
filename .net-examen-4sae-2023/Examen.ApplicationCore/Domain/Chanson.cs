using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.ApplicationCore.Domain
{

    public enum StyleMusical
    {
        Classique,Pop,Rap,Rock
    }
    public class Chanson
    {
        public int ChansonId { get; set; }
        [DataType(DataType.Date)]
        public DateTime DateSortie { get; set; }
        public int Duree { get; set; }
        public StyleMusical StyleMusical { get; set; }
        [MinLength(3),MaxLength(12)]

        public string Titre { get; set; }
        [Range(0,int.MaxValue,ErrorMessage ="Invalid")]
        public int VuesYoutube { get; set; }
        public int ArtisteFk { get; set; }
        [ForeignKey("ArtisteFk")]
        public virtual Artiste Artiste { get; set; }
    }
}
