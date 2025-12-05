using VetClinicApi.Models;
using Microsoft.EntityFrameworkCore;


namespace VetClinicApi.Data
{
    public class VetClinicContext : DbContext
    {
        public VetClinicContext(DbContextOptions<VetClinicContext> options)
            : base(options)
        {
        }

        public DbSet<VetDoctor> VetDoctors { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<PetProfile> PetProfiles { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // One Doctor → Many Pets
            modelBuilder.Entity<VetDoctor>()
                .HasMany(d => d.Pets)
                .WithOne(p => p.VetDoctor)
                .HasForeignKey(p => p.VetDoctorId)
                .OnDelete(DeleteBehavior.Cascade);

            // One Pet → One Profile
            modelBuilder.Entity<Pet>()
                .HasOne(p => p.PetProfile)
                .WithOne(pp => pp.Pet)
                .HasForeignKey<PetProfile>(pp => pp.PetId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
