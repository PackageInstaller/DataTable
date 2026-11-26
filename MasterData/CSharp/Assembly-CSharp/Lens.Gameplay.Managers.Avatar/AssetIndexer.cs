using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Lens.Framework.Core;
using Lens.Gameplay.Managers.Avatar.CharacterSystem;
using Lens.Gameplay.Tools.MagicaCloth;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

[PreferBinarySerialization]
public class AssetIndexer : ScriptableObject, ISerializationCallbackReceiver
{
	private class recipeEqualityComparer : IEqualityComparer<WardrobeRecipe>
	{
		public bool Equals(WardrobeRecipe b1, WardrobeRecipe b2)
		{
			if (b2 == null && b1 == null)
			{
				return true;
			}
			if (b1 == null || b2 == null)
			{
				return false;
			}
			if (b1.name == b2.name)
			{
				return true;
			}
			return false;
		}

		public int GetHashCode(WardrobeRecipe bx)
		{
			return bx.GetHashCode();
		}
	}

	private static string assetPath = "Avatar/Config/ast_assetIndexer.asset";

	public static float DefaultLife = 5f;

	private Dictionary<string, Dictionary<string, List<TextRecipe>>> raceRecipes = new Dictionary<string, Dictionary<string, List<TextRecipe>>>();

	public static string SortOrder = "Name";

	public static string[] SortOrders = new string[2] { "Name", "AssetName" };

	public static Dictionary<string, Type> TypeFromString = new Dictionary<string, Type>();

	public static Dictionary<string, AssetItem> GuidTypes = new Dictionary<string, AssetItem>();

	protected Dictionary<Type, Type> TypeToLookup = new Dictionary<Type, Type>
	{
		{
			typeof(SlotDataAsset),
			typeof(SlotDataAsset)
		},
		{
			typeof(OverlayDataAsset),
			typeof(OverlayDataAsset)
		},
		{
			typeof(RaceData),
			typeof(RaceData)
		},
		{
			typeof(TextRecipe),
			typeof(TextRecipe)
		},
		{
			typeof(WardrobeRecipe),
			typeof(WardrobeRecipe)
		},
		{
			typeof(WardrobeCollection),
			typeof(WardrobeCollection)
		},
		{
			typeof(RuntimeAnimatorController),
			typeof(RuntimeAnimatorController)
		},
		{
			typeof(AnimatorOverrideController),
			typeof(RuntimeAnimatorController)
		},
		{
			typeof(TextAsset),
			typeof(TextAsset)
		},
		{
			typeof(DynamicDnaAsset),
			typeof(DynamicDnaAsset)
		},
		{
			typeof(AvatarMaterial),
			typeof(AvatarMaterial)
		}
	};

	public List<string> IndexedTypeNames = new List<string>();

	public List<AssetItem> SerializedItems = new List<AssetItem>();

	private Dictionary<Type, Dictionary<string, AssetItem>> TypeLookup = new Dictionary<Type, Dictionary<string, AssetItem>>();

	private Type[] Types = new Type[11]
	{
		typeof(SlotDataAsset),
		typeof(OverlayDataAsset),
		typeof(RaceData),
		typeof(TextRecipe),
		typeof(WardrobeRecipe),
		typeof(WardrobeCollection),
		typeof(RuntimeAnimatorController),
		typeof(AnimatorOverrideController),
		typeof(DynamicDnaAsset),
		typeof(TextAsset),
		typeof(AvatarMaterial)
	};

	private static AssetIndexer theIndexer = null;

	private recipeEqualityComparer req;

	public static AssetIndexer Instance
	{
		get
		{
			if (theIndexer == null)
			{
				if (Singleton<AvatarManager>.isInstanced)
				{
					UnityEngine.Debug.LogError("运行时不允许使用UMA了!!!!!!!!!!!!!!!!!");
					return null;
				}
				if (theIndexer == null)
				{
					return null;
				}
				theIndexer.UpdateSerializedDictionaryItems();
				theIndexer.RebuildRaceRecipes();
			}
			return theIndexer;
		}
	}

	public static Stopwatch StartTimer()
	{
		return null;
	}

	public static void StopTimer(Stopwatch st, string Status)
	{
	}

