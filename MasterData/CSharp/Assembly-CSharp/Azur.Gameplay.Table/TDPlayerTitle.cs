using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDPlayerTitle
{
	public int rowOffset;

	public int id => TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetInt(rowOffset, 1);

	public int special => TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("player_title", TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("player_title", TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetVString(rowOffset, 5));

	public int rarity => TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetInt(rowOffset, 6);

	public LangString itemName => Singleton<TableMgr>.Instance.GetLangStr("player_title", TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetVString(rowOffset, 7));

	public LangString itemDesc => Singleton<TableMgr>.Instance.GetLangStr("player_title", TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetVString(rowOffset, 8));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("player_title", TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] itemIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetVString(rowOffset, 10));

	public int itemRarity => TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetVString(rowOffset, 12));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("player_title", TDBaseTable<TDPlayerTitleTable, TDPlayerTitle, int>.GetInstance().GetVString(rowOffset, 13));

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(17, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(17, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDPlayerTitle left, TDPlayerTitle right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlayerTitle left, TDPlayerTitle right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlayerTitle? left, TDPlayerTitle? right)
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

	public static bool operator !=(TDPlayerTitle? left, TDPlayerTitle? right)
	{
		return !(left == right);
	}
}
