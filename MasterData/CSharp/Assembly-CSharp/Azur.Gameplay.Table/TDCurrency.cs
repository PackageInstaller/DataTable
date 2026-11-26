using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCurrency
{
	public int rowOffset;

	public int id => TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("currency", TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("currency", TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetVString(rowOffset, 2));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("currency", TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] iconSmall => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetVString(rowOffset, 5));

	public string dropPrefab => TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetVString(rowOffset, 6).value;

	public VString dropPrefabVStr => TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetVString(rowOffset, 6);

	public int quality => TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetInt(rowOffset, 7);

	public List<int> way => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetVString(rowOffset, 8));

	public List<LangString> wayDesc => Singleton<TableMgr>.Instance.GetListLangStr("currency", TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetVString(rowOffset, 9));

	public int wayMaterialFill => TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetInt(rowOffset, 10);

	public int showNum => TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetInt(rowOffset, 11);

	public int maxNum => TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetInt(rowOffset, 12);

	public int holdLimit => TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetInstance().GetInt(rowOffset, 13);

	public List<int> GetWayList()
	{
		return ReviewModeTableHelper.GetIntList(10, "way", way);
	}

	public List<LangString> GetWayDescList()
	{
		return ReviewModeTableHelper.GetLangList(10, "wayDesc", wayDesc);
	}

	public static bool operator ==(TDCurrency left, TDCurrency right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCurrency left, TDCurrency right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCurrency? left, TDCurrency? right)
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

	public static bool operator !=(TDCurrency? left, TDCurrency? right)
	{
		return !(left == right);
	}
}
