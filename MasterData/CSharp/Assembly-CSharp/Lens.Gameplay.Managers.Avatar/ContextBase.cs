using System.Collections.Generic;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public abstract class ContextBase : MonoBehaviour
{
	public static string IgnoreTag;

	private static ContextBase _instance;

	public static ContextBase Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = Object.FindObjectOfType<ContextBase>();
			}
			return _instance;
		}
		set
		{
			_instance = value;
		}
	}

	public abstract void Start();

	public abstract void ValidateDictionaries();

	public abstract RaceData HasRace(string name);

	public abstract RaceData HasRace(int nameHash);

	public abstract void EnsureRaceKey(string name);

	public abstract RaceData GetRace(string name);

	public abstract RaceData GetRace(int nameHash);

	public abstract RaceData GetRaceWithUpdate(int nameHash, bool allowUpdate);

	public abstract RaceData[] GetAllRaces();

	public abstract RaceData[] GetAllRacesBase();

	public abstract void AddRace(RaceData race);

	public abstract SlotData InstantiateSlot(string name);

	public abstract SlotData InstantiateSlot(int nameHash);

	public abstract ClothData InstantiateMagicClothData(string name);

	public abstract ClothData InstantiateMagicClothData(int nameHash);

	public abstract Lens.Gameplay.Tools.MagicaCloth.MeshData InstantiateMagicMeshData(string name);

	public abstract Lens.Gameplay.Tools.MagicaCloth.MeshData InstantiateMagicMeshData(int nameHash);

	public abstract SelectionData InstantiateMagicSelectionData(string name);

	public abstract SelectionData InstantiateMagicSelectionData(int nameHash);

	public abstract SlotData InstantiateSlot(string name, List<OverlayData> overlayList);

	public abstract SlotData InstantiateSlot(int nameHash, List<OverlayData> overlayList);

	public abstract bool HasSlot(string name);

	public abstract bool HasSlot(int nameHash);

	public abstract void AddSlotAsset(SlotDataAsset slot);

	public abstract bool HasOverlay(string name);

	public abstract bool HasOverlay(int nameHash);

	public abstract OverlayData InstantiateOverlay(string name);

	public abstract OverlayData InstantiateOverlay(int nameHash);

	public abstract OverlayData InstantiateOverlay(string name, Color color);

	public abstract OverlayData InstantiateOverlay(int nameHash, Color color);

	public abstract void AddOverlayAsset(OverlayDataAsset overlay);

	public abstract List<DynamicDnaAsset> GetAllDNA();

	public abstract DynamicDnaAsset GetDNA(string Name);

	public abstract RuntimeAnimatorController GetAnimatorController(string Name);

	public abstract List<RuntimeAnimatorController> GetAllAnimatorControllers();

	public abstract void AddRecipe(TextRecipe recipe);

	public abstract bool HasRecipe(string Name);

	public abstract bool CheckRecipeAvailability(string recipeName);

	public abstract TextRecipe GetRecipe(string filename, bool dynamicallyAdd);

	public abstract RecipeBase GetBaseRecipe(string filename, bool dynamicallyAdd);

	public abstract string GetCharacterRecipe(string filename);

	public abstract List<string> GetRecipeFiles();

	public abstract Dictionary<string, List<TextRecipe>> GetRecipes(string raceName);

	public abstract List<string> GetRecipeNamesForRaceSlot(string race, string slot);

	public abstract List<RecipeBase> GetRecipesForRaceSlot(string race, string slot);

	public static ContextBase FindInstance()
	{
		if (Instance == null)
		{
			GameObject gameObject = GameObject.Find("Context");
			if (gameObject != null)
			{
				Instance = gameObject.GetComponent<ContextBase>();
			}
		}
		if (Instance == null)
		{
			Instance = Object.FindObjectOfType<ContextBase>();
		}
		return Instance;
	}
}
