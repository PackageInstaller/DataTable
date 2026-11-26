using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRogueDragon
{
	private bool m_IsInited;

	private List<(int, int)> m_carpTypeNeedList;

	private Dictionary<int, int> m_carpTypeNeedLookup;

	private Dictionary<int, int> m_carpTypeNeedLevelUp;

	private int m_maxLevel;

	private int m_maxLevelNum;

	public int rowOffset;

	public int costId => cost.SafeGetDataSlient(0, 0);

	public float costNum => cost.SafeGetDataSlient(1, 0);

	public List<(int, int)> carpTypeNeedList
	{
		get
		{
			Inited();
			return m_carpTypeNeedList;
		}
	}

	public Dictionary<int, int> carpTypeNeedLookup
	{
		get
		{
			Inited();
			return m_carpTypeNeedLookup;
		}
	}

	public Dictionary<int, int> carpTypeNeedLevelUp
	{
		get
		{
			Inited();
			return m_carpTypeNeedLevelUp;
		}
	}

	public int maxLevel
	{
		get
		{
			Inited();
			return m_maxLevel;
		}
	}

	public int maxLevelNum
	{
		get
		{
			Inited();
			return m_maxLevelNum;
		}
	}

	public int id => TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetInt(rowOffset, 0);

	public string _common => TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString _commonVStr => TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("rogue_dragon", TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 2));

	public int quality => TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetInt(rowOffset, 3);

	public int order => TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> needCarpTypeNum => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 5));

	public List<List<int>> newneedCarpTypeNum => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 6));

	public int needCarpType => TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> needCarpNum => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> cost => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 9));

	public LangString simpleDesc => Singleton<TableMgr>.Instance.GetLangStr("rogue_dragon", TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 10));

	public List<LangString> newsimpleDesc => Singleton<TableMgr>.Instance.GetListLangStr("rogue_dragon", TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString fullDesc => Singleton<TableMgr>.Instance.GetLangStr("rogue_dragon", TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 12));

	public List<LangString> newfullDesc => Singleton<TableMgr>.Instance.GetListLangStr("rogue_dragon", TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 13));

	public int buffid => TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetInt(rowOffset, 14);

	public List<int> newbuffid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 15));

	public List<int> monsterbuffid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 16));

	public string[] littleicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 17));

	public List<List<string>> newlittleicon => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 18));

	public string[] bigicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 19));

	public List<List<string>> newbigicon => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 20));

	public List<int> battleInfoId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 21));

	public List<int> battleInfoValue => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 22));

	public List<int> battleInfoPercentValue => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetInstance().GetVString(rowOffset, 23));

	public string GetIcon(int index)
	{
		List<string> list = newlittleicon.SafeGetDataSlient(index);
		if (list == null)
		{
			return string.Empty;
		}
		return list.SafeGetDataSlient(0);
	}

	private void Inited()
	{
		if (m_IsInited)
		{
			return;
		}
		m_IsInited = true;
		m_carpTypeNeedLookup = new Dictionary<int, int>();
		m_carpTypeNeedLevelUp = new Dictionary<int, int>();
		m_carpTypeNeedList = new List<(int, int)>();
		List<List<int>> list = new List<List<int>>(needCarpTypeNum);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).Count == 2)
			{
				m_carpTypeNeedList.Add((list.get_Item(i).get_Item(0), list.get_Item(i).get_Item(1)));
				m_carpTypeNeedLookup.set_Item(list.get_Item(i).get_Item(0), list.get_Item(i).get_Item(1));
			}
		}
		List<int> list2 = new List<int>(needCarpNum);
		for (int j = 0; j < list2.Count; j++)
		{
			m_maxLevel = j;
			m_carpTypeNeedLevelUp.Add(j, list2.get_Item(j));
		}
		m_maxLevelNum = m_carpTypeNeedLevelUp.get_Item(maxLevel);
	}

	public static bool operator ==(TDRogueDragon left, TDRogueDragon right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueDragon left, TDRogueDragon right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueDragon? left, TDRogueDragon? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDRogueDragon? left, TDRogueDragon? right)
	{
		return !(left == right);
	}
}
