using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameActivityCurrency
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_activity_currency", TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetVString(rowOffset, 1));

	public string _note => TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString _noteVStr => TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetVString(rowOffset, 2);

	public LangString desc => Singleton<TableMgr>.Instance.GetLangStr("game_activity_currency", TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString specialDesc => Singleton<TableMgr>.Instance.GetLangStr("game_activity_currency", TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetVString(rowOffset, 4));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetVString(rowOffset, 5));

	public string[] iconSmall => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetVString(rowOffset, 6));

	public int quality => TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetInt(rowOffset, 7);

	public int way1 => TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetInt(rowOffset, 8);

	public LangString way1desc => Singleton<TableMgr>.Instance.GetLangStr("game_activity_currency", TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetVString(rowOffset, 9));

	public int way2 => TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetInt(rowOffset, 10);

	public LangString way2desc => Singleton<TableMgr>.Instance.GetLangStr("game_activity_currency", TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetVString(rowOffset, 11));

	public int way3 => TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetInt(rowOffset, 12);

	public LangString way3desc => Singleton<TableMgr>.Instance.GetLangStr("game_activity_currency", TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetVString(rowOffset, 13));

	public int maxNum => TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetInt(rowOffset, 14);

	public int isclear => TDBaseTable<TDGameActivityCurrencyTable, TDGameActivityCurrency, int>.GetInstance().GetInt(rowOffset, 15);

	public static bool operator ==(TDGameActivityCurrency left, TDGameActivityCurrency right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameActivityCurrency left, TDGameActivityCurrency right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameActivityCurrency? left, TDGameActivityCurrency? right)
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

	public static bool operator !=(TDGameActivityCurrency? left, TDGameActivityCurrency? right)
	{
		return !(left == right);
	}
}
