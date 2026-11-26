namespace Azur.Gameplay.Table;

public struct TDOptionDataTotal
{
	public int rowOffset;

	public int id => TDBaseTable<TDOptionDataTotalTable, TDOptionDataTotal, int>.GetInstance().GetInt(rowOffset, 0);

	public int level2 => TDBaseTable<TDOptionDataTotalTable, TDOptionDataTotal, int>.GetInstance().GetInt(rowOffset, 1);

	public int level3 => TDBaseTable<TDOptionDataTotalTable, TDOptionDataTotal, int>.GetInstance().GetInt(rowOffset, 2);

	public int level4 => TDBaseTable<TDOptionDataTotalTable, TDOptionDataTotal, int>.GetInstance().GetInt(rowOffset, 3);

	public int level5 => TDBaseTable<TDOptionDataTotalTable, TDOptionDataTotal, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDOptionDataTotal left, TDOptionDataTotal right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDOptionDataTotal left, TDOptionDataTotal right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDOptionDataTotal? left, TDOptionDataTotal? right)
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

	public static bool operator !=(TDOptionDataTotal? left, TDOptionDataTotal? right)
	{
		return !(left == right);
	}
}
