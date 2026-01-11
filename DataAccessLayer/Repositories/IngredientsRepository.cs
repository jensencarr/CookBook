using Dapper;
using DataAccessLayer.Contracts;
using DomainModel.Models;
using System.Data;
using System.Data.SqlClient;

namespace DataAccessLayer.Repositories
{
    public class IngredientsRepository : IIngredientsRepository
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
            string query = "select * from Ingredients";

            using (IDbConnection conenction = new SqlConnection(ConnectionHelper.ConnectionString))
            {
                return conenction.Query<Ingredient>(query).ToList();
            }
        }

        public List<Ingredient> SearchIngredients(string input)
        {
            string query = $"select * from Ingredients where Name like @Input";

            using (IDbConnection connection = new SqlConnection(ConnectionHelper.ConnectionString))
            {
                return connection.Query<Ingredient>(query, new { Input = input + "%" }).ToList();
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