using DataAccessLayer;
using DomainModel.Models;

namespace CookBook.UI
{
    public partial class IngredientsForm : Form
    {

        readonly IngredientsDataAccess _db;
        public IngredientsForm()
        {
            InitializeComponent();
            _db = new IngredientsDataAccess();
        }

        private void AddToFridgeBtn_Click(object sender, EventArgs e)
        {
            Ingredient ingredient = new Ingredient(NameTxt.Text, TypeTxt.Text, WeightNum.Value, KcalPer100gNum.Value, PricePer100gNum.Value);

            _db.AddIngreident(ingredient);
            ClearAllFields();
            RefreshDataGrid();
        }

        private void ClearAllFields()
        {
            NameTxt.Text = "";
            TypeTxt.Text = "";
            WeightNum.Value = 0;
            KcalPer100gNum.Value = 0;
            PricePer100gNum.Value = 0;
        }

        private void IngredientsForm_Load(object sender, EventArgs e)
        {
            RefreshDataGrid();
            CustomizeGridApperance();
        }

        private void RefreshDataGrid()
        {
            IngredientsGrid.DataSource = _db.GetIngredients();
        }

        private void CustomizeGridApperance()
        {
            IngredientsGrid.AutoGenerateColumns = false;
            IngredientsGrid.Columns.Clear();

            IngredientsGrid.Columns.AddRange(
                new DataGridViewTextBoxColumn { DataPropertyName = "Id", Visible = false },
                new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Name" },
                new DataGridViewTextBoxColumn { DataPropertyName = "Type", HeaderText = "Type" },
                new DataGridViewTextBoxColumn { DataPropertyName = "Weight", HeaderText = "Weight" },
                new DataGridViewTextBoxColumn { DataPropertyName = "PricePer100g", HeaderText = "Price (100g)" },
                new DataGridViewTextBoxColumn { DataPropertyName = "KcalPer100g", HeaderText = "Kcal (100g)" }
            );
        }
    }
}
