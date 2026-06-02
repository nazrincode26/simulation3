namespace simulation3.Models
{
    public class Member:BaseEntity
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string SurName { get; set; }
        public string ImageUrl { get; set; }
        public int PositionId {  get; set; }
        public Position Position { get; set; }
    }
}
