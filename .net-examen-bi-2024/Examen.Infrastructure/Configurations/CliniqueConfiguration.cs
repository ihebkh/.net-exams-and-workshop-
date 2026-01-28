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
    public class CliniqueConfiguration : IEntityTypeConfiguration<Clinique>
    {
        //configuration many to one entre clinque et chamrbres 
        public void Configure(EntityTypeBuilder<Clinique> builder)
        {
            builder.HasMany(p=>p.Chambres)
                .WithOne(p => p.Clinique)
                .HasForeignKey(p=>p.CliniqueFK)
                .OnDelete(DeleteBehavior.Restrict);


        }            
    }
}
