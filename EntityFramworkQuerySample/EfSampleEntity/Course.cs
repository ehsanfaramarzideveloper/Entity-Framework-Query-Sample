namespace EfSampleEntity
{
    //آی کالکشن به خاطر فرایند این کلود که میتونه سورت و مرتب کنه 
    public class Course
    {
        public int CourseId {  get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Price {  get; set; }
        public DateTime StartDate {  get; set; }
        public ICollection<CourseTeacher> CourseTeachers { get; set; }
        public ICollection<Tag> Tags { get; set; }
        public ICollection<Comment> Comments { get; set; }
        public Discount Discount { get; set; }
    }

}
