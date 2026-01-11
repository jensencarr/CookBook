using DomainModel.Models;

namespace DataAccessLayer.Contracts
{
    public interface IIngredientsRepository
    {
        public void AddIngreident(Ingredient ingredient);

        public List<Ingredient> GetIngredients();

        public List<Ingredient> SearchIngredients(string input);

    }
}
