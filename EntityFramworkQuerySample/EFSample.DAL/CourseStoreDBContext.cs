/*
 * توجه داشته باشید که استفاده از رشته اتصال
 * برای برقراری ارتباط میان دیتابیس و برنامه مستلزم استفاده از 
 * Conection String هست و استفاده از این منجر به استاتیک ذخیره شدن داده های ما
 * میشه استفاده از OnFonfigirotion… و برای تغیرر روش کار
 * مثلا اگر بخواهیم ببریم داده ها رو در UnitTest و یا سایر برنامه ها عملا کار نشدنی میشه، برای
 * رفع این وموضوع از یک سازنده
 * استفاده میکنیم مثل زیر 
 */
//توی انتی تی ها ما اطلاعات جدول Discount و جدول 
//واسط بین Course and Tag رو نیاوردیم میخواهیم در زمان 
//ساخت جداول بر اساس دیتاهایی که به برنامه دادیم
//ببینیم خودش برامون میسازه یا نه
using EfSampleEntity;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace EFSample.DAL
{
    public class CourseStoreDBContext:DbContext
    {
        public DbSet<Course>Courses { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<CourseTeacher>CourseTeachers { get; set; }
        public DbSet<Tag>Tags { get; set; }
        public DbSet<Comment>Comments { get; set; }
         public CourseStoreDBContext(DbContextOptions<CourseStoreDBContext> options)
          : base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }
       
    }
}
