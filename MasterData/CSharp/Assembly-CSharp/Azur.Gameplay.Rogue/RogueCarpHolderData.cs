using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Rogue;

public class RogueCarpHolderData : BaseRogueData
{
	private bool m_isDirty = true;

	private List<int> m_carpList = new List<int>();

	private Dictionary<int, List<int>> m_typeLookup = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> m_lastTypeLookup = new Dictionary<int, List<int>>();

	public List<int> carpList => m_carpList;

	public Dictionary<int, List<int>> typeLookup
	{
		get
		{
			if (m_isDirty)
			{
				RefreshData();
			}
			return m_typeLookup;
		}
	}

	public Dictionary<int, List<int>> lastTypeLookup
	{
		get
		{
			if (m_isDirty)
			{
				RefreshData();
			}
			return m_lastTypeLookup;
		}
	}

	public void SetDirty()
	{
		m_isDirty = true;
	}

	public override void OnReset()
	{
		m_carpList.Clear();
		m_typeLookup.Clear();
		m_lastTypeLookup.Clear();
		SetDirty();
	}

	public void Populate(uint[] carps)
	{
		m_carpList.Clear();
		for (int i = 0; i < carps.Length; i++)
		{
			m_carpList.Add((int)carps[i]);
		}
		if (m_carpList.Count > 0)
		{
			m_carpList.Sort(SortIngCarp);
		}
		SetDirty();
		AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RefreshCarpsInfo);
	}

	public int GetTypeCount(int type)
	{
		if (typeLookup.TryGetValue(type, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public int GetLastTypeCount(int type)
	{
		if (lastTypeLookup.TryGetValue(type, out var value))
		{
			return value.Count;
		}
		return 0;
	}

	public bool IsDragonEnable(int dragonID)
	{
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(dragonID);
		if (data != null)
		{
			foreach (var (key, num) in data.carpTypeNeedList)
			{
				if ((typeLookup.TryGetValue(key, out var value) ? value.Count : 0) < num)
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	public List<int> GetDragonEvolution(int needCarpType)
	{
		if (!typeLookup.TryGetValue(needCarpType, out var value))
		{
			return null;
		}
		return value;
	}

	private void RefreshData()
	{
		m_lastTypeLookup.Clear();
		foreach (KeyValuePair<int, List<int>> item in m_lastTypeLookup)
		{
			m_lastTypeLookup.Add(item.Key, new List<int>(item.Value));
		}
		m_typeLookup.Clear();
		foreach (int carp in m_carpList)
		{
			TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(carp);
			if (data != null)
			{
				if (!m_typeLookup.ContainsKey(data.type))
				{
					m_typeLookup.set_Item(data.type, new List<int>());
				}
				m_typeLookup.get_Item(data.type).Add(carp);
			}
		}
		m_isDirty = false;
	}

	private int SortIngCarp(int a, int b)
	{
		TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(a);
		TDRogueCarp data2 = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(b);
		int value = ((data == null) ? 1 : 0);
		int num = ((data2 == null) ? 1 : 0).CompareTo(value);
		if (num != 0)
		{
			return num;
		}
		if (data == null && data2 == null)
		{
			return 0;
		}
		int num2 = data2.quality.CompareTo(data.quality);
		if (num2 != 0)
		{
			return num2;
		}
		return a.CompareTo(b);
	}
}
