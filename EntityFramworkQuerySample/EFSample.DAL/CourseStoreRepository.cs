

using EfSampleEntity;
using Microsoft.EntityFrameworkCore;
using System.Xml.Linq;
//Egare Loading رو چک میکنیم با Include and ThenInclude
namespace EFSample.DAL
{
    public class CourseStoreRepository
    {
        private readonly CourseStoreDBContext _courseStoreDBContext;
        private object _courseStoreDbContext;

        public CourseStoreRepository(CourseStoreDBContext courseStoreDBContext)
        {
            _courseStoreDBContext = courseStoreDBContext;
        }
        public void PrintCourseAndTeachers()
        {
            var result = _courseStoreDBContext.Courses
                .Include(c => c.CourseTeachers).ThenInclude(c => c.teacher).ToList();
            foreach(var course in result)
            {
                Console.WriteLine($"Course:{course.Name}");
                foreach(var teacher in course.CourseTeachers)
                {
                    Console.WriteLine($"\t\t{teacher.teacher.FirstName} {teacher.teacher.LastName}");
                }
            }
        }
        public void PrintCourseAndTeachersAndTags()
        {
            var result = _courseStoreDBContext.Courses.
                Include(c => c.CourseTeachers.OrderBy(x=>x.SortOrder)).ThenInclude(t => t.teacher).
                Include(c => c.Tags.Take(3)).ToList();
            foreach(var course in result) 
            {
                Console.WriteLine($"Course:{course.Name}");
                foreach(var teacher in course.CourseTeachers)
                {
                    Console.WriteLine($"\t\t{teacher.teacher.FirstName}.{teacher.teacher.LastName}");
                }
                foreach(var item in course.Tags)
                {
                    Console.WriteLine($"Tage:{item.Name}");
                }
            }
        }
        //حالا با Explicit Loading and Collection & Refrence
        public void PrintAndCourseAndTeacherExplicit()
        {
            var result=_courseStoreDBContext.Courses.ToList();
            foreach (var course in result)
            {
                Console.WriteLine($"Course:{course.Name}");
                _courseStoreDBContext.Entry(course).Collection(c => c.CourseTeachers).Load();
                foreach(var courseTeacher in course.CourseTeachers)
                {
                    _courseStoreDBContext.Entry(courseTeacher).Reference(c=>c.teacher).Load();
                    Console.WriteLine($"\t\t{courseTeacher.teacher.FirstName} {courseTeacher.teacher.LastName}");
                }
            }
        }
        //حالا با Select Loading و کلاس DTO کار میکنیم 
        public void CourseShortInfo()
        {
            var result = _courseStoreDBContext.Courses.Select(x => new CourseShortInfoDTO
            {
                Name = x.Name,
                Id = x.CourseId
            });
            foreach(var course in result)
            {
                Console.WriteLine($"Id:{course.Id} Course:{course.Name}");
            }
        }
        public void CourseClientVSServer()
        {
            var result = _courseStoreDBContext.Courses.Include(c => c.Tags).Select(c => new
            {
                c.CourseId,
                c.Name,
                c.StartDate,
                Tags = String.Join(',', c.Tags.Select(t => t.Name))
            });
            foreach (var course in result)
            {
                Console.WriteLine($"{course.Name}:{course.Tags}");
            }
        }
    }
}
