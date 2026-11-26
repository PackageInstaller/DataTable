using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAccessory
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("accessory", TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 1));

	public int rarity => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 2);

	public int type => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 3);

	public int headRank => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 4);

	public int position => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 5);

	public int setId => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 6);

	public int mainAttr => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 7);

	public int elementAttr => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 8);

	public int subAttr => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 9);

	public int subParameter => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 10);

	public int exp => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 11);

	public int smelt_point => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 12);

	public string refreshCost1 => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString refreshCost1VStr => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 13);

	public string refreshCost2 => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString refreshCost2VStr => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 14);

	public string[] texture => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 15));

	public int commonItemId => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 16);

	public int provideLaborExp => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetInt(rowOffset, 17);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("accessory", TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 18));

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 19));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("accessory", TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 20));

	public string smeltReturn => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 21).value;

	public VString smeltReturnVStr => TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetInstance().GetVString(rowOffset, 21);

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(15, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(15, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDAccessory left, TDAccessory right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessory left, TDAccessory right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessory? left, TDAccessory? right)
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

	public static bool operator !=(TDAccessory? left, TDAccessory? right)
	{
		return !(left == right);
	}
}
