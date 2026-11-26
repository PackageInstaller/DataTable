using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public class DynamicCharacterSystem : DynamicCharacterSystemBase
{
	public Dictionary<string, TextRecipe> RecipeIndex = new Dictionary<string, TextRecipe>();

	public Dictionary<string, Dictionary<string, List<TextRecipe>>> Recipes = new Dictionary<string, Dictionary<string, List<TextRecipe>>>();

	public Dictionary<string, string> CharacterRecipes = new Dictionary<string, string>();

	public bool initializeOnAwake = true;

	[NonSerialized]
	[HideInInspector]
	public bool initialized;

	private bool isInitializing;

	public bool dynamicallyAddFromResources;

	[Tooltip("Limit the Global Library search to the following folders (no starting slash and seperate multiple entries with a comma)")]
	public string resourcesCharactersFolder = "";

	[Tooltip("Limit the Global Library search to the following folders (no starting slash and seperate multiple entries with a comma)")]
	public string resourcesRecipesFolder = "";

	public bool dynamicallyAddFromAssetBundles;

	[Tooltip("Limit the AssetBundles search to the following bundles (no starting slash and seperate multiple entries with a comma)")]
	public string assetBundlesForCharactersToSearch;

	[Tooltip("Limit the AssetBundles search to the following bundles (no starting slash and seperate multiple entries with a comma)")]
	public string assetBundlesForRecipesToSearch;

	[Tooltip("If true will automatically scan and add all UMATextRecipes from any downloaded bundles.")]
	public bool addAllRecipesFromDownloadedBundles = true;

	[HideInInspector]
	public ContextBase context;

	public Dictionary<string, List<string>> assetBundlesUsedDict = new Dictionary<string, List<string>>();

	[NonSerialized]
	[HideInInspector]
	public bool downloadAssetsEnabled = true;

	public override void Awake()
	{
		if (initializeOnAwake && !initialized)
		{
			Init();
		}
	}

	public override void Start()
	{
		if (!initialized)
		{
			Init();
		}
	}

	public override void Init()
	{
		if (initialized || isInitializing)
		{
			return;
		}
		if (context == null)
		{
			context = ContextBase.Instance;
		}
		isInitializing = true;
		Recipes.Clear();
		RaceData[] allRaces = context.GetAllRaces();
		for (int i = 0; i < allRaces.Length; i++)
		{
			if (allRaces[i] == null || allRaces[i].raceName == "RaceDataPlaceholder")
			{
				continue;
			}
			if (Recipes.ContainsKey(allRaces[i].raceName))
			{
				if (!Debug.isDebugBuild)
				{
				}
			}
			else
			{
				Recipes.Add(allRaces[i].raceName, new Dictionary<string, List<TextRecipe>>());
			}
		}
		GatherCharacterRecipes();
		GatherRecipeFiles();
		initialized = true;
		isInitializing = false;
	}

	public void EnsureRaceKey(string race)
	{
		if (!Recipes.ContainsKey(race))
		{
			Recipes.Add(race, new Dictionary<string, List<TextRecipe>>());
		}
	}

	public void RefreshRaceKeys()
	{
		if (!initialized)
		{
			Init();
			return;
		}
		if (addAllRecipesFromDownloadedBundles)
		{
			Refresh(forceUpdateRaceLibrary: false);
			return;
		}
		RaceData[] allRacesBase = context.GetAllRacesBase();
		for (int i = 0; i < allRacesBase.Length; i++)
		{
			if (!Recipes.ContainsKey(allRacesBase[i].raceName) && allRacesBase[i].raceName != "RaceDataPlaceholder")
			{
				Recipes.Add(allRacesBase[i].raceName, new Dictionary<string, List<TextRecipe>>());
			}
			foreach (string key in Recipes.Keys)
			{
				if (!(key != allRacesBase[i].raceName))
				{
					continue;
				}
				foreach (KeyValuePair<string, List<TextRecipe>> item in Recipes.get_Item(key))
				{
					AddRecipes(item.Value.ToArray());
				}
			}
		}
	}

	public override void Refresh(bool forceUpdateRaceLibrary = true, string bundleToGather = "")
	{
		if (!initialized)
		{
			Init();
			return;
		}
		RaceData[] array = new RaceData[0];
		if (forceUpdateRaceLibrary)
		{
			array = context.GetAllRaces();
			return;
		}
		array = context.GetAllRacesBase();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i] != null && !Recipes.ContainsKey(array[i].raceName) && array[i].raceName != "RaceDataPlaceholder")
			{
				Recipes.Add(array[i].raceName, new Dictionary<string, List<TextRecipe>>());
			}
		}
		GatherCharacterRecipes("", bundleToGather);
		GatherRecipeFiles("", bundleToGather);
	}

	private void GatherCharacterRecipes(string filename = "", string bundleToGather = "")
	{
	}

	private void AddCharacterRecipes(TextAsset[] characterRecipes)
	{
		foreach (TextAsset textAsset in characterRecipes)
		{
			if (!CharacterRecipes.ContainsKey(textAsset.name))
			{
				CharacterRecipes.Add(textAsset.name, textAsset.text);
			}
			else
			{
				CharacterRecipes.set_Item(textAsset.name, textAsset.text);
			}
		}
	}

	private void GatherRecipeFiles(string filename = "", string bundleToGather = "")
	{
	}

	public void AddRecipesFromAB(TextRecipe[] uparts)
	{
		AddRecipes(uparts);
	}

	public void AddRecipe(TextRecipe upart)
	{
		if (upart != null)
		{
			AddRecipes(new TextRecipe[1] { upart });
		}
	}

	public void AddRecipes(TextRecipe[] uparts, string filename = "")
	{
		foreach (TextRecipe textRecipe in uparts)
		{
			if (!(filename == "") && (!(filename != "") || !(filename.Trim() == textRecipe.name)))
			{
				continue;
			}
			string text = textRecipe.wardrobeSlot;
			if (textRecipe.GetType() == typeof(WardrobeCollection))
			{
				if ((textRecipe as WardrobeCollection).wardrobeCollection.sets.Count == 0 && RecipeIndex.ContainsKey(textRecipe.name))
				{
					_ = Debug.isDebugBuild;
					RecipeIndex.Remove(textRecipe.name);
				}
				text = "WardrobeCollection";
			}
			if (!RecipeIndex.ContainsKey(textRecipe.name))
			{
				RecipeIndex.Add(textRecipe.name, textRecipe);
			}
			else
			{
				RecipeIndex.set_Item(textRecipe.name, textRecipe);
			}
			for (int j = 0; j < textRecipe.compatibleRaces.Count; j++)
			{
				if (textRecipe.GetType() == typeof(WardrobeCollection) && (textRecipe as WardrobeCollection).wardrobeCollection.sets.Count > 0 && (textRecipe as WardrobeCollection).wardrobeCollection[textRecipe.compatibleRaces.get_Item(j)].Count == 0 && Recipes.ContainsKey(textRecipe.compatibleRaces.get_Item(j)) && Recipes.get_Item(textRecipe.compatibleRaces.get_Item(j)).ContainsKey("WardrobeCollection") && Recipes.get_Item(textRecipe.compatibleRaces.get_Item(j)).get_Item("WardrobeCollection").Contains(textRecipe))
				{
					_ = Debug.isDebugBuild;
					Recipes.get_Item(textRecipe.compatibleRaces.get_Item(j)).get_Item("WardrobeCollection").Remove(textRecipe);
					if (RecipeIndex.ContainsKey(textRecipe.name))
					{
						_ = Debug.isDebugBuild;
						RecipeIndex.Remove(textRecipe.name);
					}
					continue;
				}
				if (!Recipes.ContainsKey(textRecipe.compatibleRaces.get_Item(j)))
				{
					Recipes.Add(textRecipe.compatibleRaces.get_Item(j), new Dictionary<string, List<TextRecipe>>());
				}
				if (Recipes.ContainsKey(textRecipe.compatibleRaces.get_Item(j)))
				{
					Dictionary<string, List<TextRecipe>> dictionary = Recipes.get_Item(textRecipe.compatibleRaces.get_Item(j));
					if (!dictionary.ContainsKey(text))
					{
						dictionary.Add(text, new List<TextRecipe>());
					}
					bool flag = false;
					for (int k = 0; k < dictionary.get_Item(text).Count; k++)
					{
						if (dictionary.get_Item(text).get_Item(k).name == textRecipe.name)
						{
							dictionary.get_Item(text).set_Item(k, textRecipe);
							flag = true;
						}
					}
					if (!flag)
					{
						dictionary.get_Item(text).Add(textRecipe);
					}
				}
				foreach (string key in Recipes.Keys)
				{
					RaceData race = context.GetRace(key);
					if (race == null || !race.IsCrossCompatibleWith(textRecipe.compatibleRaces.get_Item(j)) || (!race.wardrobeSlots.Contains(text) && !(text == "WardrobeCollection")))
					{
						continue;
					}
					Dictionary<string, List<TextRecipe>> dictionary2 = Recipes.get_Item(key);
					if (!dictionary2.ContainsKey(text))
					{
						dictionary2.Add(text, new List<TextRecipe>());
					}
					bool flag2 = false;
					for (int l = 0; l < dictionary2.get_Item(text).Count; l++)
					{
						if (dictionary2.get_Item(text).get_Item(l).name == textRecipe.name)
						{
							dictionary2.get_Item(text).set_Item(l, textRecipe);
							flag2 = true;
						}
					}
					if (!flag2)
					{
						dictionary2.get_Item(text).Add(textRecipe);
					}
				}
			}
		}
	}

	public TextRecipe GetRecipe(string filename, bool dynamicallyAdd = true)
	{
		TextRecipe result = null;
		if (RecipeIndex.ContainsKey(filename))
		{
			result = RecipeIndex.get_Item(filename);
		}
		else if (dynamicallyAdd)
		{
			GatherRecipeFiles(filename);
			if (RecipeIndex.ContainsKey(filename))
			{
				result = RecipeIndex.get_Item(filename);
			}
		}
		return result;
	}

	public string GetOriginatingAssetBundle(string recipeName)
	{
		string text = "";
		if (assetBundlesUsedDict.Count == 0)
		{
			return text;
		}
		foreach (KeyValuePair<string, List<string>> item in assetBundlesUsedDict)
		{
			if (item.Value.Contains(recipeName))
			{
				text = item.Key;
				break;
			}
		}
		if (text == "")
		{
			if (!Debug.isDebugBuild)
			{
			}
		}
		else
		{
			_ = Debug.isDebugBuild;
		}
		return text;
	}

	public override List<string> GetRecipeNamesForRaceSlot(string race, string slot)
	{
		Refresh();
		List<string> list = new List<string>();
		if (Recipes.ContainsKey(race) && Recipes.get_Item(race).ContainsKey(slot))
		{
			foreach (TextRecipe item in Recipes.get_Item(race).get_Item(slot))
			{
				list.Add(item.name);
			}
		}
		return list;
	}

	public override List<RecipeBase> GetRecipesForRaceSlot(string race, string slot)
	{
		Refresh();
		List<RecipeBase> list = new List<RecipeBase>();
		if (Recipes.ContainsKey(race) && Recipes.get_Item(race).ContainsKey(slot))
		{
			foreach (TextRecipe item in Recipes.get_Item(race).get_Item(slot))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public override bool CheckRecipeAvailability(string recipeName)
	{
		if (Application.isPlaying)
		{
			return true;
		}
		return false;
	}

	public override RecipeBase GetBaseRecipe(string filename, bool dynamicallyAdd = true)
	{
		return GetRecipe(filename, dynamicallyAdd);
	}
}
