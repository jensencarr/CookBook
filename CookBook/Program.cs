using CookBook.UI;
using DataAccessLayer.Contracts;
using DataAccessLayer.Repositories;
using System.Configuration;

namespace CookBook
{
    internal static class Program
    {

        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            IIngredientsRepository ingredientsRepository = null;

            if (ConfigurationManager.AppSettings["repositoryType"] == "sql")
                ingredientsRepository = new IngredientsRepository();
            else if (ConfigurationManager.AppSettings["repositoryType"] == "txt")
                ingredientsRepository = new IngredientsTxtRepository();
            else
                return;


            Application.Run(new IngredientsForm(ingredientsRepository));
        }
    }
}