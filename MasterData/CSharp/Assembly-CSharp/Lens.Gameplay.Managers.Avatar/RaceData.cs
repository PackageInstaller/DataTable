using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace Lens.Gameplay.Managers.Avatar;

[Serializable]
[PreferBinarySerialization]
public class RaceData : ScriptableObject, INameProvider, ISerializationCallbackReceiver
{
	[Serializable]
	protected class CrossCompatibilityData
	{
		public string raceSlot = "";

		public string compatibleRaceSlot = "";

		public bool overlaysMatch;

		public CrossCompatibilityData()
		{
		}

		public CrossCompatibilityData(string _raceSlot, string _compatibleRaceSlot)
		{
			raceSlot = _raceSlot;
			compatibleRaceSlot = _compatibleRaceSlot;
		}

		public CrossCompatibilityData(string _raceSlot, string _compatibleRaceSlot, bool _overlaysMatch)
		{
			raceSlot = _raceSlot;
			compatibleRaceSlot = _compatibleRaceSlot;
			overlaysMatch = _overlaysMatch;
		}
	}

	[Serializable]
	protected class CrossCompatibilitySettings
	{
		public string ccRace = "";

		public List<CrossCompatibilityData> ccSettings = new List<CrossCompatibilityData>();

		public CrossCompatibilitySettings()
		{
		}

		public CrossCompatibilitySettings(string race)
		{
			ccRace = race;
		}

		public CrossCompatibilitySettings(string race, List<CrossCompatibilityData> settings)
		{
			ccRace = race;
			ccSettings = settings;
		}

		public string GetCompatibleRacesSlot(string thisRacesSlot)
		{
			for (int i = 0; i < ccSettings.Count; i++)
			{
				if (ccSettings.get_Item(i).raceSlot == thisRacesSlot)
				{
					return ccSettings.get_Item(i).compatibleRaceSlot;
				}
			}
			return "";
		}

		public string GetEquivalentSlot(string compatibleSlot, bool overlaysMustMatch = true)
		{
			for (int i = 0; i < ccSettings.Count; i++)
			{
				if (ccSettings.get_Item(i).compatibleRaceSlot == compatibleSlot && ((overlaysMustMatch && ccSettings.get_Item(i).overlaysMatch) || !overlaysMustMatch))
				{
					return ccSettings.get_Item(i).raceSlot;
				}
			}
			return "";
		}

		public int GetOverlayCompatibility(string compatibleRaceSlot)
		{
			for (int i = 0; i < ccSettings.Count; i++)
			{
				if (ccSettings.get_Item(i).compatibleRaceSlot == compatibleRaceSlot)
				{
					if (!ccSettings.get_Item(i).overlaysMatch)
					{
						return 0;
					}
					return 1;
				}
			}
			return -1;
		}

		public void SetEquivalentSlot(string thisRacesSlot, string compatibleRacesSlot = "", bool overlayCompatibility = true)
		{
			bool flag = false;
			for (int i = 0; i < ccSettings.Count; i++)
			{
				if (ccSettings.get_Item(i).raceSlot == thisRacesSlot)
				{
					ccSettings.get_Item(i).compatibleRaceSlot = compatibleRacesSlot;
					ccSettings.get_Item(i).overlaysMatch = overlayCompatibility;
					flag = true;
				}
			}
			if (!flag)
			{
				ccSettings.Add(new CrossCompatibilityData(thisRacesSlot, compatibleRacesSlot, overlayCompatibility));
			}
		}
	}

	[Serializable]
	protected class CrossCompatibilitySettingsList
	{
		public List<CrossCompatibilitySettings> settingsData = new List<CrossCompatibilitySettings>();

		public bool Contains(string crossCompatibleRace)
		{
			for (int i = 0; i < settingsData.Count; i++)
			{
				if (settingsData.get_Item(i).ccRace == crossCompatibleRace)
				{
					return true;
				}
			}
			return false;
		}

		public void Add(string crossCompatibleRace)
		{
			if (!Contains(crossCompatibleRace))
			{
				settingsData.Add(new CrossCompatibilitySettings(crossCompatibleRace));
			}
		}

		public void Remove(List<string> races)
		{
			for (int i = 0; i < races.Count; i++)
			{
				Remove(races.get_Item(i));
			}
		}

