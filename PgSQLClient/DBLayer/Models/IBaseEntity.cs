namespace PgSQLClient.DBLayer.Models
{
    public interface IBaseEntity
    {
        public long id { get; set; }
        public DateTime createdAt { get; set; }
    }
}
