using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

public class DynamicRaceLibrary : RaceLibrary
{
	public bool dynamicallyAddFromResources = true;

	[Tooltip("Limit the Global Library search to the following folders (no starting slash and seperate multiple entries with a comma)")]
	public string resourcesFolderPath = "";

	public bool dynamicallyAddFromAssetBundles;

	[Tooltip("Limit the AssetBundles search to the following bundles (no starting slash and seperate multiple entries with a comma)")]
	public string assetBundleNamesToSearch = "";

	public Dictionary<string, List<string>> assetBundlesUsedDict = new Dictionary<string, List<string>>();

	[NonSerialized]
	private bool allStartingAssetsAdded;

	[NonSerialized]
	[HideInInspector]
	public bool downloadAssetsEnabled = true;

	public void Awake()
	{
	}

	public void Start()
	{
		if (Application.isPlaying)
		{
			assetBundlesUsedDict.Clear();
		}
	}

	private void OnDestroy()
	{
	}

	public void ClearEditorAddedAssets()
	{
	}

	public void UpdateDynamicRaceLibrary(bool downloadAssets, int? raceHash = null)
	{
		if ((!allStartingAssetsAdded || raceHash.HasValue) && !raceHash.HasValue && Application.isPlaying && !allStartingAssetsAdded)
		{
			allStartingAssetsAdded = true;
		}
	}

	private void AddRaces(RaceData[] races)
	{
		int num = raceElementList.Length;
		foreach (RaceData race in races)
		{
			AddRace(race);
		}
		if (num != raceElementList.Length && Application.isPlaying && ContextBase.Instance != null)
		{
			ContextBase.Instance.ValidateDictionaries();
		}
	}

	public override void AddRace(RaceData race)
	{
		if (race == null)
		{
			return;
		}
		race.UpdateDictionary();
		try
		{
			base.AddRace(race);
		}
		catch
		{
			List<RaceData> list = new List<RaceData>();
			for (int i = 0; i < raceElementList.Length; i++)
			{
				if (raceElementList[i] != null)
				{
					raceElementList[i].UpdateDictionary();
					list.Add(raceElementList[i]);
				}
			}
			raceElementList = list.ToArray();
			base.AddRace(race);
		}
	}

	public override RaceData GetRace(string raceName)
	{
		return GetRace(raceName);
	}

	public RaceData GetRace(string raceName, bool allowUpdate = true)
	{
		if (raceName == null || raceName.Length == 0)
		{
			return null;
		}
		RaceData race = base.GetRace(raceName);
		if ((race == null) & allowUpdate)
		{
			race = base.GetRace(raceName);
			if (race == null)
			{
				return null;
			}
		}
		return race;
	}

	public override RaceData GetRace(int nameHash)
	{
		return GetRace(nameHash);
	}

	public RaceData GetRace(int nameHash, bool allowUpdate = true)
	{
		if (nameHash == 0)
		{
			return null;
		}
		RaceData race = base.GetRace(nameHash);
		if ((race == null) & allowUpdate)
		{
			UpdateDynamicRaceLibrary(downloadAssets: true, nameHash);
			race = base.GetRace(nameHash);
			if (race == null)
			{
				return null;
			}
		}
		return race;
	}

	public RaceData[] GetAllRacesBase()
	{
		return base.GetAllRaces();
	}

	public override RaceData[] GetAllRaces()
	{
		UpdateDynamicRaceLibrary(downloadAssets: false);
		return base.GetAllRaces();
	}

	public string GetOriginatingAssetBundle(string raceName)
	{
		string text = "";
		if (assetBundlesUsedDict.Count > 0)
		{
			foreach (KeyValuePair<string, List<string>> item in assetBundlesUsedDict)
			{
				if (item.Value.Contains(raceName))
				{
					text = item.Key;
					break;
				}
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
}
