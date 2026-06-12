 
using EFSample.DAL;
using Microsoft.EntityFrameworkCore;


var optionBuilder = new DbContextOptionsBuilder<CourseStoreDBContext>();
optionBuilder.UseSqlServer("Server=.;Initial Catalog=CourseDB;" +
    "Integrated Security=True;TrustServerCertificate=True;");

//optionBuilder.LogTo(Console.WriteLine);
CourseStoreDBContext ctx =new CourseStoreDBContext(optionBuilder.Options);
var Course = ctx.Courses.FirstOrDefault();
CourseStoreRepository repository=new CourseStoreRepository(ctx);
repository.CourseClientVSServer(); 