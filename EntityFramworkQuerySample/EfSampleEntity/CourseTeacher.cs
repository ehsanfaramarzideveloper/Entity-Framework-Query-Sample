namespace EfSampleEntity
{
    //دقت کن که از کلاس teacher and Course ما یک مرجع 
    //به دلیل ارتباز با هم در این جدول ایجاد کردیم 
    public class CourseTeacher
    {
        public int CourseTeacherId { get; set; }
        public int CourseId { get; set; }
        public Course Course{get; set;}
        public int TeacherId { get; set; }
        public Teacher teacher { get; set; }
        public int SortOrder { get; set; }
    }

}
