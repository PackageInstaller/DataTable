using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public class DynamicCharacterAvatarRecipe : TextRecipe
{
	public DynamicCharacterAvatarRecipe()
	{
		recipeType = "DynamicCharacterAvatar";
	}

	public DynamicCharacterAvatarRecipe(DynamicCharacterAvatar dca, string recipeName = "", DynamicCharacterAvatar.SaveOptions customSaveOptions = DynamicCharacterAvatar.SaveOptions.useDefaults)
	{
		recipeType = "DynamicCharacterAvatar";
		if (customSaveOptions.HasFlagSet(DynamicCharacterAvatar.SaveOptions.useDefaults))
		{
			customSaveOptions = dca.defaultSaveOptions;
		}
		if (recipeName == "")
		{
			recipeName = dca.gameObject.name;
		}
		recipeString = JsonUtility.ToJson(new DCSPackRecipe(dca, recipeName, "DynamicCharacterAvatar", customSaveOptions));
	}

	public override void Load(AvatarData.Recipe recipe, ContextBase context)
	{
		if (recipeString != null && recipeString.Length > 0)
		{
			if (TextRecipe.RecipeHasWardrobeSet(recipeString))
			{
				activeWardrobeSet = TextRecipe.GetRecipesWardrobeSet(recipeString);
			}
			else
			{
				_ = Debug.isDebugBuild;
			}
			DCSUniversalPackRecipe dCSUniversalPackRecipe = PackedLoadDCSInternal(context);
			if (dCSUniversalPackRecipe != null)
			{
				PackedRecipeBase.UnpackRecipe(recipe, dCSUniversalPackRecipe, context);
			}
		}
	}
}
