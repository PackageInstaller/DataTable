using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public class WardrobeRecipe : TextRecipe
{
	[SerializeField]
	[Tooltip("For tracking incompatible items. Not automatic.")]
	public List<WardrobeRecipe> IncompatibleRecipes = new List<WardrobeRecipe>();

	[SerializeField]
	[Tooltip("The system does not use this field. Use it for whatever you need.")]
	public string UserField;

	[SerializeField]
	public string replaces;

	public bool HasReplaces
	{
		get
		{
			if (string.IsNullOrEmpty(replaces))
			{
				return false;
			}
			if (replaces.ToLower() == "nothing")
			{
				return false;
			}
			return true;
		}
	}

	public WardrobeRecipe()
	{
		recipeType = "Wardrobe";
	}
}
