

using EFSample.DAL;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/*
 * ابزارهایی در محیط توسعه وجود دارند که فقط در زمان Develop مورد استفاده قرار میگیرند که اصطلاحا بهش میگیم ابزار های 
 * Designe Time مثل نمونه IDesignTimeDbContextFactory
 */
namespace EFSample.UI
{
    public class CourseStoreContextFactory : IDesignTimeDbContextFactory<CourseStoreDBContext>
    {
        public CourseStoreDBContext CreateDbContext(string[] args)
        {
            var optionBuilder = new DbContextOptionsBuilder<CourseStoreDBContext>();
            optionBuilder.UseSqlServer("Server=.;Initial Catalog=CourseDB;" +
                "Integrated Security=True;TrustServerCertificate=True;");

            CourseStoreDBContext ctx = new CourseStoreDBContext(optionBuilder.Options);
            return ctx;
        }
    }
}
