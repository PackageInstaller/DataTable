using System.Collections.Generic;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class Context : ContextBase
{
	public RaceLibraryBase raceLibrary;

	public SlotLibraryBase slotLibrary;

	public OverlayLibraryBase overlayLibrary;

	public DynamicCharacterSystem dynamicCharacterSystem;

	public override void Start()
	{
		if (!slotLibrary)
		{
			slotLibrary = GameObject.Find("SlotLibrary").GetComponent<SlotLibraryBase>();
		}
		if (!raceLibrary)
		{
			raceLibrary = GameObject.Find("RaceLibrary").GetComponent<RaceLibraryBase>();
		}
		if (!overlayLibrary)
		{
			overlayLibrary = GameObject.Find("OverlayLibrary").GetComponent<OverlayLibraryBase>();
		}
		ContextBase.Instance = this;
	}

	public override void ValidateDictionaries()
	{
		slotLibrary.ValidateDictionary();
		raceLibrary.ValidateDictionary();
		overlayLibrary.ValidateDictionary();
		if (dynamicCharacterSystem != null)
		{
			dynamicCharacterSystem.Refresh(forceUpdateRaceLibrary: false);
			dynamicCharacterSystem.RefreshRaceKeys();
		}
	}

	public override RaceData HasRace(string name)
	{
		return raceLibrary.HasRace(name);
	}

	public override RaceData HasRace(int nameHash)
	{
		return raceLibrary.HasRace(nameHash);
	}

	public override void EnsureRaceKey(string name)
	{
		if (dynamicCharacterSystem != null)
		{
			dynamicCharacterSystem.EnsureRaceKey(name);
		}
	}

	public override RaceData GetRace(string name)
	{
		return raceLibrary.GetRace(name);
	}

	public override RaceData GetRace(int nameHash)
	{
		return raceLibrary.GetRace(nameHash);
	}

	public override RaceData GetRaceWithUpdate(int nameHash, bool allowUpdate)
	{
		if (raceLibrary is DynamicRaceLibrary)
		{
			return (raceLibrary as DynamicRaceLibrary).GetRace(nameHash, allowUpdate);
		}
		return raceLibrary.GetRace(nameHash);
	}

	public override RaceData[] GetAllRaces()
	{
		return raceLibrary.GetAllRaces();
	}

	public override RaceData[] GetAllRacesBase()
	{
		if (raceLibrary is DynamicRaceLibrary)
		{
			return (raceLibrary as DynamicRaceLibrary).GetAllRacesBase();
		}
		return raceLibrary.GetAllRaces();
	}

	public override void AddRace(RaceData race)
	{
		raceLibrary.AddRace(race);
		raceLibrary.UpdateDictionary();
		if (dynamicCharacterSystem != null)
		{
			dynamicCharacterSystem.RefreshRaceKeys();
		}
	}

	public override SlotData InstantiateSlot(string name)
	{
		return slotLibrary.InstantiateSlot(name);
	}

	public override SlotData InstantiateSlot(int nameHash)
	{
		return slotLibrary.InstantiateSlot(nameHash);
	}

	public override ClothData InstantiateMagicClothData(string name)
	{
		return null;
	}

	public override ClothData InstantiateMagicClothData(int nameHash)
	{
		throw null;
	}

	public override Lens.Gameplay.Tools.MagicaCloth.MeshData InstantiateMagicMeshData(string name)
	{
		throw null;
	}

	public override Lens.Gameplay.Tools.MagicaCloth.MeshData InstantiateMagicMeshData(int nameHash)
	{
		throw null;
	}

	public override SelectionData InstantiateMagicSelectionData(string name)
	{
		throw null;
	}

	public override SelectionData InstantiateMagicSelectionData(int nameHash)
	{
		throw null;
	}

	public override SlotData InstantiateSlot(string name, List<OverlayData> overlayList)
	{
		return slotLibrary.InstantiateSlot(name, overlayList);
	}

	public override SlotData InstantiateSlot(int nameHash, List<OverlayData> overlayList)
	{
		return slotLibrary.InstantiateSlot(nameHash, overlayList);
	}

	public override bool HasSlot(string name)
	{
		if (slotLibrary.HasSlot(name))
		{
			return true;
		}
		if (AssetIndexer.Instance.GetAssetItem<SlotDataAsset>(name) != null)
		{
			return true;
		}
		return false;
	}

	public override bool HasSlot(int nameHash)
	{
		if (slotLibrary.HasSlot(nameHash))
		{
			return true;
		}
		if (AssetIndexer.Instance.GetAsset<SlotDataAsset>(nameHash) != null)
		{
			return true;
		}
		return false;
	}

	public override void AddSlotAsset(SlotDataAsset slot)
	{
		slotLibrary.AddSlotAsset(slot);
	}

	public override bool HasOverlay(string name)
	{
		return overlayLibrary.HasOverlay(name);
	}

	public override bool HasOverlay(int nameHash)
	{
		return overlayLibrary.HasOverlay(nameHash);
	}

	public override OverlayData InstantiateOverlay(string name)
	{
		return overlayLibrary.InstantiateOverlay(name);
	}

	public override OverlayData InstantiateOverlay(int nameHash)
	{
		return overlayLibrary.InstantiateOverlay(nameHash);
	}

	public override OverlayData InstantiateOverlay(string name, Color color)
	{
		return overlayLibrary.InstantiateOverlay(name, color);
	}

	public override OverlayData InstantiateOverlay(int nameHash, Color color)
	{
		return overlayLibrary.InstantiateOverlay(nameHash, color);
	}

	public override void AddOverlayAsset(OverlayDataAsset overlay)
	{
		overlayLibrary.AddOverlayAsset(overlay);
	}

	public override List<DynamicDnaAsset> GetAllDNA()
	{
		return AssetIndexer.Instance.GetAllAssets<DynamicDnaAsset>();
	}

	public override DynamicDnaAsset GetDNA(string Name)
	{
		return AssetIndexer.Instance.GetAsset<DynamicDnaAsset>(Name);
	}

	public override RuntimeAnimatorController GetAnimatorController(string Name)
	{
		return AssetIndexer.Instance.GetAsset<RuntimeAnimatorController>(Name);
	}

	public override List<RuntimeAnimatorController> GetAllAnimatorControllers()
	{
		return AssetIndexer.Instance.GetAllAssets<RuntimeAnimatorController>();
	}

	public override void AddRecipe(TextRecipe recipe)
	{
		dynamicCharacterSystem.AddRecipe(recipe);
	}

	public override TextRecipe GetRecipe(string filename, bool dynamicallyAdd = true)
	{
		return dynamicCharacterSystem.GetRecipe(filename, dynamicallyAdd);
	}

	public override RecipeBase GetBaseRecipe(string filename, bool dynamicallyAdd)
	{
		return GetRecipe(filename, dynamicallyAdd);
	}

	public override string GetCharacterRecipe(string filename)
	{
		if (dynamicCharacterSystem.CharacterRecipes.ContainsKey(filename))
		{
			return dynamicCharacterSystem.CharacterRecipes.get_Item(filename);
		}
		return "";
	}

	public override List<string> GetRecipeFiles()
	{
		List<string> list = new List<string>();
		list.AddRange(dynamicCharacterSystem.CharacterRecipes.Keys);
		return list;
	}

	public override bool HasRecipe(string Name)
	{
		if (dynamicCharacterSystem == null)
		{
			return false;
		}
		return dynamicCharacterSystem.RecipeIndex.ContainsKey(Name);
	}

	public override bool CheckRecipeAvailability(string recipeName)
	{
		return dynamicCharacterSystem.CheckRecipeAvailability(recipeName);
	}

	public override List<string> GetRecipeNamesForRaceSlot(string race, string slot)
	{
		return dynamicCharacterSystem.GetRecipeNamesForRaceSlot(race, slot);
	}

	public override List<RecipeBase> GetRecipesForRaceSlot(string race, string slot)
	{
		return dynamicCharacterSystem.GetRecipesForRaceSlot(race, slot);
	}

	public override Dictionary<string, List<TextRecipe>> GetRecipes(string raceName)
	{
		return dynamicCharacterSystem.Recipes.get_Item(raceName);
	}
}
