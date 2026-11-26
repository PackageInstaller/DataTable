using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDResourceBarItem
{
	public int rowOffset;

	public int id => TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetInstance().GetInt(rowOffset, 0);

	public int resourceType => TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetInstance().GetInt(rowOffset, 1);

	public int resourceID => TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetInstance().GetInt(rowOffset, 2);

	public string icon => TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString iconVStr => TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetInstance().GetVString(rowOffset, 3);

	public int numType => TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetInstance().GetInt(rowOffset, 4);

	public int isAddSign => TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetInstance().GetInt(rowOffset, 5);

	public int system => TDBaseTable<TDResourceBarItemTable, TDResourceBarItem, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDResourceBarItem left, TDResourceBarItem right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDResourceBarItem left, TDResourceBarItem right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDResourceBarItem? left, TDResourceBarItem? right)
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

	public static bool operator !=(TDResourceBarItem? left, TDResourceBarItem? right)
	{
		return !(left == right);
	}
}
