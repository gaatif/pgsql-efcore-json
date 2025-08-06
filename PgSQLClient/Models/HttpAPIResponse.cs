using Newtonsoft.Json;

namespace PgSQLClient.Models
{
    public class HttpAPIResponse
    {
        public string status { get; set; }
        public string message { get; set; }
        public object? data { get; set; }

        public override string ToString()
        {
            return JsonConvert.SerializeObject(this);
        }
    }
}
