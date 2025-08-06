namespace DevTetsing.Models
{
    public class Books
    {
        public int id { get; set; }
        public string title { get; set; }
        public string description { get; set; }
        public string author { get; set; }
        public int category_id { get; set; }
        public string category_name { get; set; }
        public string create_by { get; set; }
    }
}
