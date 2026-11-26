using System;
using System.Collections.Generic;
using System.Text;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class TextRecipe : PackedRecipeBase
{
	private class DCSRecipeChecker
	{
		public string packedRecipeType = "Standard";

		public List<WardrobeSettings> wardrobeRecipesJson = new List<WardrobeSettings>();

		public List<WardrobeSettings> wardrobeSet = new List<WardrobeSettings>();

		public List<WardrobeSettings> checkedWardrobeSet
		{
			get
			{
				if (wardrobeSet.Count > 0)
				{
					return wardrobeSet;
				}
				return wardrobeRecipesJson;
			}
		}
	}

	[Serializable]
	public class DCSPackRecipe
	{
		public string packedRecipeType = "DynamicCharacterAvatar";

		public string name;

		public string race;

		public List<PackedDna> dna;

		public List<PackedOverlayColorDataV3> characterColors;

		public List<WardrobeSettings> wardrobeSet;

		public string raceAnimatorController;

		private OverlayColorData[] _sharedColors;

		public OverlayColorData[] sharedColors
		{
			get
			{
				if (_sharedColors == null)
				{
					if (characterColors != null && characterColors.Count > 0)
					{
						OverlayColorData[] array = new OverlayColorData[characterColors.Count];
						for (int i = 0; i < array.Length; i++)
						{
							array[i] = new OverlayColorData();
							characterColors.get_Item(i).SetOverlayColorData(array[i]);
						}
						_sharedColors = array;
					}
					else
					{
						_sharedColors = new OverlayColorData[0];
					}
				}
				return _sharedColors;
			}
		}

		public DCSPackRecipe()
		{
		}

		public DCSPackRecipe(DynamicCharacterAvatar dcaToSave, string recipeName, string pRecipeType, DynamicCharacterAvatar.SaveOptions saveOptions, params string[] slotsToSave)
		{
			if (pRecipeType != "DynamicCharacterAvatar")
			{
				return;
			}
			AvatarData.Recipe umaRecipe = dcaToSave.avatarData.umaRecipe;
			packedRecipeType = pRecipeType;
			name = recipeName;
			race = dcaToSave.activeRace.racedata.raceName;
			if (saveOptions.HasFlagSet(DynamicCharacterAvatar.SaveOptions.saveDNA))
			{
				dna = PackedRecipeBase.GetPackedDNA(umaRecipe);
			}
			if (saveOptions.HasFlagSet(DynamicCharacterAvatar.SaveOptions.saveColors))
			{
				characterColors = new List<PackedOverlayColorDataV3>();
				for (int i = 0; i < umaRecipe.sharedColors.Length; i++)
				{
					characterColors.Add(new PackedOverlayColorDataV3(umaRecipe.sharedColors[i]));
				}
			}
			if (saveOptions.HasFlagSet(DynamicCharacterAvatar.SaveOptions.saveWardrobe))
			{
				wardrobeSet = GenerateWardrobeSet(dcaToSave.WardrobeRecipes, dcaToSave.WardrobeCollections, slotsToSave);
			}
			if (saveOptions.HasFlagSet(DynamicCharacterAvatar.SaveOptions.saveAnimator) && dcaToSave.animationController != null)
			{
				raceAnimatorController = dcaToSave.animationController.name;
			}
		}

		public DCSPackRecipe(PackRecipe packRecipe, string recipeName = "", string pRecipeType = "Standard", List<WardrobeSettings> wardrobeSetToSave = null)
		{
			packedRecipeType = pRecipeType;
			name = ((recipeName != "") ? recipeName : (packRecipe.race + "PackRecipe"));
			race = packRecipe.race;
			dna = packRecipe.packedDna;
			characterColors = new List<PackedOverlayColorDataV3>(packRecipe.fColors);
			if (wardrobeSetToSave != null)
			{
				wardrobeSet = wardrobeSetToSave;
			}
		}
	}

	[Serializable]
	public class DCSUniversalPackRecipe : PackRecipe
	{
		[SerializeField]
		public List<WardrobeSettings> wardrobeSet;

		public string packedRecipeType = "Standard";

		private OverlayColorData[] _sharedColors;

		public OverlayColorData[] sharedColors
		{
			get
			{
				if (_sharedColors == null)
				{
					if (fColors != null)
					{
						if (fColors.Length != 0)
						{
							OverlayColorData[] array = new OverlayColorData[fColors.Length];
							for (int i = 0; i < array.Length; i++)
							{
								array[i] = new OverlayColorData();
								fColors[i].SetOverlayColorData(array[i]);
							}
							_sharedColors = array;
						}
						else
						{
							_sharedColors = new OverlayColorData[0];
						}
					}
					else if (colors != null)
					{
						if (colors.Length != 0)
						{
							OverlayColorData[] array2 = new OverlayColorData[colors.Length];
							for (int j = 0; j < array2.Length; j++)
							{
								array2[j] = new OverlayColorData();
								colors[j].SetOverlayColorData(array2[j]);
							}
							_sharedColors = array2;
						}
						else
						{
							_sharedColors = new OverlayColorData[0];
						}
					}
					else
					{
						_sharedColors = new OverlayColorData[0];
					}
				}
				return _sharedColors;
			}
		}

		public DCSUniversalPackRecipe()
		{
		}

		public DCSUniversalPackRecipe(PackRecipe packRecipe, string pRecipeType = "Standard")
		{
			packedRecipeType = pRecipeType;
			version = packRecipe.version;
			packedSlotDataList = packRecipe.packedSlotDataList;
			slotsV3 = packRecipe.slotsV3;
			colors = packRecipe.colors;
			fColors = packRecipe.fColors;
			sharedColorCount = packRecipe.sharedColorCount;
			race = packRecipe.race;
			umaDna = packRecipe.umaDna;
			packedDna = packRecipe.packedDna;
			customColors = packRecipe.customColors;
		}

		public DCSUniversalPackRecipe(DCSPackRecipe dcsPackRecipe)
		{
			packedRecipeType = dcsPackRecipe.packedRecipeType;
			version = 3;
			slotsV3 = new PackedSlotDataV3[0];
			race = dcsPackRecipe.race;
			fColors = dcsPackRecipe.characterColors.ToArray();
			sharedColorCount = dcsPackRecipe.characterColors.Count;
			packedDna = dcsPackRecipe.dna;
			wardrobeSet = dcsPackRecipe.wardrobeSet;
		}

		public DCSUniversalPackRecipe(AvatarData.Recipe recipeToSave, Dictionary<string, TextRecipe> wardrobeRecipes = null, string pRecipeType = "DynamicCharacterAvatar")
		{
			PackRecipe packRecipe = PackedRecipeBase.PackRecipeV3(recipeToSave);
			packedRecipeType = pRecipeType;
			version = packRecipe.version;
			packedSlotDataList = packRecipe.packedSlotDataList;
			slotsV3 = packRecipe.slotsV3;
			colors = packRecipe.colors;
			fColors = packRecipe.fColors;
			sharedColorCount = packRecipe.sharedColorCount;
			race = packRecipe.race;
			umaDna = packRecipe.umaDna;
			packedDna = packRecipe.packedDna;
			wardrobeSet = GenerateWardrobeSet(wardrobeRecipes);
		}

		public DnaBase[] GetAllDna()
		{
			return PackedRecipeBase.UnPackDNA(packedDna).ToArray();
		}
	}

	public string recipeType = "Standard";

	[SerializeField]
	public string DisplayValue;

	[SerializeField]
	public List<string> compatibleRaces = new List<string>();

	[SerializeField]
	public List<WardrobeRecipeThumb> wardrobeRecipeThumbs = new List<WardrobeRecipeThumb>();

	public string wardrobeSlot = "None";

	[SerializeField]
	public List<string> Hides = new List<string>();

	[SerializeField]
	public List<string> HideTags = new List<string>();

	[SerializeField]
	public List<string> suppressWardrobeSlots = new List<string>();

	[SerializeField]
	public List<WardrobeSettings> activeWardrobeSet = new List<WardrobeSettings>();

	[SerializeField]
	public List<MeshHideAsset> MeshHideAssets = new List<MeshHideAsset>();

	[SerializeField]
	public PredefinedDNA OverrideDNA = new PredefinedDNA();

	public string recipeString = "";

	public OverlayColorData[] SharedColors => GetCachedRecipe(ContextBase.Instance).sharedColors;

	public Sprite GetWardrobeRecipeThumbFor(string racename)
	{
		Sprite sprite = null;
		if (wardrobeRecipeThumbs.Count > 0)
		{
			foreach (WardrobeRecipeThumb wardrobeRecipeThumb in wardrobeRecipeThumbs)
			{
				if (sprite == null && wardrobeRecipeThumb.thumb != null)
				{
					sprite = wardrobeRecipeThumb.thumb;
				}
				if (wardrobeRecipeThumb.race == racename && wardrobeRecipeThumb.thumb != null)
				{
					sprite = wardrobeRecipeThumb.thumb;
				}
			}
		}
		return sprite;
	}

	public static List<WardrobeSettings> GenerateWardrobeSet(Dictionary<string, TextRecipe> wardrobeRecipes, Dictionary<string, WardrobeCollection> wardrobeCollections, params string[] slotsToSave)
	{
		List<WardrobeSettings> list = GenerateWardrobeSet(wardrobeRecipes, slotsToSave);
		foreach (WardrobeCollection value in wardrobeCollections.Values)
		{
			list.Add(new WardrobeSettings("WardrobeCollection", value.name));
		}
		return list;
	}

	public static List<WardrobeSettings> GenerateWardrobeSet(Dictionary<string, TextRecipe> wardrobeRecipes, params string[] slotsToSave)
	{
		if (wardrobeRecipes == null)
		{
			return null;
		}
		List<WardrobeSettings> list = new List<WardrobeSettings>();
		if (wardrobeRecipes.Count == 0)
		{
			return list;
		}
		if (slotsToSave.Length != 0)
		{
			foreach (string text in slotsToSave)
			{
				if (wardrobeRecipes.ContainsKey(text))
				{
					TextRecipe textRecipe = wardrobeRecipes.get_Item(text);
					if (textRecipe != null)
					{
						list.Add(new WardrobeSettings(text, textRecipe.name));
						continue;
					}
				}
				list.Add(new WardrobeSettings(text, ""));
			}
		}
		else
		{
			foreach (KeyValuePair<string, TextRecipe> wardrobeRecipe in wardrobeRecipes)
			{
				list.Add(new WardrobeSettings(wardrobeRecipe.Key, wardrobeRecipe.Value.name));
			}
		}
		return list;
	}

	public override void Load(AvatarData.Recipe recipe, ContextBase context = null)
	{
		string recipesType = GetRecipesType(recipeString);
		recipeType = ((recipesType != "Standard") ? recipesType : recipeType);
		if (RecipeHasWardrobeSet(recipeString))
		{
			activeWardrobeSet = GetRecipesWardrobeSet(recipeString);
		}
		if (activeWardrobeSet == null)
		{
			recipeType = "Standard";
			base.Load(recipe, context);
		}
		else if (activeWardrobeSet.Count > 0 || recipeType == "DynamicCharacterAvatar")
		{
			DCSUniversalPackRecipe packRecipe = PackedLoadDCSInternal(context);
			PackedRecipeBase.UnpackRecipe(recipe, packRecipe, context);
		}
		else
		{
			base.Load(recipe, context);
		}
	}

	protected DCSUniversalPackRecipe PackedLoadDCSInternal(ContextBase context)
	{
		return PackedLoadDCS(context, recipeString, this);
	}

	public static DCSUniversalPackRecipe PackedLoadDCS(ContextBase context, string recipeToUnpack, TextRecipe targetUTR = null)
	{
		if (recipeToUnpack == null || recipeToUnpack.Length == 0)
		{
			return new DCSUniversalPackRecipe();
		}
		string recipesType = GetRecipesType(recipeToUnpack);
		string text;
		if (recipesType != "Standard")
		{
			text = recipesType;
		}
		else
		{
			text = ((targetUTR != null) ? targetUTR.recipeType : "Standard");
		}
		if (targetUTR != null)
		{
			targetUTR.recipeType = text;
			if (RecipeHasWardrobeSet(recipeToUnpack))
			{
				targetUTR.activeWardrobeSet = GetRecipesWardrobeSet(recipeToUnpack);
			}
		}
		DCSUniversalPackRecipe dCSUniversalPackRecipe = null;
		dCSUniversalPackRecipe = ((!(text == "DynamicCharacterAvatar") && !(text == "WardrobeCollection")) ? new DCSUniversalPackRecipe(JsonUtility.FromJson<PackRecipe>(recipeToUnpack)) : new DCSUniversalPackRecipe(JsonUtility.FromJson<DCSPackRecipe>(recipeToUnpack)));
		if (RecipeHasWardrobeSet(recipeToUnpack))
		{
			dCSUniversalPackRecipe.wardrobeSet = GetRecipesWardrobeSet(recipeToUnpack);
		}
		return dCSUniversalPackRecipe;
	}

	public void Save(AvatarData.Recipe recipe, ContextBase context, Dictionary<string, TextRecipe> wardrobeRecipes, bool backwardsCompatible = true)
	{
		if (wardrobeRecipes.Count > 0)
		{
			activeWardrobeSet = GenerateWardrobeSet(wardrobeRecipes);
		}
		recipeType = (backwardsCompatible ? "Standard" : "DynamicCharacterAvatar");
		Save(recipe, context);
	}

	public override void Save(AvatarData.Recipe recipe, ContextBase context)
	{
		if (recipeType == "Wardrobe")
		{
			base.Save(recipe, context);
			return;
		}
		if (recipeType != "Standard")
		{
			DCSPackRecipe obj = new DCSPackRecipe(PackedRecipeBase.PackRecipeV3(recipe), name, recipeType, activeWardrobeSet);
			recipeString = JsonUtility.ToJson(obj);
			return;
		}
		recipe.MergeMatchingOverlays();
		DCSUniversalPackRecipe dCSUniversalPackRecipe = new DCSUniversalPackRecipe(PackedRecipeBase.PackRecipeV3(recipe));
		if (activeWardrobeSet != null && activeWardrobeSet.Count > 0)
		{
			dCSUniversalPackRecipe.wardrobeSet = activeWardrobeSet;
		}
		recipeString = JsonUtility.ToJson(dCSUniversalPackRecipe);
	}

	public void SaveDCS(DynamicCharacterAvatar dcaToSave, string recipeName, DynamicCharacterAvatar.SaveOptions saveOptions)
	{
		recipeString = JsonUtility.ToJson(new DCSPackRecipe(dcaToSave, recipeName, "DynamicCharacterAvatar", saveOptions));
	}

	public static string GetRecipesType(string recipeString)
	{
		if (string.IsNullOrEmpty(recipeString))
		{
			return "Standard";
		}
		return JsonUtility.FromJson<DCSRecipeChecker>(recipeString).packedRecipeType;
	}

	public static bool RecipeHasWardrobeSet(string recipeString)
	{
		if (string.IsNullOrEmpty(recipeString))
		{
			return false;
		}
		return JsonUtility.FromJson<DCSRecipeChecker>(recipeString).checkedWardrobeSet.Count > 0;
	}

	public static List<WardrobeSettings> GetRecipesWardrobeSet(string recipeString)
	{
		if (string.IsNullOrEmpty(recipeString))
		{
			return null;
		}
		return JsonUtility.FromJson<DCSRecipeChecker>(recipeString).checkedWardrobeSet;
	}

	public override PackRecipe PackedLoad(ContextBase context = null)
	{
		if (recipeString == null || recipeString.Length == 0)
		{
			return new PackRecipe();
		}
		return JsonUtility.FromJson<PackRecipe>(recipeString);
	}

	public override void PackedSave(PackRecipe packedRecipe, ContextBase context)
	{
		recipeString = JsonUtility.ToJson(packedRecipe);
	}

	public override string GetInfo()
	{
		return string.Format(name + " " + GetType().ToString() + ", internal storage string Length {0}", recipeString.Length);
	}

	public override byte[] GetBytes()
	{
		return Encoding.UTF8.GetBytes(recipeString);
	}

	public override void SetBytes(byte[] data)
	{
		recipeString = Encoding.UTF8.GetString(data);
	}

	public AvatarData.Recipe GetUMARecipe()
	{
		return GetCachedRecipe(ContextBase.Instance);
	}
}
