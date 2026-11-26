using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Table;

namespace Azur.Gameplay.Rogue;

public class RogueIllustratedData : BaseRogueData
{
	private List<RogueDragonIllustratedData> m_dragonList = new List<RogueDragonIllustratedData>();

	private Dictionary<int, RogueDragonIllustratedData> m_dragonDict = new Dictionary<int, RogueDragonIllustratedData>();

	private List<TDRogueCarp> m_carpList = new List<TDRogueCarp>();

	private Dictionary<int, List<TDRogueCarp>> m_carpDict = new Dictionary<int, List<TDRogueCarp>>(60);

	public List<RogueDragonIllustratedData> DragonList => m_dragonList;

	public Dictionary<int, RogueDragonIllustratedData> DragonDict => m_dragonDict;

	public List<TDRogueCarp> CarpList => m_carpList;

	public Dictionary<int, List<TDRogueCarp>> CarpDict => m_carpDict;

	public void InitDragonList()
	{
		m_dragonList.Clear();
		m_dragonDict.Clear();
		foreach (KeyValuePair<int, TDRogueDragon> item in TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance())
		{
			TDRogueDragon value = item.Value;
			RogueDragonIllustratedData rogueDragonIllustratedData = new RogueDragonIllustratedData();
			rogueDragonIllustratedData.cfg = value;
			m_dragonList.Add(rogueDragonIllustratedData);
			m_dragonDict.set_Item(value.id, rogueDragonIllustratedData);
		}
		m_dragonList = (from x in m_dragonList
			orderby x.HasUnlocked() descending, x.cfg.order
			select x).ToList();
	}

	public void InitCarpDict()
	{
		m_carpDict.Clear();
		m_carpList.Clear();
		foreach (KeyValuePair<int, TDRogueCarp> item in TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance())
		{
			TDRogueCarp value = item.Value;
			int type = value.type;
			if (!m_carpDict.ContainsKey(type))
			{
				m_carpDict.Add(type, new List<TDRogueCarp>());
			}
			m_carpDict.get_Item(type).Add(value);
			m_carpList.Add(value);
		}
		foreach (KeyValuePair<int, List<TDRogueCarp>> item2 in m_carpDict)
		{
			item2.Value.Sort(SortCarpLogic);
		}
		m_carpList.Sort(SortCarpLogic);
	}

	private int SortCarpLogic(TDRogueCarp a, TDRogueCarp b)
	{
		int num = b.quality.CompareTo(a.quality);
		if (num != 0)
		{
			return num;
		}
		return a.id.CompareTo(b.id);
	}

	public int GetUnlockedDragonNum()
	{
		int num = 0;
		foreach (RogueDragonIllustratedData dragon in m_dragonList)
		{
			if (dragon.HasUnlocked())
			{
				num++;
			}
		}
		return num;
	}

	public List<RogueDragonIllustratedData> GetDragonList()
	{
		if (m_dragonList.Count == 0)
		{
			InitDragonList();
		}
		return m_dragonList;
	}

	public List<TDRogueCarp> GetCarpListByType(int type)
	{
		if (m_carpDict != null && m_carpDict.ContainsKey(type))
		{
			return m_carpDict.get_Item(type);
		}
		return null;
	}

	public RogueDragonIllustratedData GetDragonDataById(int id)
	{
		if (m_dragonDict.ContainsKey(id))
		{
			return m_dragonDict.get_Item(id);
		}
		return null;
	}

	public override void OnReset()
	{
		m_dragonList.Clear();
		m_dragonDict.Clear();
		m_carpList.Clear();
		m_carpDict.Clear();
	}
}
