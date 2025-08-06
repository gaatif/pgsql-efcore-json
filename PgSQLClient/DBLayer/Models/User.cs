namespace PgSQLClient.DBLayer.Models
{
    public class User : BaseEntity
    {
        public string fullname { get; set; }
        public string email { get; set; }
        public Address address { get; set; }
        public Address addressb { get; set; }     
    }

    public class Address
    {
        public string street { get; set; }
        public string city { get; set; }
        public string zipcode { get; set; }
    }
}
