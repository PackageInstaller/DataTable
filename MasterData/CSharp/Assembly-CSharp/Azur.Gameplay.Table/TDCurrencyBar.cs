using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDCurrencyBar
{
	public int rowOffset;

	public int id => TDBaseTable<TDCurrencyBarTable, TDCurrencyBar, int>.GetInstance().GetInt(rowOffset, 0);

	public int classify => TDBaseTable<TDCurrencyBarTable, TDCurrencyBar, int>.GetInstance().GetInt(rowOffset, 1);

	public int viewType => TDBaseTable<TDCurrencyBarTable, TDCurrencyBar, int>.GetInstance().GetInt(rowOffset, 2);

	public List<List<int>> currencyList => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDCurrencyBarTable, TDCurrencyBar, int>.GetInstance().GetVString(rowOffset, 3));

	public List<int> showJump => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDCurrencyBarTable, TDCurrencyBar, int>.GetInstance().GetVString(rowOffset, 4));

	public string _desc => TDBaseTable<TDCurrencyBarTable, TDCurrencyBar, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString _descVStr => TDBaseTable<TDCurrencyBarTable, TDCurrencyBar, int>.GetInstance().GetVString(rowOffset, 5);

	public static bool operator ==(TDCurrencyBar left, TDCurrencyBar right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCurrencyBar left, TDCurrencyBar right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCurrencyBar? left, TDCurrencyBar? right)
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

	public static bool operator !=(TDCurrencyBar? left, TDCurrencyBar? right)
	{
		return !(left == right);
	}
}
