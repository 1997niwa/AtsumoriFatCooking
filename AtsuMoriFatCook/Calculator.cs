using AtsuMoriFatCook.Ingredient;
using AtsuMoriFatCook.Properties;
using AtsuMoriFatCook.Recipe;

namespace AtsuMoriFatCook
{
    internal class Calculator
    {
        private RecipeList _recipeList;
        private IngredientList _ingredientList;

        internal Calculator(RecipeList recipeList, IngredientList ingredientList)
        {
            _recipeList = recipeList;
            _ingredientList = ingredientList;
        }

        internal int[] CalculateAllAddedRecipe()
        {
            int[] addedRecipes = new int[_ingredientList.IngredientItems.Count];

            for (int i = 0; i < _ingredientList.IngredientItems.Count; i++)
            {
                addedRecipes[i] = CalculateAddedRecipe(_ingredientList.IngredientItems[i].Name);
            }
            return addedRecipes;
        }

        private int CalculateAddedRecipe(IngredientEnum ingredient)
        {

            if (ingredient == IngredientEnum.Flour)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Flour != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.WholeWheatFlour)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].WholeWheatFlour != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Sugar)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Sugar != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.BrownSugar)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].BrownSugar != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.TomatoPuree)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].TomatoPuree != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Potato)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Potato != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Carrot)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Carrot != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Tomato)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Tomato != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Pumpkin)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Pumpkin != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Apple)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Apple != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Orange)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Orange != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Pear)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Pear != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Peach)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Peach != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Cherry)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Cherry != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            if (ingredient == IngredientEnum.Coconut)
            {
                int addedValue = 0;
                int candidateRecipe = 999;

                for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
                {
                    if (_recipeList.RecipeItems[i].Coconut != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                    {
                        int addedValueOfTheRecipe = CalculateAddedValue(i);
                        if (addedValue < addedValueOfTheRecipe)
                        {
                            addedValue = addedValueOfTheRecipe;
                            candidateRecipe = i;
                        }
                    }
                }
                return candidateRecipe;
            }

            int addedValueForExtraIngredient = 0;
            int candidateRecipeForExtraIngredient = 999;

            for (int i = 0; i < _recipeList.RecipeItems.Count; i++)
            {
                if (_recipeList.RecipeItems[i].GetCount(ingredient) != 0 && (int)Setting.Default[_recipeList.RecipeItems[i].Name] == 1)
                {
                    int addedValueOfTheRecipe = CalculateAddedValue(i);
                    if (addedValueForExtraIngredient < addedValueOfTheRecipe)
                    {
                        addedValueForExtraIngredient = addedValueOfTheRecipe;
                        candidateRecipeForExtraIngredient = i;
                    }
                }
            }
            return candidateRecipeForExtraIngredient;
        }

        private int CalculateAddedValue(int number)
        {
            RecipeModel recipe = _recipeList.RecipeItems[number];
            int ingredientCost = 0;

            for (int i = 0; i < _ingredientList.IngredientItems.Count; i++)
            {
                IngredientModel ingredient = _ingredientList.IngredientItems[i];
                ingredientCost += recipe.GetCount(ingredient.Name) * ingredient.Price;
            }

            return recipe.Price - ingredientCost;
        }
    }
}
