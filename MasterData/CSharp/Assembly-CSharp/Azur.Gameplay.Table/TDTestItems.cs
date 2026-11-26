using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDTestItems
{
	public int rowOffset;

	public int id => TDBaseTable<TDTestItemsTable, TDTestItems, int>.GetInstance().GetInt(rowOffset, 0);

	public string testItems => TDBaseTable<TDTestItemsTable, TDTestItems, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString testItemsVStr => TDBaseTable<TDTestItemsTable, TDTestItems, int>.GetInstance().GetVString(rowOffset, 1);

	public static bool operator ==(TDTestItems left, TDTestItems right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTestItems left, TDTestItems right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTestItems? left, TDTestItems? right)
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

	public static bool operator !=(TDTestItems? left, TDTestItems? right)
	{
		return !(left == right);
	}
}
