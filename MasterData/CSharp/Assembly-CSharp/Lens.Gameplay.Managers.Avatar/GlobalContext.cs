using System;
using System.Collections.Generic;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class GlobalContext : ContextBase
{
	private void Awake()
	{
	}

	public override void Start()
	{
		ContextBase.Instance = this;
	}

	public override void ValidateDictionaries()
	{
		AssetIndexer.Instance.RebuildIndex();
	}

	public override RaceData HasRace(string name)
	{
		return AssetIndexer.Instance.GetAsset<RaceData>(name);
	}

	public override RaceData HasRace(int nameHash)
	{
		throw new NotImplementedException();
	}

	public override void EnsureRaceKey(string name)
	{
	}

	public override RaceData GetRace(string name)
	{
		return AssetIndexer.Instance.GetAsset<RaceData>(name);
	}

	public override RaceData GetRace(int nameHash)
	{
		throw new NotImplementedException("GetRace(int nameHash)");
	}

	public override RaceData GetRaceWithUpdate(int nameHash, bool allowUpdate)
	{
		throw new NotImplementedException("UMAGlobalContext.GetRaceWithUpdate");
	}

	public override RaceData[] GetAllRaces()
	{
		return AssetIndexer.Instance.GetAllAssets<RaceData>().ToArray();
	}

	public override RaceData[] GetAllRacesBase()
	{
		return GetAllRaces();
	}

	public override void AddRace(RaceData race)
	{
		new AssetItem(typeof(RaceData), race);
		AssetIndexer.Instance.AddAsset(typeof(RaceData), race.raceName, "", race);
	}

	public override SlotData InstantiateSlot(string name)
	{
		SlotDataAsset asset = AssetIndexer.Instance.GetAsset<SlotDataAsset>(name);
		if (asset == null)
		{
			throw new ResourceNotFoundException("UMAGlobalContext: Unable to find SlotDataAsset: " + name);
		}
		return new SlotData(asset);
	}

	public override SlotData InstantiateSlot(int nameHash)
	{
		SlotDataAsset asset = AssetIndexer.Instance.GetAsset<SlotDataAsset>(nameHash);
		if (asset == null)
		{
			throw new ResourceNotFoundException("UMAGlobalContext: Unable to find SlotDataAsset: " + nameHash);
		}
		return new SlotData(asset);
	}

	public override ClothData InstantiateMagicClothData(string name)
	{
		ClothData asset = AssetIndexer.Instance.GetAsset<ClothData>(name);
		if (asset == null)
		{
			throw new ResourceNotFoundException("UMAGlobalContext: Unable to find MagicClothData: " + name);
		}
		return asset;
	}

	public override ClothData InstantiateMagicClothData(int nameHash)
	{
		ClothData asset = AssetIndexer.Instance.GetAsset<ClothData>(nameHash);
		if (asset == null)
		{
			throw new ResourceNotFoundException("UMAGlobalContext: Unable to find MagicClothData: " + nameHash);
		}
		return asset;
	}

	public override Lens.Gameplay.Tools.MagicaCloth.MeshData InstantiateMagicMeshData(string name)
	{
		Lens.Gameplay.Tools.MagicaCloth.MeshData asset = AssetIndexer.Instance.GetAsset<Lens.Gameplay.Tools.MagicaCloth.MeshData>(name);
		if (asset == null)
		{
			throw new ResourceNotFoundException("UMAGlobalContext: Unable to find Lens.Gameplay.Tools.MagicaCloth.MeshData: " + name);
		}
		return asset;
	}

	public override Lens.Gameplay.Tools.MagicaCloth.MeshData InstantiateMagicMeshData(int nameHash)
	{
		Lens.Gameplay.Tools.MagicaCloth.MeshData asset = AssetIndexer.Instance.GetAsset<Lens.Gameplay.Tools.MagicaCloth.MeshData>(nameHash);
		if (asset == null)
		{
			throw new ResourceNotFoundException("UMAGlobalContext: Unable to find Lens.Gameplay.Tools.MagicaCloth.MeshData: " + nameHash);
		}
		return asset;
	}

	public override SelectionData InstantiateMagicSelectionData(string name)
	{
		SelectionData asset = AssetIndexer.Instance.GetAsset<SelectionData>(name);
		if (asset == null)
		{
			throw new ResourceNotFoundException("UMAGlobalContext: Unable to find SelectionData: " + name);
		}
		return asset;
	}

	public override SelectionData InstantiateMagicSelectionData(int nameHash)
	{
		SelectionData asset = AssetIndexer.Instance.GetAsset<SelectionData>(nameHash);
		if (asset == null)
		{
			throw new ResourceNotFoundException("UMAGlobalContext: Unable to find SelectionData: " + nameHash);
		}
		return asset;
	}

	public override SlotData InstantiateSlot(string name, List<OverlayData> overlayList)
	{
		SlotData slotData = InstantiateSlot(name);
		slotData.SetOverlayList(overlayList);
		return slotData;
	}

	public override SlotData InstantiateSlot(int nameHash, List<OverlayData> overlayList)
	{
		SlotData slotData = InstantiateSlot(nameHash);
		slotData.SetOverlayList(overlayList);
		return slotData;
	}

	public override bool HasSlot(string name)
	{
		return AssetIndexer.Instance.HasAsset<SlotDataAsset>(name);
	}

	public override bool HasSlot(int nameHash)
	{
		return AssetIndexer.Instance.HasAsset<SlotDataAsset>(nameHash);
	}

	public override void AddSlotAsset(SlotDataAsset slot)
	{
		AssetIndexer.Instance.AddAsset(typeof(SlotDataAsset), slot.slotName, "", slot);
	}

	public override bool HasOverlay(string name)
	{
		return AssetIndexer.Instance.HasAsset<OverlayDataAsset>(name);
	}

	public override bool HasOverlay(int nameHash)
	{
		return AssetIndexer.Instance.HasAsset<OverlayDataAsset>(nameHash);
	}

	public override OverlayData InstantiateOverlay(string name)
	{
		OverlayDataAsset asset = AssetIndexer.Instance.GetAsset<OverlayDataAsset>(name);
		if (asset == null)
		{
			throw new ResourceNotFoundException("UMAGlobalContext: Unable to find OverlayDataAsset: " + name);
		}
		return new OverlayData(asset);
	}

	public override OverlayData InstantiateOverlay(int nameHash)
	{
		OverlayDataAsset asset = AssetIndexer.Instance.GetAsset<OverlayDataAsset>(nameHash);
		if (asset == null)
		{
			throw new ResourceNotFoundException("UMAGlobalContext: Unable to find OverlayDataAsset: " + nameHash);
		}
		return new OverlayData(asset);
	}

	public override OverlayData InstantiateOverlay(string name, Color color)
	{
		OverlayData overlayData = InstantiateOverlay(name);
		overlayData.colorData.color = color;
		return overlayData;
	}

	public override OverlayData InstantiateOverlay(int nameHash, Color color)
	{
		OverlayData overlayData = InstantiateOverlay(nameHash);
		overlayData.colorData.color = color;
		return overlayData;
	}

	public override void AddOverlayAsset(OverlayDataAsset overlay)
	{
		AssetIndexer.Instance.AddAsset(typeof(OverlayDataAsset), overlay.overlayName, "", overlay);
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
		AssetIndexer.Instance.AddAsset(recipe.GetType(), recipe.name, "", recipe);
	}

	public override TextRecipe GetRecipe(string filename, bool dynamicallyAdd = true)
	{
		TextRecipe asset = AssetIndexer.Instance.GetAsset<WardrobeRecipe>(filename);
		if (asset == null)
		{
			asset = AssetIndexer.Instance.GetAsset<WardrobeCollection>(filename);
		}
		return asset;
	}

	public override RecipeBase GetBaseRecipe(string filename, bool dynamicallyAdd)
	{
		return GetRecipe(filename, dynamicallyAdd);
	}

	public override string GetCharacterRecipe(string filename)
	{
		return "";
	}

	public override List<string> GetRecipeFiles()
	{
		return new List<string>();
	}

	public override bool HasRecipe(string Name)
	{
		bool flag = AssetIndexer.Instance.HasAsset<WardrobeRecipe>(Name);
		if (!flag)
		{
			flag = AssetIndexer.Instance.HasAsset<WardrobeCollection>(Name);
		}
		return flag;
	}

	public override bool CheckRecipeAvailability(string recipeName)
	{
		return AssetIndexer.Instance.HasAsset<WardrobeRecipe>(recipeName);
	}

	public override List<string> GetRecipeNamesForRaceSlot(string race, string slot)
	{
		return AssetIndexer.Instance.GetRecipeNamesForRaceSlot(race, slot);
	}

	public override List<RecipeBase> GetRecipesForRaceSlot(string race, string slot)
	{
		return AssetIndexer.Instance.GetRecipesForRaceSlot(race, slot);
	}

	public override Dictionary<string, List<TextRecipe>> GetRecipes(string raceName)
	{
		return AssetIndexer.Instance.GetRecipes(raceName);
	}
}
