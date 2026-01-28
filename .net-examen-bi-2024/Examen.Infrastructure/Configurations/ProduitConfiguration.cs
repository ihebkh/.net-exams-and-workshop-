using Examen.ApplicationCore.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Infrastructure.Configurations
{
    public class ProduitConfiguration : IEntityTypeConfiguration<Produit>
    {
        public void Configure(EntityTypeBuilder<Produit> builder)
        {
            //2eme configuration de la cle etragere
            /*  builder.HasOne(p=>p.Categorie)
                    .WithMany(p=>p.Produits)
                    .HasForeignKey(p=>p.CategorieFK)
                    .OnDelete(DeleteBehavior.Restrict);
           */
            builder.HasMany(p => p.Fournisseurs)
                    .WithMany(p => p.Produits)
                    .UsingEntity(p => p.ToTable("Facture"));
          // TPH
            builder.HasDiscriminator<Char>("TypeProduit")
                    .HasValue<Produit>('P')
                     .HasValue<Biologie>('B')
                      .HasValue<Chimique>('c');
        }
     
    }
}
