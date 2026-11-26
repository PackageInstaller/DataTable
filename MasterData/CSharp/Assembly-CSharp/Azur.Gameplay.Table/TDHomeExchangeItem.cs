using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHomeExchangeItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetInstance().GetInt(rowOffset, 0);

	public int itemId => TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetInstance().GetInt(rowOffset, 2);

	public int price => TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> tag => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetInstance().GetVString(rowOffset, 4));

	public int sortord => TDBaseTable<TDHomeExchangeItemTable, TDHomeExchangeItem, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDHomeExchangeItem left, TDHomeExchangeItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeExchangeItem left, TDHomeExchangeItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeExchangeItem? left, TDHomeExchangeItem? right)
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

	public static bool operator !=(TDHomeExchangeItem? left, TDHomeExchangeItem? right)
	{
		return !(left == right);
	}
}
