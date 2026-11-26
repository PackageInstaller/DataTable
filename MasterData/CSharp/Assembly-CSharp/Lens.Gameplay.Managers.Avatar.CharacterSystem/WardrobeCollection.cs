using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public class WardrobeCollection : TextRecipe
{
	[Tooltip("Cover images for the collection as a whole. Use these for a promotional images for this collection, presenting the goodies inside.")]
	public List<Sprite> coverImages = new List<Sprite>();

	public WardrobeCollectionList wardrobeCollection = new WardrobeCollectionList();

	[Tooltip("WardrobeCollections can also contain an arbitrary list of wardrobeRecipes, not associated with any particular race.You can use this to make a 'hairStyles' pack or a 'tattoos' pack for example")]
	public List<string> arbitraryRecipes = new List<string>();

	public WardrobeCollection()
	{
		recipeType = "WardrobeCollection";
		wardrobeSlot = "FullOutfit";
	}

	public Sprite GetCoverImage(int desiredIndex = 0)
	{
		if (coverImages.Count > desiredIndex)
		{
			return coverImages.get_Item(desiredIndex);
		}
		if (coverImages.Count > 0)
		{
			return coverImages.get_Item(0);
		}
		if (wardrobeRecipeThumbs.Count > 0)
		{
			return wardrobeRecipeThumbs.get_Item(0).thumb;
		}
		return null;
	}

	public void EnsureLocalAvailability(string forRace = "")
	{
		List<string> allRecipeNamesInCollection = wardrobeCollection.GetAllRecipeNamesInCollection(forRace);
		if (allRecipeNamesInCollection.Count > 0)
		{
			if (forRace != "")
			{
				ContextBase.Instance.EnsureRaceKey(forRace);
			}
			else
			{
				foreach (string compatibleRace in compatibleRaces)
				{
					ContextBase.Instance.EnsureRaceKey(compatibleRace);
				}
			}
			for (int i = 0; i < allRecipeNamesInCollection.Count; i++)
			{
				ContextBase.Instance.GetRecipe(allRecipeNamesInCollection.get_Item(i), dynamicallyAdd: true);
			}
		}
		if (arbitraryRecipes.Count > 0)
		{
			for (int j = 0; j < arbitraryRecipes.Count; j++)
			{
				ContextBase.Instance.GetRecipe(arbitraryRecipes.get_Item(j), dynamicallyAdd: true);
			}
		}
	}

	public List<WardrobeSettings> GetRacesWardrobeSet(string race)
	{
		if (ContextBase.Instance == null)
		{
			_ = Debug.isDebugBuild;
			return new List<WardrobeSettings>();
		}
		RaceData race2 = ContextBase.Instance.GetRace(race);
		return GetRacesWardrobeSet(race2);
	}

	public List<WardrobeSettings> GetRacesWardrobeSet(RaceData race)
	{
		List<WardrobeSettings> list = wardrobeCollection[race.raceName];
		if (list.Count == 0)
		{
			List<string> crossCompatibleRaces = race.GetCrossCompatibleRaces();
			for (int i = 0; i < crossCompatibleRaces.Count; i++)
			{
				if (wardrobeCollection[crossCompatibleRaces.get_Item(i)].Count > 0)
				{
					list = wardrobeCollection[crossCompatibleRaces.get_Item(i)];
					break;
				}
			}
		}
		return list;
	}

	public List<string> GetRacesRecipeNames(string race, DynamicCharacterSystem dcs)
	{
		List<WardrobeSettings> racesWardrobeSet = GetRacesWardrobeSet(race);
		List<string> list = new List<string>();
		for (int i = 0; i < racesWardrobeSet.Count; i++)
		{
			list.Add(racesWardrobeSet.get_Item(i).recipe);
		}
		return list;
	}

	public List<TextRecipe> GetRacesRecipes(string race, DynamicCharacterSystem dcs)
	{
		List<WardrobeSettings> racesWardrobeSet = GetRacesWardrobeSet(race);
		List<TextRecipe> list = new List<TextRecipe>();
		for (int i = 0; i < racesWardrobeSet.Count; i++)
		{
			list.Add(dcs.GetRecipe(racesWardrobeSet.get_Item(i).recipe));
		}
		return list;
	}

	public List<string> GetArbitraryRecipesNames()
	{
		return arbitraryRecipes;
	}

	public List<TextRecipe> GetArbitraryRecipes(DynamicCharacterSystem dcs)
	{
		List<TextRecipe> list = new List<TextRecipe>();
		for (int i = 0; i < arbitraryRecipes.Count; i++)
		{
			list.Add(dcs.GetRecipe(arbitraryRecipes.get_Item(i)));
		}
		return list;
	}

	public DCSUniversalPackRecipe GetUniversalPackRecipe(DynamicCharacterAvatar dca, ContextBase context)
	{
		DCSUniversalPackRecipe dCSUniversalPackRecipe = PackedLoadDCSInternal(context);
		RaceData race = dca.activeRace.racedata;
		if (dca.activeRace.racedata == null)
		{
			race = dca.activeRace.data;
		}
		List<WardrobeSettings> racesWardrobeSet = GetRacesWardrobeSet(race);
		dCSUniversalPackRecipe.wardrobeSet = racesWardrobeSet;
		dCSUniversalPackRecipe.race = dca.activeRace.name;
		return dCSUniversalPackRecipe;
	}

	public override void Load(AvatarData.Recipe recipe, ContextBase context)
	{
		if (recipeString != null && recipeString.Length > 0)
		{
			DCSUniversalPackRecipe dCSUniversalPackRecipe = PackedLoadDCSInternal(context);
			if (dCSUniversalPackRecipe != null)
			{
				PackedRecipeBase.UnpackRecipe(recipe, dCSUniversalPackRecipe, context);
			}
		}
	}
}
