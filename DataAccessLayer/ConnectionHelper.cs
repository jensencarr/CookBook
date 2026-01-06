using System.Configuration;

namespace DataAccessLayer
{
    static internal class ConnectionHelper
    {
        internal static string ConnectionString
        {
            get
            {
                return ConfigurationManager.ConnectionStrings["CookBookConnectionString"].ConnectionString;
            }
        }
    }
}
