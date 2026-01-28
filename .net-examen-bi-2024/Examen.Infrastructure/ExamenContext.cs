
using Examen.ApplicationCore.Domain;
using Examen.Infrastructure.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examen.Infrastructure
{
    public class ExamenContext:DbContext
    {
        // les dbsets 
        public DbSet<Admission> admissions { get; set; }
        public DbSet<Clinique> cliniques { get; set; }
        public DbSet<Patient> patients { get; set; }
        public DbSet<Chambre> chambres { get; set; }
     

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseLazyLoadingProxies(); 

            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MSSQLLocalDB;
                       Initial Catalog= Examen2022;
                       Integrated Security=true;MultipleActiveResultSets=true");

            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CliniqueConfiguration());
            modelBuilder.ApplyConfiguration(new AdmissionConfiguration());


            // 2eme maniere de configuration de la classe complexe 

            //modelBuilder.Entity<Patient>().OwnsOne(p => p.NomComplet, full =>
            //{
            //    full.Property(p => p.Nom).IsRequired();
            //    full.Property(p => p.Prenom);

            //});

            //2eme maneire de configuration de table porteuse

            //modelBuilder.Entity<Admission>()
            //    .HasKey(p => new
            //    {
            //        p.PatientFK,
            //        p.ChambreFK,
            //        p.DateAdmission
            //    }
            //    );






        }
        protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
        {
            // changer toutes les attributs de type datatine en date
            //  configurationBuilder.Properties<DateTime>().HaveColumnType("Date");
            //changer toutes les attributs de type string a des longeures max 50
          //  configurationBuilder.Properties<String>().HaveMaxLength(50);

        }
    }
}
