using AtsuMoriFatCook.Properties;
using AtsuMoriFatCook.Recipe;
using AtsuMoriFatCook.Ingredient;

namespace AtsuMoriFatCook
{
    public partial class MainForm : Form
    {
        private readonly RecipeList _recipeList;
        private IngredientList _ingredientList;
        private Calculator _calculator;
        private Label[] labels;

        public MainForm()
        {
            InitializeComponent();

            this.Icon = Resource.Icon;
            this.Text = Resource.Title;

            _recipeList = new RecipeList();
            _fruitsComboBox.Text = Setting.Default.DefaultFruit;
            _ingredientList = new IngredientList(Setting.Default.DefaultFruit);
            _calculator = new Calculator(_recipeList, _ingredientList);

            DisplayRecipePanel();
            DisplayAddedValuePanel();
        }

        private void DisplayRecipePanel()
        {
            int recipeCount = _recipeList.RecipeItems.Count;
            _recipePanel.RowCount = recipeCount;
            while (_recipePanel.RowStyles.Count < recipeCount)
            {
                _recipePanel.RowStyles.Add(new RowStyle());
            }
            for (int i = 0; i < _recipePanel.RowStyles.Count; i++)
            {
                _recipePanel.RowStyles[i].SizeType = SizeType.Absolute;
                _recipePanel.RowStyles[i].Height = 25F;
            }

            for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
            {
                // 左列にチェックボックス
                CheckBox cb = new CheckBox();
                cb.Text = "";  // チェックボックスのテキストは空にして左端に配置のみ
                cb.CheckAlign = ContentAlignment.MiddleLeft;   // チェックマークを左寄せ
                cb.Dock = DockStyle.Fill;   // セルにフィットさせる
                if ((int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1) cb.CheckState = CheckState.Checked;
                _recipePanel.Controls.Add(cb, 0, i);

                // 右列にテキストラベルなど
                Label lbl = new Label();
                lbl.Size = new Size(150, 25);
                lbl.Text = _recipeList.RecipeItems[i].Name;
                lbl.TextAlign = ContentAlignment.MiddleLeft;
                _recipePanel.Controls.Add(lbl, 1, i);
            }
        }

        private void DisplayAddedValuePanel()
        {
            int ingredientCount = _ingredientList.IngredientItems.Count;

            _addedValuePanel.SuspendLayout();
            _addedValuePanel.Controls.Clear();
            _addedValuePanel.RowStyles.Clear();
            _addedValuePanel.RowCount = 0;

            _addedValuePanel.AutoScroll = true;
            _addedValuePanel.RowCount = ingredientCount;
            while (_addedValuePanel.RowStyles.Count < ingredientCount)
            {
                _addedValuePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 25F));
            }
            for (int i = 0; i < _addedValuePanel.RowStyles.Count; i++)
            {
                _addedValuePanel.RowStyles[i].SizeType = SizeType.Absolute;
                _addedValuePanel.RowStyles[i].Height = 25F;
            }

            TableLayoutColumnStyleCollection columnStyles = _addedValuePanel.ColumnStyles;
            foreach (ColumnStyle columnStyle in columnStyles)
            {
                if (columnStyle.SizeType == SizeType.Absolute) columnStyle.Width = 100;
            }

            for (int i = 0; i < ingredientCount; i++)
            {
                Label lbl = new Label();
                lbl.Text = _ingredientList.GetIngredientName(_ingredientList.IngredientItems[i].Name);
                lbl.Dock = DockStyle.Fill;
                lbl.TextAlign = ContentAlignment.TopLeft;
                lbl.Height = 25;
                _addedValuePanel.Controls.Add(lbl, 0, i);
            }

            labels = new Label[ingredientCount];
            for (int i = 0; i < ingredientCount; i++)
            {
                Label lbl = new Label();
                lbl.Text = "";
                lbl.Dock = DockStyle.Fill;
                lbl.TextAlign = ContentAlignment.TopLeft;
                lbl.Height = 25;
                _addedValuePanel.Controls.Add(lbl, 1, i);
                labels[i] = lbl;
            }

            _addedValuePanel.ResumeLayout();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            SaveDisplayParameters();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SaveDisplayParameters();

            _ingredientList = new IngredientList(_fruitsComboBox.Text);
            _calculator = new Calculator(_recipeList, _ingredientList);
            UpdateAddedValueLabels();
        }

        private void UpdateAddedValueLabels()
        {
            int[] values = _calculator.CalculateAllAddedRecipe();
            for (int i = 0; i < _ingredientList.IngredientItems.Count; i++)
            {
                if (values[i] == 999) labels[i].Text = "そのまま売りましょう";
                else labels[i].Text = _recipeList.RecipeItems[values[i]].Name;
            }
        }

        private void SaveDisplayParameters()
        {
            Setting.Default.DefaultFruit = _fruitsComboBox.Text;
            for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
            {
                Setting.Default[_recipeList.RecipeItems[i].Name] = ((CheckBox)_recipePanel.GetControlFromPosition(0, i)).Checked ? 1 : 0;
            }
            Setting.Default.Save();
        }
    }
}
