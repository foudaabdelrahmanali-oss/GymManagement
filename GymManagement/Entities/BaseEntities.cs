namespace GymManagement.Entities
{
    public class BaseEntities<TKey>
    {
        public TKey Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatAt { get; set; }
    }
}