	public static void LoadAsyncIndexer(Action action)
	{
		if (Singleton<AvatarManager>.isInstanced)
		{
			UnityEngine.Debug.LogError("运行时不允许使用UMA了!!!!!!!!!!!!!!!!!");
		}
		else if (!(theIndexer == null))
		{
			theIndexer.UpdateSerializedDictionaryItems();
			theIndexer.RebuildRaceRecipes();
			action?.Invoke();
		}
	}

	public Type GetRuntimeType(Type type)
	{
		return TypeToLookup.get_Item(type);
	}

	public Type[] GetTypes()
	{
		return Types;
	}

	public Type GetIndexedType(Type type)
	{
		if (TypeToLookup.ContainsKey(type))
		{
			return TypeToLookup.get_Item(type);
		}
		return type;
	}

	public Dictionary<Type, Type>.ValueCollection GetIndexedTypeValues()
	{
		return TypeToLookup.Values;
	}

	public bool IsIndexedType(Type type)
	{
		foreach (Type key in TypeToLookup.Keys)
		{
			if (key == type)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAdditionalIndexedType(string QualifiedName)
	{
		foreach (string indexedTypeName in IndexedTypeNames)
		{
			if (indexedTypeName == QualifiedName)
			{
				return true;
			}
		}
		return false;
	}

	public void AddType(Type sType)
	{
		string assemblyQualifiedName = sType.AssemblyQualifiedName;
		if (!IsAdditionalIndexedType(assemblyQualifiedName))
		{
			List<Type> list = new List<Type>();
			list.AddRange(Types);
			list.Add(sType);
			Types = list.ToArray();
			TypeToLookup.Add(sType, sType);
			IndexedTypeNames.Add(sType.AssemblyQualifiedName);
			BuildStringTypes();
		}
	}

	public void RemoveType(Type sType)
	{
		string assemblyQualifiedName = sType.AssemblyQualifiedName;
		if (IsAdditionalIndexedType(assemblyQualifiedName))
		{
			TypeToLookup.Remove(sType);
			List<Type> list = new List<Type>();
			list.AddRange(Types);
			list.Remove(sType);
			Types = list.ToArray();
			TypeLookup.Remove(sType);
			IndexedTypeNames.Remove(sType.AssemblyQualifiedName);
			BuildStringTypes();
		}
	}

	public AssetItem GetRecipeItem(PackedRecipeBase recipe)
	{
		if (recipe is WardrobeCollection)
		{
			return GetAssetItem<WardrobeCollection>(recipe.name);
		}
		if (recipe is WardrobeRecipe)
		{
			return GetAssetItem<WardrobeRecipe>(recipe.name);
		}
		if (recipe is TextRecipe)
		{
			return GetAssetItem<TextRecipe>(recipe.name);
		}
		return null;
	}

	public AvatarData.Recipe GetRecipe(TextRecipe recipe, ContextBase context)
	{
		PackedRecipeBase.PackRecipe packRecipe = recipe.PackedLoad(context);
		try
		{
			return PackedRecipeBase.UnpackRecipe(packRecipe, context);
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogError("Error unpacking recipe: " + recipe.name + ". " + ex.Message);
		}
		return new AvatarData.Recipe();
	}

	public bool HasAsset<T>(string Name)
	{
		Type typeFromHandle = typeof(T);
		Type type = TypeToLookup.get_Item(typeFromHandle);
		return GetAssetDictionary(type).ContainsKey(Name);
	}

	public bool HasAsset(Type type, string name)
	{
		Type type2 = TypeToLookup.get_Item(type);
		return GetAssetDictionary(type2).ContainsKey(name);
	}

	public bool HasAsset<T>(int NameHash)
	{
		Type typeFromHandle = typeof(T);
		Type type = TypeToLookup.get_Item(typeFromHandle);
		foreach (string key in GetAssetDictionary(type).Keys)
		{
			if (AvatarUtils.StringToHash(key) == NameHash)
			{
				return true;
			}
		}
		return false;
	}

	public AssetItem GetAssetItem<T>(string Name)
	{
		Type typeFromHandle = typeof(T);
		Type type = TypeToLookup.get_Item(typeFromHandle);
		Dictionary<string, AssetItem> assetDictionary = GetAssetDictionary(type);
		if (assetDictionary.ContainsKey(Name))
		{
			return assetDictionary.get_Item(Name);
		}
		return null;
	}

	public AssetItem GetAssetItem(Type type, string Name)
	{
		Type type2 = TypeToLookup.get_Item(type);
		Dictionary<string, AssetItem> assetDictionary = GetAssetDictionary(type2);
		if (assetDictionary.ContainsKey(Name))
		{
			return assetDictionary.get_Item(Name);
		}
		return null;
	}

	public AssetItem GetAssetItemForObject(UnityEngine.Object o)
	{
		Type type = o.GetType();
		Type type2 = TypeToLookup.get_Item(type);
		Dictionary<string, AssetItem> assetDictionary = GetAssetDictionary(type2);
		string evilName = AssetItem.GetEvilName(o);
		if (assetDictionary.ContainsKey(evilName))
		{
			return assetDictionary.get_Item(evilName);
		}
		return null;
	}

	public List<AssetItem> GetAssetItems(string recipe, bool LookForLODs = false)
	{
		AssetItem assetItem = GetAssetItem<WardrobeRecipe>(recipe);
		if (assetItem != null)
		{
			return GetAssetItems(assetItem.Item as WardrobeRecipe, LookForLODs);
		}
		return new List<AssetItem>();
	}

	public List<AssetItem> GetAssetItems(PackedRecipeBase recipe, bool LookForLODs = false)
	{
		if (recipe is WardrobeCollection)
		{
			return new List<AssetItem>();
		}
		PackedRecipeBase.PackRecipe packRecipe = recipe.PackedLoad(ContextBase.Instance);
		PackedRecipeBase.PackedSlotDataV3[] slotsV = packRecipe.slotsV3;
		if (slotsV == null)
		{
			return GetAssetItemsV2(packRecipe, LookForLODs);
		}
		Dictionary<string, AssetItem> assetDictionary = GetAssetDictionary(typeof(SlotDataAsset));
		List<AssetItem> list = new List<AssetItem>();
		PackedRecipeBase.PackedSlotDataV3[] array = slotsV;
		foreach (PackedRecipeBase.PackedSlotDataV3 packedSlotDataV in array)
		{
			if (string.IsNullOrWhiteSpace(packedSlotDataV.id))
			{
				continue;
			}
			AssetItem assetItem = GetAssetItem<SlotDataAsset>(packedSlotDataV.id);
			if (assetItem == null)
			{
				continue;
			}
			list.Add(assetItem);
			string value = packedSlotDataV.id.Trim() + "_LOD";
			if (packedSlotDataV.id.Contains("_LOD"))
			{
				value = packedSlotDataV.id.Substring(0, packedSlotDataV.id.Length - 1);
			}
			if (packedSlotDataV.overlays != null)
			{
				PackedRecipeBase.PackedOverlayDataV3[] overlays = packedSlotDataV.overlays;
				foreach (PackedRecipeBase.PackedOverlayDataV3 packedOverlayDataV in overlays)
				{
					AssetItem assetItem2 = GetAssetItem<OverlayDataAsset>(packedOverlayDataV.id);
					if (assetItem2 != null)
					{
						list.Add(assetItem2);
					}
				}
			}
			if (!LookForLODs)
			{
				continue;
			}
			foreach (string key in assetDictionary.Keys)
			{
				if (key.StartsWith(value))
				{
					AssetItem assetItem3 = GetAssetItem<SlotDataAsset>(key);
					list.Add(assetItem3);
				}
			}
		}
		return list;
	}

	private List<AssetItem> GetAssetItemsV2(PackedRecipeBase.PackRecipe PackRecipe, bool LookForLods)
	{
		List<AssetItem> list = new List<AssetItem>();
		PackedRecipeBase.PackedSlotDataV2[] slotsV = PackRecipe.slotsV2;
		if (slotsV == null)
		{
			return list;
		}
		Dictionary<string, AssetItem> assetDictionary = GetAssetDictionary(typeof(SlotDataAsset));
		PackedRecipeBase.PackedSlotDataV2[] array = slotsV;
		foreach (PackedRecipeBase.PackedSlotDataV2 packedSlotDataV in array)
		{
			if (packedSlotDataV == null || string.IsNullOrEmpty(packedSlotDataV.id))
			{
				continue;
			}
			string value = packedSlotDataV.id.Trim() + "_LOD";
			AssetItem assetItem = GetAssetItem<SlotDataAsset>(packedSlotDataV.id);
			if (assetItem != null)
			{
				list.Add(assetItem);
				PackedRecipeBase.PackedOverlayDataV2[] overlays = packedSlotDataV.overlays;
				foreach (PackedRecipeBase.PackedOverlayDataV2 packedOverlayDataV in overlays)
				{
					AssetItem assetItem2 = GetAssetItem<OverlayDataAsset>(packedOverlayDataV.id);
					if (assetItem2 != null)
					{
						list.Add(assetItem2);
					}
				}
			}
			if (!LookForLods)
			{
				continue;
			}
			foreach (string key in assetDictionary.Keys)
			{
				if (key.StartsWith(value))
				{
					AssetItem assetItem3 = GetAssetItem<SlotDataAsset>(key);
					list.Add(assetItem3);
				}
			}
		}
		return list;
	}

	private void GetEvilAssetNameAndHash(Type type, UnityEngine.Object o, ref string assetName, int assetHash)
	{
		if (o is SlotDataAsset)
		{
			SlotDataAsset slotDataAsset = o as SlotDataAsset;
			assetName = slotDataAsset.slotName;
			assetHash = slotDataAsset.nameHash;
		}
		else if (o is OverlayDataAsset)
		{
			OverlayDataAsset overlayDataAsset = o as OverlayDataAsset;
			assetName = overlayDataAsset.overlayName;
			assetHash = overlayDataAsset.nameHash;
		}
		else if (o is RaceData)
		{
			RaceData raceData = o as RaceData;
			assetName = raceData.raceName;
			assetHash = AvatarUtils.StringToHash(assetName);
		}
		else
		{
			assetName = o.name;
			assetHash = AvatarUtils.StringToHash(assetName);
		}
	}

	public List<AssetItem> GetAssetItems<T>()
	{
		List<AssetItem> list = new List<AssetItem>();
		Type typeFromHandle = typeof(T);
		Type type = TypeToLookup.get_Item(typeFromHandle);
		Dictionary<string, AssetItem> assetDictionary = GetAssetDictionary(type);
		list.AddRange(assetDictionary.Values);
		return list;
	}

	public List<AssetItem> GetAssetItems(Type t)
	{
		List<AssetItem> list = new List<AssetItem>();
		Type type = TypeToLookup.get_Item(t);
		Dictionary<string, AssetItem> assetDictionary = GetAssetDictionary(type);
		list.AddRange(assetDictionary.Values);
		return list;
	}

	public List<T> GetAllAssets<T>(string[] foldersToSearch = null) where T : UnityEngine.Object
	{
		Stopwatch st = StartTimer();
		List<T> list = new List<T>();
		Type typeFromHandle = typeof(T);
		Type type = TypeToLookup.get_Item(typeFromHandle);
		foreach (KeyValuePair<string, AssetItem> item in GetAssetDictionary(type))
		{
			if (AssetFolderCheck(item.Value, foldersToSearch))
			{
				list.Add(item.Value.Item as T);
			}
		}
		StopTimer(st, "GetAllAssets type=" + typeof(T).Name);
		return list;
	}

	public T GetAsset<T>(int nameHash, string[] foldersToSearch = null) where T : UnityEngine.Object
	{
		Stopwatch stopwatch = new Stopwatch();
		stopwatch.Start();
		Type typeFromHandle = typeof(T);
		Dictionary<string, AssetItem> dictionary = TypeLookup.get_Item(typeFromHandle);
		string text = "";
		int num = -1;
		foreach (KeyValuePair<string, AssetItem> item in dictionary)
		{
			text = "";
			num = -1;
			GetEvilAssetNameAndHash(typeof(T), item.Value.Item, ref text, num);
			if (num != nameHash)
			{
				continue;
			}
			if (AssetFolderCheck(item.Value, foldersToSearch))
			{
				stopwatch.Stop();
				if (stopwatch.ElapsedMilliseconds > 2)
				{
					_ = UnityEngine.Debug.isDebugBuild;
				}
				return item.Value.Item as T;
			}
			stopwatch.Stop();
			if (stopwatch.ElapsedMilliseconds > 2)
			{
				_ = UnityEngine.Debug.isDebugBuild;
			}
			return null;
		}
		stopwatch.Stop();
		if (stopwatch.ElapsedMilliseconds > 2)
		{
			_ = UnityEngine.Debug.isDebugBuild;
		}
		return null;
	}

	public T GetAsset<T>(string name, string[] foldersToSearch) where T : UnityEngine.Object
	{
		AssetItem assetItem = GetAssetItem<T>(name);
		if (assetItem != null)
		{
			if (AssetFolderCheck(assetItem, foldersToSearch))
			{
				return assetItem.Item as T;
			}
			return null;
		}
		return null;
	}

	public UnityEngine.Object GetAsset(Type type, string name)
	{
		return GetAssetItem(type, name)?.Item;
	}

	public T GetAsset<T>(string name) where T : UnityEngine.Object
	{
		AssetItem assetItem = GetAssetItem<T>(name);
		if (assetItem != null)
		{
			return assetItem.Item as T;
		}
		return null;
	}

	public List<RecipeBase> GetRecipesForRaceSlot(string race, string slot)
	{
		List<string> recipeNamesForRaceSlot = GetRecipeNamesForRaceSlot(race, slot);
		List<RecipeBase> list = new List<RecipeBase>();
		foreach (string item in recipeNamesForRaceSlot)
		{
			WardrobeRecipe asset = GetAsset<WardrobeRecipe>(item);
			if (asset != null)
			{
				list.Add(asset);
			}
		}
		return list;
	}

	private void internalGetRecipes(string race, ref Dictionary<string, HashSet<TextRecipe>> results)
	{
		if (!raceRecipes.ContainsKey(race))
		{
			return;
		}
		foreach (KeyValuePair<string, List<TextRecipe>> item in raceRecipes.get_Item(race))
		{
			if (!results.ContainsKey(item.Key))
			{
				results.Add(item.Key, new HashSet<TextRecipe>());
			}
			results.get_Item(item.Key).UnionWith(item.Value);
		}
	}

	public Dictionary<string, List<TextRecipe>> GetRecipes(string race)
	{
		Dictionary<string, HashSet<TextRecipe>> results = new Dictionary<string, HashSet<TextRecipe>>();
		internalGetRecipes(race, ref results);
		RaceData asset = GetAsset<RaceData>(race);
		if (asset != null)
		{
			foreach (string crossCompatibleRace in asset.GetCrossCompatibleRaces())
			{
				internalGetRecipes(crossCompatibleRace, ref results);
			}
		}
		Dictionary<string, List<TextRecipe>> dictionary = new Dictionary<string, List<TextRecipe>>();
		foreach (KeyValuePair<string, HashSet<TextRecipe>> item in results)
		{
			dictionary.Add(item.Key, item.Value.ToList());
		}
		return dictionary;
	}

	private HashSet<string> internalGetRecipeNamesForRaceSlot(string race, string slot)
	{
		HashSet<string> hashSet = new HashSet<string>();
		if (raceRecipes.ContainsKey(race))
		{
			Dictionary<string, List<TextRecipe>> dictionary = raceRecipes.get_Item(race);
			if (dictionary.ContainsKey(slot))
			{
				foreach (WardrobeRecipe item in dictionary.get_Item(slot))
				{
					hashSet.Add(item.name);
				}
			}
		}
		return hashSet;
	}

	public List<string> GetRecipeNamesForRaceSlot(string race, string slot)
	{
		HashSet<string> hashSet = internalGetRecipeNamesForRaceSlot(race, slot);
		RaceData asset = GetAsset<RaceData>(race);
		if (asset != null)
		{
			foreach (string crossCompatibleRace in asset.GetCrossCompatibleRaces())
			{
				hashSet.UnionWith(internalGetRecipeNamesForRaceSlot(crossCompatibleRace, slot));
			}
		}
		return hashSet.ToList();
	}

	private bool AssetFolderCheck(AssetItem itemToCheck, string[] foldersToSearch = null)
	{
		if (foldersToSearch == null)
		{
			return true;
		}
		if (foldersToSearch.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < foldersToSearch.Length; i++)
		{
			if (itemToCheck._Path.IndexOf(foldersToSearch[i]) > -1)
			{
				return true;
			}
		}
		return false;
	}

	public void AddAsset(Type type, string name, string path, UnityEngine.Object o, bool skipBundleCheck = false)
	{
		if (o == null)
		{
			_ = UnityEngine.Debug.isDebugBuild;
			return;
		}
		if (type == null)
		{
			type = o.GetType();
		}
		AssetItem ai = new AssetItem(type, name, path, o);
		AddAssetItem(ai, skipBundleCheck);
	}

	private bool AddAssetItem(AssetItem ai, bool SkipBundleCheck = false)
	{
		try
		{
			if (!TypeToLookup.ContainsKey(ai._Type))
			{
				UnityEngine.Debug.LogError("Unable to get Lookup Type for Type: " + ai._Type.ToString() + " for Object " + ai._Name);
				return false;
			}
			Type type = TypeToLookup.get_Item(ai._Type);
			Dictionary<string, AssetItem> assetDictionary = GetAssetDictionary(type);
			if (assetDictionary == null)
			{
				return false;
			}
			if (assetDictionary.ContainsKey(ai._Name))
			{
				return false;
			}
			if (ai._Name.ToLower().Contains((ai._Type.Name + "placeholder").ToLower()))
			{
				return false;
			}
			if (ai._Type == typeof(WardrobeRecipe))
			{
				AddToRaceLookup(ai._SerializedItem as WardrobeRecipe);
			}
			if (!assetDictionary.ContainsKey(ai._Name))
			{
				assetDictionary.Add(ai._Name, ai);
			}
		}
		catch (Exception)
		{
		}
		return true;
	}

	private void AddToRaceLookup(WardrobeRecipe uwr)
	{
		if (uwr == null)
		{
			return;
		}
		foreach (string compatibleRace in uwr.compatibleRaces)
		{
			if (!raceRecipes.ContainsKey(compatibleRace))
			{
				raceRecipes.Add(compatibleRace, new Dictionary<string, List<TextRecipe>>());
			}
			Dictionary<string, List<TextRecipe>> dictionary = raceRecipes.get_Item(compatibleRace);
			if (!dictionary.ContainsKey(uwr.wardrobeSlot))
			{
				dictionary.Add(uwr.wardrobeSlot, new List<TextRecipe>());
			}
			List<TextRecipe> list = dictionary.get_Item(uwr.wardrobeSlot);
			if (!list.Contains(uwr))
			{
				list.Add(uwr);
			}
		}
	}

	public void ReleaseReference(UnityEngine.Object obj)
	{
		string evilName = AssetItem.GetEvilName(obj);
		if (TypeToLookup.ContainsKey(obj.GetType()))
		{
			Type type = TypeToLookup.get_Item(obj.GetType());
			Dictionary<string, AssetItem> assetDictionary = GetAssetDictionary(type);
			if (assetDictionary.ContainsKey(evilName))
			{
				assetDictionary.get_Item(evilName).ReleaseItem();
			}
		}
	}

	public void UpdateSerializedDictionaryItems()
	{
		GuidTypes = new Dictionary<string, AssetItem>();
		Type[] types = Types;
		foreach (Type type in types)
		{
			CreateLookupDictionary(type);
		}
		foreach (AssetItem serializedItem in SerializedItems)
		{
			if (serializedItem != null)
			{
				AddAssetItem(serializedItem, SkipBundleCheck: true);
			}
		}
	}

	private void AddRaceRecipe(WardrobeRecipe uwr)
	{
		if (!uwr)
		{
			return;
		}
		foreach (string compatibleRace in uwr.compatibleRaces)
		{
			if (!raceRecipes.ContainsKey(compatibleRace))
			{
				raceRecipes.Add(compatibleRace, new Dictionary<string, List<TextRecipe>>());
			}
			Dictionary<string, List<TextRecipe>> dictionary = raceRecipes.get_Item(compatibleRace);
			if (!dictionary.ContainsKey(uwr.wardrobeSlot))
			{
				dictionary.Add(uwr.wardrobeSlot, new List<TextRecipe>());
			}
			if (!dictionary.get_Item(uwr.wardrobeSlot).Contains(uwr))
			{
				dictionary.get_Item(uwr.wardrobeSlot).Add(uwr);
			}
		}
	}

	private void RebuildRaceRecipes()
	{
		GetAllAssets<RaceData>();
		raceRecipes.Clear();
		foreach (WardrobeRecipe allAsset in GetAllAssets<WardrobeRecipe>())
		{
			AddRaceRecipe(allAsset);
		}
	}

	private void CreateLookupDictionary(Type type)
	{
		Dictionary<string, AssetItem> value = new Dictionary<string, AssetItem>();
		if (TypeLookup.ContainsKey(type))
		{
			TypeLookup.set_Item(type, value);
		}
		else
		{
			TypeLookup.Add(type, value);
		}
	}

	public List<AssetItem> UpdateSerializedList()
	{
		SerializedItems.Clear();
		foreach (Type key in TypeToLookup.Keys)
		{
			if (!(key == TypeToLookup.get_Item(key)))
			{
				continue;
			}
			Dictionary<string, AssetItem> assetDictionary = GetAssetDictionary(key);
			if (assetDictionary == null)
			{
				continue;
			}
			foreach (AssetItem value in assetDictionary.Values)
			{
				SerializedItems.Add(value);
			}
		}
		return SerializedItems;
	}

	public void BuildStringTypes()
	{
		TypeFromString.Clear();
		Type[] types = Types;
		foreach (Type type in types)
		{
			TypeFromString.Add(type.Name, type);
		}
	}

	public Dictionary<string, AssetItem> GetAssetDictionary(Type type)
	{
		Type key = TypeToLookup.get_Item(type);
		if (!TypeLookup.ContainsKey(key))
		{
			TypeLookup.set_Item(key, new Dictionary<string, AssetItem>());
		}
		return TypeLookup.get_Item(key);
	}

	public void RebuildIndex()
	{
		UpdateSerializedList();
		foreach (AssetItem serializedItem in SerializedItems)
		{
			serializedItem._Name = serializedItem.EvilName;
		}
		UpdateSerializedDictionaryItems();
	}

	void ISerializationCallbackReceiver.OnBeforeSerialize()
	{
		UpdateSerializedList();
	}

	void ISerializationCallbackReceiver.OnAfterDeserialize()
	{
		Stopwatch st = StartTimer();
		List<Type> list = new List<Type>
		{
			typeof(SlotDataAsset),
			typeof(OverlayDataAsset),
			typeof(RaceData),
			typeof(TextRecipe),
			typeof(WardrobeRecipe),
			typeof(WardrobeCollection),
			typeof(RuntimeAnimatorController),
			typeof(AnimatorOverrideController),
			typeof(DynamicDnaAsset),
			typeof(TextAsset),
			typeof(AvatarMaterial),
			typeof(ClothData),
			typeof(Lens.Gameplay.Tools.MagicaCloth.MeshData),
			typeof(SelectionData)
		};
		TypeToLookup = new Dictionary<Type, Type>
		{
			{
				typeof(SlotDataAsset),
				typeof(SlotDataAsset)
			},
			{
				typeof(OverlayDataAsset),
				typeof(OverlayDataAsset)
			},
			{
				typeof(RaceData),
				typeof(RaceData)
			},
			{
				typeof(TextRecipe),
				typeof(TextRecipe)
			},
			{
				typeof(WardrobeRecipe),
				typeof(WardrobeRecipe)
			},
			{
				typeof(WardrobeCollection),
				typeof(WardrobeCollection)
			},
			{
				typeof(RuntimeAnimatorController),
				typeof(RuntimeAnimatorController)
			},
			{
				typeof(AnimatorOverrideController),
				typeof(RuntimeAnimatorController)
			},
			{
				typeof(TextAsset),
				typeof(TextAsset)
			},
			{
				typeof(DynamicDnaAsset),
				typeof(DynamicDnaAsset)
			},
			{
				typeof(AvatarMaterial),
				typeof(AvatarMaterial)
			},
			{
				typeof(ClothData),
				typeof(ClothData)
			},
			{
				typeof(Lens.Gameplay.Tools.MagicaCloth.MeshData),
				typeof(Lens.Gameplay.Tools.MagicaCloth.MeshData)
			},
			{
				typeof(SelectionData),
				typeof(SelectionData)
			}
		};
		List<string> list2 = new List<string>();
		foreach (string indexedTypeName in IndexedTypeNames)
		{
			if (indexedTypeName == "")
			{
				continue;
			}
			Type type = Type.GetType(indexedTypeName);
			if (type == null)
			{
				list2.Add(indexedTypeName);
				if (!UnityEngine.Debug.isDebugBuild)
				{
				}
			}
			else
			{
				list.Add(type);
				if (!TypeToLookup.ContainsKey(type))
				{
					TypeToLookup.Add(type, type);
				}
			}
		}
		Types = list.ToArray();
		if (list2.Count > 0)
		{
			foreach (string item in list2)
			{
				IndexedTypeNames.Remove(item);
			}
		}
		BuildStringTypes();
		UpdateSerializedDictionaryItems();
		StopTimer(st, "Before Serialize");
	}
}
