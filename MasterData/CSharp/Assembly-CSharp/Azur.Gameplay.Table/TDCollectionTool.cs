using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCollectionTool
{
	public int rowOffset;

	public int id => TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetInt(rowOffset, 1);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("collection_tool", TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetVString(rowOffset, 2));

	public int weaponId => TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetInt(rowOffset, 3);

	public int rarity => TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetInt(rowOffset, 4);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("collection_tool", TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("collection_tool", TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetVString(rowOffset, 7));

	public int damage => TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetInt(rowOffset, 8);

	public int dropRate => TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetInt(rowOffset, 9);

	public int endurance => TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetInt(rowOffset, 10);

	public int enduranceCost => TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetInt(rowOffset, 11);

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetVString(rowOffset, 12));

	public List<LangString> tag => Singleton<TableMgr>.Instance.GetListLangStr("collection_tool", TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetVString(rowOffset, 13));

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetVString(rowOffset, 14));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("collection_tool", TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetInstance().GetVString(rowOffset, 15));

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(24, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(24, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDCollectionTool left, TDCollectionTool right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCollectionTool left, TDCollectionTool right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCollectionTool? left, TDCollectionTool? right)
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

	public static bool operator !=(TDCollectionTool? left, TDCollectionTool? right)
	{
		return !(left == right);
	}
}
