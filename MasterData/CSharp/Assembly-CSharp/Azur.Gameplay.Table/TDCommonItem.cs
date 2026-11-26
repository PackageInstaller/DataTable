using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.UI.Util;

namespace Azur.Gameplay.Table;

public struct TDCommonItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("common_item", TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("common_item", TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("common_item", TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] filterIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 5));

	public int rarity => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 6);

	public int itemGrade => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 7);

	public int type => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 8);

	public int showNum => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 9);

	public List<LangString> tag => Singleton<TableMgr>.Instance.GetListLangStr("common_item", TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 10));

	public int maxNum => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 11);

	public int stackNum => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 12);

	public int useType => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 13);

	public int bagType => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 14);

	public int subType => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 15);

	public string giftBagReward => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 16).value;

	public VString giftBagRewardVStr => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 16);

	public List<int> useFunction => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 17));

	public int subId => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 18);

	public int rouletteType => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 19);

	public int rouletteTab => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 20);

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 21));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("common_item", TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetVString(rowOffset, 22));

	public int wayMaterialFill => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 23);

	public int isQuickBar => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 24);

	public int effectType => TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetInstance().GetInt(rowOffset, 25);

	public List<int> GetWayList()
	{
		return TDCommonItemTable.GetWay(id);
	}

	public List<LangString> GetWayDescList()
	{
		return TDCommonItemTable.GetWayDesc(id);
	}

	public List<RewardData> OnGetGiftBagRewardList()
	{
		return TDCommonItemTable.GetGiftBagRewardList(id, giftBagReward);
	}

	public static bool operator ==(TDCommonItem left, TDCommonItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonItem left, TDCommonItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonItem? left, TDCommonItem? right)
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

	public static bool operator !=(TDCommonItem? left, TDCommonItem? right)
	{
		return !(left == right);
	}
}
