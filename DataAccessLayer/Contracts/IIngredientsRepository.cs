using DomainModel.Models;

namespace DataAccessLayer.Contracts
{
    public interface IIngredientsRepository
    {
        public void AddIngreident(Ingredient ingredient);

        public List<Ingredient> GetIngredients();

    }
}
