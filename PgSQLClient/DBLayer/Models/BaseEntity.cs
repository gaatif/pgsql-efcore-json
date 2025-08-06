namespace PgSQLClient.DBLayer.Models
{
    public class BaseEntity : IBaseEntity
    {
        public long id { get; set; }
        public DateTime createdAt { get; set; }
    }
}
