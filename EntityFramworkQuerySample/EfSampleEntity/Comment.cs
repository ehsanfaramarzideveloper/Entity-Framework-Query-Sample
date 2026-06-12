namespace EfSampleEntity
{
    public class Comment
    {
        public int CommentId {  get; set; }
        public int CourseId { get; set; }
        public Course Course { get; set; }
        public string CourseBy {  get; set; }
        public string CourseText {  get; set; }
        public int StarCount {  get; set; }
        public bool IsAproove {  get; set; }
    }
}
