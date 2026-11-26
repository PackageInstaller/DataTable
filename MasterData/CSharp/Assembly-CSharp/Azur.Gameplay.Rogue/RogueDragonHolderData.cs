using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Rogue;

public class RogueDragonHolderData : BaseRogueData
{
	public struct DragonLevel
	{
		public int m_NowLevel;

		public int m_needType;

		public int m_isUpgradeOrDowngrade;
	}

	private bool m_isDirty = true;

	private List<int> m_dragonList = new List<int>();

	private Dictionary<int, int> m_typeDragon = new Dictionary<int, int>();

	private Dictionary<int, DragonLevel> m_DragonLevelDic = new Dictionary<int, DragonLevel>();

	private Dictionary<int, int> m_lastDragonLevelDic = new Dictionary<int, int>();

	public List<int> dragonList => m_dragonList;

	public Dictionary<int, DragonLevel> dragonLevelDic => m_DragonLevelDic;

	public Dictionary<int, int> dragonLastLevelDic => m_lastDragonLevelDic;

	public Dictionary<int, int> typeLookup
	{
		get
		{
			if (m_isDirty)
			{
				RefreshData();
			}
			return m_typeDragon;
		}
	}

	public void SetDirty()
	{
		m_isDirty = true;
	}

	public void Populate(List<int> dragonList, Dictionary<int, int> dragonDic)
	{
		m_dragonList = dragonList;
		m_lastDragonLevelDic.Clear();
		foreach (KeyValuePair<int, DragonLevel> item in m_DragonLevelDic)
		{
			int key = item.Key;
			DragonLevel value = item.Value;
			m_lastDragonLevelDic.Add(key, value.m_NowLevel);
		}
		RefreshLevel(dragonDic);
		if (m_dragonList.Count > 0)
		{
			m_dragonList.Sort(SortIngDragon);
		}
		SetDirty();
		AzurWorld.rogueMgr.DispatchEvent(ERogueEvent.RefreshDragonsInfo);
	}

	private void RefreshLevel(Dictionary<int, int> dragonDic)
	{
		if (dragonDic == null)
		{
			return;
		}
		foreach (int dragon in m_dragonList)
		{
			if (!dragonDic.TryGetValue(dragon, out var value))
			{
				continue;
			}
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(dragon);
			if (data == null)
			{
				continue;
			}
			if (m_DragonLevelDic.TryGetValue(dragon, out var value2))
			{
				if (value2.m_NowLevel != value)
				{
					value2.m_isUpgradeOrDowngrade = ((value2.m_NowLevel < value) ? 1 : 2);
					value2.m_NowLevel = value;
					m_DragonLevelDic.set_Item(dragon, value2);
				}
			}
			else
			{
				m_DragonLevelDic.Add(dragon, new DragonLevel
				{
					m_needType = data.needCarpType,
					m_NowLevel = value,
					m_isUpgradeOrDowngrade = 0
				});
			}
		}
		if (m_dragonList.Count != m_DragonLevelDic.Count)
		{
			List<int> list = m_DragonLevelDic.Keys.ToList().Except(m_dragonList).ToList();
			for (int i = 0; i < list.Count; i++)
			{
				m_DragonLevelDic.Remove(list.get_Item(i));
			}
		}
	}

	public int GetExclusiveDragonLevel(int type)
	{
		int num = 0;
		foreach (KeyValuePair<int, DragonLevel> item in m_DragonLevelDic)
		{
			if (item.Value.m_needType == type && item.Value.m_isUpgradeOrDowngrade != 0)
			{
				num = item.Key;
				break;
			}
		}
		if (num != 0 && m_DragonLevelDic.TryGetValue(num, out var value))
		{
			value.m_isUpgradeOrDowngrade = 0;
			m_DragonLevelDic.set_Item(num, value);
		}
		return num;
	}

	public int GetExclusiveDragon(int type)
	{
		if (typeLookup.ContainsKey(type))
		{
			return typeLookup.get_Item(type);
		}
		return 0;
	}

	private void RefreshData()
	{
		m_typeDragon.Clear();
		foreach (int dragon in m_dragonList)
		{
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(dragon);
			m_typeDragon.Add(data.needCarpType, dragon);
		}
		m_isDirty = false;
	}

	private int SortIngDragon(int a, int b)
	{
		TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(a);
		TDRogueDragon data2 = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(b);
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
		int nowLevel = m_DragonLevelDic.get_Item(data.id).m_NowLevel;
		int nowLevel2 = m_DragonLevelDic.get_Item(data2.id).m_NowLevel;
		int num2 = nowLevel2.CompareTo(nowLevel);
		if (num2 != 0)
		{
			return num2;
		}
		int typeCount = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetTypeCount(data.needCarpType);
		int num3 = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetTypeCount(data2.needCarpType).CompareTo(typeCount);
		if (num3 != 0)
		{
			return num3;
		}
		int num4 = data2.quality.CompareTo(data.quality);
		if (num4 != 0)
		{
			return num4;
		}
		return a.CompareTo(b);
	}

	public bool HasExisted(int dragonId)
	{
		bool result = false;
		if (m_dragonList.Count == 0)
		{
			return result;
		}
		foreach (int dragon in m_dragonList)
		{
			if (dragon.Equals(dragonId))
			{
				return true;
			}
		}
		return false;
	}

	public override void OnReset()
	{
		m_dragonList.Clear();
		m_DragonLevelDic.Clear();
		m_lastDragonLevelDic.Clear();
		SetDirty();
	}
}
