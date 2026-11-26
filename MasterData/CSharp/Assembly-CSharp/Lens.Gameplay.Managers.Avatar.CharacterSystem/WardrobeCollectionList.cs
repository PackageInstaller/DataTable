using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Managers.Avatar.CharacterSystem;

[Serializable]
public class WardrobeCollectionList
{
	public List<WardrobeSet> sets = new List<WardrobeSet>();

	public List<WardrobeSettings> this[string key]
	{
		get
		{
			return GetValue(key);
		}
		set
		{
			SetValue(key, value);
		}
	}

	public void Clear()
	{
		sets = new List<WardrobeSet>();
	}

	public bool Contains(string race)
	{
		bool result = false;
		for (int i = 0; i < sets.Count; i++)
		{
			if (sets.get_Item(i).targetRace == race)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public void Add(string race)
	{
		if (!Contains(race))
		{
			sets.Add(new WardrobeSet(race));
		}
	}

	public void Add(string race, List<WardrobeSettings> settings)
	{
		if (!Contains(race))
		{
			sets.Add(new WardrobeSet(race, settings));
		}
	}

	public void Remove(string race)
	{
		if (!Contains(race))
		{
			return;
		}
		List<WardrobeSet> list = new List<WardrobeSet>(sets.Count - 1);
		for (int i = 0; i < sets.Count; i++)
		{
			if (sets.get_Item(i).targetRace != race)
			{
				list.Add(new WardrobeSet(sets.get_Item(i).targetRace, sets.get_Item(i).wardrobeSet));
			}
		}
		sets = list;
	}

	public List<string> GetAllRacesInCollection()
	{
		List<string> list = new List<string>();
		for (int i = 0; i < sets.Count; i++)
		{
			list.Add(sets.get_Item(i).targetRace);
		}
		return list;
	}

	public List<string> GetAllRecipeNamesInCollection(string forRace = "")
	{
		List<string> list = new List<string>();
		for (int i = 0; i < sets.Count; i++)
		{
			if (forRace != "" && sets.get_Item(i).targetRace != forRace)
			{
				continue;
			}
			for (int j = 0; j < sets.get_Item(i).wardrobeSet.Count; j++)
			{
				if (sets.get_Item(i).wardrobeSet.get_Item(j).recipe != "")
				{
					list.Add(sets.get_Item(i).wardrobeSet.get_Item(j).recipe);
				}
			}
		}
		return list;
	}

	protected List<WardrobeSettings> GetValue(string key)
	{
		for (int i = 0; i < sets.Count; i++)
		{
			if (sets.get_Item(i).targetRace == key)
			{
				return sets.get_Item(i).wardrobeSet;
			}
		}
		return new List<WardrobeSettings>();
	}

	protected void SetValue(string key, List<WardrobeSettings> value)
	{
		for (int i = 0; i < sets.Count; i++)
		{
			if (sets.get_Item(i).targetRace == key)
			{
				sets.get_Item(i).wardrobeSet = value;
			}
		}
	}
}
