using EdukateSimulation.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EdukateSimulation.Configuration
{
    public class CourseConfiguration : IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            builder.Property(c => c.Name).IsRequired().HasMaxLength(256);
            builder.Property(c => c.ImagePath).IsRequired().HasMaxLength(1024);
            builder.Property(c => c.Rating).IsRequired();

            builder.ToTable(options => {
                options.HasCheckConstraint("CK_Courses_Rating", "[Rating] between 0 and 5");

            });

            builder.HasOne(x => x.Teacher).WithMany(x => x.Courses).HasForeignKey(x => x.TeacherId).HasPrincipalKey(x => x.Id).OnDelete(DeleteBehavior.Cascade);
      
               
        }
    }
}
