using Dapper;
using DomainModel.Models;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class IngredientsDataAccess
    {
        public void AddIngreident(Ingredient ingredient)
        {
            string query = "insert into Ingredients (Name, Weight, KcalPer100g, PricePer100g, Type) values (@Name, @Weight, @KcalPer100g, @PricePer100g, @Type)";

            using (IDbConnection connection = new SqlConnection(ConnectionHelper.ConnectionString))
            {
                connection.Execute(query, ingredient);
            }
        }

        public List<Ingredient> GetIngredients()
        {
            string query = "SELECT * FROM Ingredients";

            using (IDbConnection connection = new SqlConnection(ConnectionHelper.ConnectionString))
            {
                return connection.Query<Ingredient>(query).ToList();
            }
        }
    }
}





















































//public void AddIngredient(Ingredient ingridient)
//{
//    string connectionString = ConfigurationManager.ConnectionStrings["CookBookConnectionString"].ConnectionString;

//    string query = "insert into Ingredients (Name, Weight, KcalPer100g, PricePer100g, Type) values (@Name, @Weight, @KcalPer100g, @PricePer100g, @Type)";

//    using (IDbConnection connection = new SqlConnection(connectionString))
//    {
//        connection.Execute(query, ingridient);
//    }
//}