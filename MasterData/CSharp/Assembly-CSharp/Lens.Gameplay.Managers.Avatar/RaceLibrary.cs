using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.Avatar;

public class RaceLibrary : RaceLibraryBase
{
	[SerializeField]
	protected RaceData[] raceElementList = new RaceData[0];

	private Dictionary<string, RaceData> raceDictionary;

	private void Awake()
	{
		ValidateDictionary();
	}

	public override void ValidateDictionary()
	{
		if (raceDictionary == null)
		{
			raceDictionary = new Dictionary<string, RaceData>();
			UpdateDictionary();
		}
	}

	public override void UpdateDictionary()
	{
		ValidateDictionary();
		raceDictionary.Clear();
		for (int i = 0; i < raceElementList.Length; i++)
		{
			if ((bool)raceElementList[i])
			{
				raceElementList[i].UpdateDictionary();
				if (!raceDictionary.ContainsKey(raceElementList[i].raceName))
				{
					raceDictionary.Add(raceElementList[i].raceName, raceElementList[i]);
				}
			}
		}
	}

	public override void AddRace(RaceData race)
	{
		if (race == null)
		{
			return;
		}
		ValidateDictionary();
		for (int i = 0; i < raceElementList.Length; i++)
		{
			if (raceElementList[i].raceName == race.raceName)
			{
				raceElementList[i] = race;
				return;
			}
		}
		RaceData[] array = new RaceData[raceElementList.Length + 1];
		Array.Copy(raceElementList, array, raceElementList.Length);
		array[raceElementList.Length] = race;
		raceElementList = array;
		raceDictionary.Add(race.raceName, race);
	}

	public override RaceData HasRace(string raceName)
	{
		if (raceName == null || raceName.Length == 0)
		{
			return null;
		}
		ValidateDictionary();
		if (!raceDictionary.TryGetValue(raceName, out var value))
		{
			return null;
		}
		return value;
	}

	public override RaceData HasRace(int raceHash)
	{
		if (raceHash == 0)
		{
			return null;
		}
		ValidateDictionary();
		foreach (string key in raceDictionary.Keys)
		{
			if (AvatarUtils.StringToHash(key) == raceHash)
			{
				return raceDictionary.get_Item(key);
			}
		}
		return null;
	}

	public override RaceData GetRace(string raceName)
	{
		if (raceName == null || raceName.Length == 0)
		{
			return null;
		}
		ValidateDictionary();
		if (!raceDictionary.TryGetValue(raceName, out var value))
		{
			return null;
		}
		return value;
	}

	public override RaceData GetRace(int raceHash)
	{
		if (raceHash == 0)
		{
			return null;
		}
		ValidateDictionary();
		foreach (string key in raceDictionary.Keys)
		{
			if (AvatarUtils.StringToHash(key) == raceHash)
			{
				return raceDictionary.get_Item(key);
			}
		}
		return null;
	}

	public override RaceData[] GetAllRaces()
	{
		return raceElementList;
	}
}
