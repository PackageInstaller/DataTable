using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDCommonTimelimitItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetInt(rowOffset, 1);

	public int itemId => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetInt(rowOffset, 2);

	public int itemNum => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetInt(rowOffset, 3);

	public int existType => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetInt(rowOffset, 4);

	public int existParam => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetInt(rowOffset, 5);

	public int existParam2 => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetInt(rowOffset, 6);

	public string existParam3 => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString existParam3VStr => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetVString(rowOffset, 7);

	public string exchangeItem => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString exchangeItemVStr => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetVString(rowOffset, 8);

	public int mailId => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetInt(rowOffset, 9);

	public int mailgroudId => TDBaseTable<TDCommonTimelimitItemTable, TDCommonTimelimitItem, int>.GetInstance().GetInt(rowOffset, 10);

	public static bool operator ==(TDCommonTimelimitItem left, TDCommonTimelimitItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonTimelimitItem left, TDCommonTimelimitItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonTimelimitItem? left, TDCommonTimelimitItem? right)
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

	public static bool operator !=(TDCommonTimelimitItem? left, TDCommonTimelimitItem? right)
	{
		return !(left == right);
	}
}