		public void Remove(string crossCompatibleRace)
		{
			int num = -1;
			for (int i = 0; i < settingsData.Count; i++)
			{
				if (settingsData.get_Item(i).ccRace == crossCompatibleRace)
				{
					num = i;
				}
			}
			if (num > -1)
			{
				settingsData.RemoveAt(num);
			}
		}
	}

	[Serializable]
	public class RaceThumbnails
	{
		[Serializable]
		public class WardrobeSlotThumb
		{
			[Tooltip("A comma separated list of wardrobe slots this is the base thumbnail for (no spaces)")]
			public string thumbIsFor = "";

			public Sprite thumb;
		}

		public Sprite fullThumb;

		public Sprite faceThumb;

		[SerializeField]
		private List<WardrobeSlotThumb> wardrobeSlotThumbs = new List<WardrobeSlotThumb>();

		public Sprite GetThumbFor(string thumbToGet = "")
		{
			Sprite result = ((fullThumb != null) ? fullThumb : null);
			foreach (WardrobeSlotThumb wardrobeSlotThumb in wardrobeSlotThumbs)
			{
				string[] array = null;
				wardrobeSlotThumb.thumbIsFor.Replace(" ,", ",").Replace(", ", ",");
				array = ((wardrobeSlotThumb.thumbIsFor.IndexOf(",") != -1) ? wardrobeSlotThumb.thumbIsFor.Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries) : new string[1] { wardrobeSlotThumb.thumbIsFor });
				string[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					if (array2[i] == thumbToGet)
					{
						result = wardrobeSlotThumb.thumb;
						break;
					}
				}
			}
			return result;
		}
	}

	public enum AvatarTarget
	{
		Humanoid,
		Generic
	}

	[Tooltip("This should be set to true for Blender FBX models")]
	public bool FixupRotations = true;

	[Tooltip("UMA Text recipe that holds the slots and overlays that are the default set up for this race.")]
	public RecipeBase baseRaceRecipe;

	[Tooltip("Wardobe slots that wardrobe recipes can be assigned to.")]
	public List<string> wardrobeSlots = new List<string> { "None", "Body", "Ear", "Eyebrow", "Eyelashes", "Eyes", "Face", "Hair", "Cloth" };

	private PackedRecipeBase.PackRecipe packedRecipe;

	private AvatarData.Recipe unPackedRecipe;

	private Dictionary<string, float> RaceDNAValues = new Dictionary<string, float>();

	private List<OverlayColorData> RaceColorValues = new List<OverlayColorData>();

	[Obsolete("[RaceData backwardsCompatibleWith is deprecated and will be removed in a future version. Please use RaceData.CrossCompatibleRaces instead.")]
	public List<string> backwardsCompatibleWith = new List<string>();

	[SerializeField]
	private CrossCompatibilitySettingsList _crossCompatibilitySettings = new CrossCompatibilitySettingsList();

	public RaceThumbnails raceThumbnails;

	public string raceName;

	public List<string> KeepBoneNames = new List<string>();

	[Tooltip("The List of Dna Converter components on prefab gameobjects that store the DNA converter instance data.")]
	[FormerlySerializedAs("dnaConverterList")]
	[SerializeField]
	private DnaConverterBehaviour[] _dnaConverterListLegacy = new DnaConverterBehaviour[0];

	[SerializeField]
	[Tooltip("The list of DNA Converters that this race uses. These are usually DynamicDNAConverterController assets.")]
	private DNAConverterList _dnaConverterList = new DNAConverterList();

	public TPose TPose;

	public AvatarTarget avatarTarget;

	public string genericRootMotionTransformName;

	public DNARangeAsset[] dnaRanges;

	public CustomBoneData[] customBoneNames;

	public float raceHeight = 2f;

	public float raceRadius = 0.25f;

	public float raceMass = 50f;

	public IDNAConverter[] dnaConverterList
	{
		get
		{
			return _dnaConverterList.ToArray();
		}
		set
		{
			_dnaConverterList = new DNAConverterList(value);
		}
	}

	public List<OverlayColorData> GetDefaultColors()
	{
		if (RaceColorValues.Count > 0)
		{
			return RaceColorValues;
		}
		if (GetPackedRecipe() == null)
		{
			return RaceColorValues;
		}
		OverlayColorData[] collection = PackedRecipeBase.UnpackColors(packedRecipe);
		RaceColorValues.AddRange(collection);
		return RaceColorValues;
	}

	public PackedRecipeBase.PackRecipe GetPackedRecipe()
	{
		if (packedRecipe != null)
		{
			return packedRecipe;
		}
		packedRecipe = (baseRaceRecipe as TextRecipe).PackedLoad(ContextBase.Instance);
		return packedRecipe;
	}

	public Dictionary<string, float> GetDefaultDNA()
	{
		if (GetPackedRecipe() == null)
		{
			return RaceDNAValues;
		}
		if (RaceDNAValues.Count == 0)
		{
			foreach (DnaBase item in PackedRecipeBase.UnPackDNA(packedRecipe.packedDna))
			{
				for (int i = 0; i < item.Names.Length; i++)
				{
					if (!RaceDNAValues.ContainsKey(item.Names[i]))
					{
						RaceDNAValues.Add(item.Names[i], item.Values[i]);
					}
				}
			}
		}
		return RaceDNAValues;
	}

	public void AddDefaultWardrobeSlots(bool forceOverride = false)
	{
		if ((wardrobeSlots.Count == 0) | forceOverride)
		{
			wardrobeSlots = new List<string> { "None", "Body", "Ear", "Eyebrow", "Eyelashes", "Eyes", "Face", "Hair", "Cloth" };
		}
	}

	public bool ValidateWardrobeSlots(bool setToDefault = false)
	{
		if (wardrobeSlots.Count == 0)
		{
			AddDefaultWardrobeSlots(setToDefault);
			return setToDefault;
		}
		return true;
	}

	[Obsolete("findBackwardsCompatibleWith has been depricated and will be removed in a future version. Please use 'IsCrossCompatibleWith' instead.")]
	public bool findBackwardsCompatibleWith(List<string> compatibleStrings)
	{
		return IsCrossCompatibleWith(compatibleStrings);
	}

	public bool IsCrossCompatibleWith(RaceData compatibleRace)
	{
		return GetCrossCompatibleRaces().Contains(compatibleRace.raceName);
	}

	public bool IsCrossCompatibleWith(string compatibleString)
	{
		return GetCrossCompatibleRaces().Contains(compatibleString);
	}

	public bool IsCrossCompatibleWith(List<string> compatibleStrings)
	{
		foreach (string compatibleString in compatibleStrings)
		{
			if (GetCrossCompatibleRaces().Contains(compatibleString))
			{
				return true;
			}
		}
		return false;
	}

	private void UpdateOldRace()
	{
		if (_crossCompatibilitySettings.settingsData.Count == 0 && backwardsCompatibleWith.Count > 0)
		{
			SetCrossCompatibleRaces(backwardsCompatibleWith);
		}
	}

	public List<string> GetCrossCompatibleRaces()
	{
		UpdateOldRace();
		List<string> list = new List<string>();
		for (int i = 0; i < _crossCompatibilitySettings.settingsData.Count; i++)
		{
			list.Add(_crossCompatibilitySettings.settingsData.get_Item(i).ccRace);
		}
		return list;
	}

	public void SetCrossCompatibleRaces(List<string> ccRaces)
	{
		for (int i = 0; i < ccRaces.Count; i++)
		{
			_crossCompatibilitySettings.Add(ccRaces.get_Item(i));
		}
		List<string> list = new List<string>();
		for (int j = 0; j < _crossCompatibilitySettings.settingsData.Count; j++)
		{
			if (!ccRaces.Contains(_crossCompatibilitySettings.settingsData.get_Item(j).ccRace))
			{
				list.Add(_crossCompatibilitySettings.settingsData.get_Item(j).ccRace);
			}
		}
		_crossCompatibilitySettings.Remove(list);
	}

	protected List<CrossCompatibilityData> GetSettingsFor(string crossCompatibleRace)
	{
		for (int i = 0; i < _crossCompatibilitySettings.settingsData.Count; i++)
		{
			if (_crossCompatibilitySettings.settingsData.get_Item(i).ccRace == crossCompatibleRace)
			{
				return _crossCompatibilitySettings.settingsData.get_Item(i).ccSettings;
			}
		}
		return null;
	}

	public string FindEquivalentSlot(List<string> races, string crossCompatibleSlot, bool overlaysMustMatch = true)
	{
		for (int i = 0; i < races.Count; i++)
		{
			string text = FindEquivalentSlot(races.get_Item(i), crossCompatibleSlot, overlaysMustMatch);
			if (text != "")
			{
				return text;
			}
		}
		return "";
	}

	public string FindEquivalentSlot(string race, string crossCompatibleSlot, bool overlaysMustMatch = true)
	{
		for (int i = 0; i < _crossCompatibilitySettings.settingsData.Count; i++)
		{
			if (_crossCompatibilitySettings.settingsData.get_Item(i).ccRace == race)
			{
				return _crossCompatibilitySettings.settingsData.get_Item(i).GetEquivalentSlot(crossCompatibleSlot, overlaysMustMatch);
			}
		}
		return "";
	}

	public bool GetOverlayCompatibility(string crossCompatibleSlot)
	{
		for (int i = 0; i < _crossCompatibilitySettings.settingsData.Count; i++)
		{
			switch (_crossCompatibilitySettings.settingsData.get_Item(i).GetOverlayCompatibility(crossCompatibleSlot))
			{
			default:
				return false;
			case 1:
				return true;
			case -1:
				break;
			}
		}
		return false;
	}

	public bool GetOverlayCompatibility(string race, string crossCompatibleSlot)
	{
		for (int i = 0; i < _crossCompatibilitySettings.settingsData.Count; i++)
		{
			if (_crossCompatibilitySettings.settingsData.get_Item(i).ccRace == race)
			{
				if (_crossCompatibilitySettings.settingsData.get_Item(i).GetOverlayCompatibility(crossCompatibleSlot) != 1)
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public string GetAssetName()
	{
		return raceName;
	}

	public int GetNameHash()
	{
		return 0;
	}

	public bool UpgradeFromLegacy(DnaConverterBehaviour oldConverter, DynamicDNAConverterController newConverter)
	{
		if (_dnaConverterList.Contains(oldConverter) && _dnaConverterList.Replace(oldConverter, newConverter))
		{
			return true;
		}
		return false;
	}

	public List<string> GetDNANames()
	{
		List<string> list = new List<string>();
		IDNAConverter[] array = dnaConverterList;
		foreach (IDNAConverter iDNAConverter in array)
		{
			if (iDNAConverter is IDynamicDNAConverter)
			{
				DynamicDnaAsset dnaAsset = ((IDynamicDNAConverter)iDNAConverter).dnaAsset;
				list.AddRange(dnaAsset.Names);
			}
		}
		return list;
	}

	public void ResetDNA()
	{
		IDNAConverter[] array = dnaConverterList;
		foreach (IDNAConverter iDNAConverter in array)
		{
			if (iDNAConverter is DynamicDNAConverterController)
			{
				DynamicDNAConverterController dynamicDNAConverterController = iDNAConverter as DynamicDNAConverterController;
				for (int j = 0; j < dynamicDNAConverterController.PluginCount; j++)
				{
					dynamicDNAConverterController.GetPlugin(j).Reset();
				}
			}
		}
	}

	public IDNAConverter[] GetConverters(DnaBase DNA)
	{
		List<IDNAConverter> list = new List<IDNAConverter>();
		for (int i = 0; i < _dnaConverterList.Count; i++)
		{
			if (_dnaConverterList[i].DNATypeHash == DNA.DNATypeHash)
			{
				list.Add(_dnaConverterList[i]);
			}
		}
		return list.ToArray();
	}

	public void AddConverter(IDNAConverter converter)
	{
		_dnaConverterList.Add(converter);
	}

	private void Awake()
	{
		UpdateDictionary();
	}

	public bool Validate()
	{
		bool result = true;
		if (avatarTarget == AvatarTarget.Humanoid && TPose == null)
		{
			if (Debug.isDebugBuild)
			{
				Debug.LogError("Humanoid UMA target missing required TPose data!");
			}
			result = false;
		}
		return result;
	}

	public void UpdateDictionary()
	{
		for (int i = 0; i < _dnaConverterList.Count; i++)
		{
			_dnaConverterList[i].Prepare();
		}
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
		if (_dnaConverterListLegacy.Length != 0 && _dnaConverterList.Length == 0)
		{
			for (int i = 0; i < _dnaConverterListLegacy.Length; i++)
			{
				_dnaConverterList.Add((IDNAConverter)_dnaConverterListLegacy[i]);
			}
		}
	}
}
