namespace Azur.Gameplay.Table;

public struct TDAccessorySub
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>.GetInstance().GetInt(rowOffset, 2);

	public int parameter => TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>.GetInstance().GetInt(rowOffset, 3);

	public int weight => TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>.GetInstance().GetInt(rowOffset, 4);

	public int minValue => TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>.GetInstance().GetInt(rowOffset, 5);

	public int maxValue => TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>.GetInstance().GetInt(rowOffset, 6);

	public int patternId => TDBaseTable<TDAccessorySubTable, TDAccessorySub, int>.GetInstance().GetInt(rowOffset, 7);

	public static bool operator ==(TDAccessorySub left, TDAccessorySub right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessorySub left, TDAccessorySub right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessorySub? left, TDAccessorySub? right)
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

	public static bool operator !=(TDAccessorySub? left, TDAccessorySub? right)
	{
		return !(left == right);
	}
}
