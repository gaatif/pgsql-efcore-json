namespace PgSQLClient.Util
{
    public class Constants
    {
        public static readonly string PgDBConnectionString = Environment.GetEnvironmentVariable("PgDBConnectionString", EnvironmentVariableTarget.Machine);
    }
}
