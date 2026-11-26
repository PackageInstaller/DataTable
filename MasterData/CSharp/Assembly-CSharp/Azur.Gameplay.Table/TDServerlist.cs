using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDServerlist
{
	public int rowOffset;

	public int id => TDBaseTable<TDServerlistTable, TDServerlist, int>.GetInstance().GetInt(rowOffset, 0);

	public string iP => TDBaseTable<TDServerlistTable, TDServerlist, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString iPVStr => TDBaseTable<TDServerlistTable, TDServerlist, int>.GetInstance().GetVString(rowOffset, 1);

	public int port => TDBaseTable<TDServerlistTable, TDServerlist, int>.GetInstance().GetInt(rowOffset, 2);

	public string desc => TDBaseTable<TDServerlistTable, TDServerlist, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString descVStr => TDBaseTable<TDServerlistTable, TDServerlist, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDServerlist left, TDServerlist right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDServerlist left, TDServerlist right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDServerlist? left, TDServerlist? right)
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

	public static bool operator !=(TDServerlist? left, TDServerlist? right)
	{
		return !(left == right);
	}
}
