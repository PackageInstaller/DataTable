namespace Azur.Gameplay.Table;

public struct TDGameEventsCulRank
{
	public int rowOffset;

	public int iD => TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemid => TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance().GetInt(rowOffset, 1);

	public int rank => TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance().GetInt(rowOffset, 2);

	public int needTotalAttr => TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance().GetInt(rowOffset, 3);

	public int coefficient => TDBaseTable<TDGameEventsCulRankTable, TDGameEventsCulRank, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDGameEventsCulRank left, TDGameEventsCulRank right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulRank left, TDGameEventsCulRank right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulRank? left, TDGameEventsCulRank? right)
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

	public static bool operator !=(TDGameEventsCulRank? left, TDGameEventsCulRank? right)
	{
		return !(left == right);
	}
}
