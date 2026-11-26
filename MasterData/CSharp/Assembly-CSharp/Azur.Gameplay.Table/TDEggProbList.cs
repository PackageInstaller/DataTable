namespace Azur.Gameplay.Table;

public struct TDEggProbList
{
	public int rowOffset;

	public int probList => TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetInstance().GetInt(rowOffset, 0);

	public int probability_SSR => TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetInstance().GetInt(rowOffset, 1);

	public int probability_SR => TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetInstance().GetInt(rowOffset, 2);

	public int probability_R5 => TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetInstance().GetInt(rowOffset, 3);

	public int probability_R4 => TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetInstance().GetInt(rowOffset, 4);

	public int probability_R3 => TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetInstance().GetInt(rowOffset, 5);

	public int probability_R2 => TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetInstance().GetInt(rowOffset, 6);

	public int probability_R1 => TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetInstance().GetInt(rowOffset, 7);

	public int ratio_nonUP_SSR => TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetInstance().GetInt(rowOffset, 8);

	public int ratio_nonUP_SR => TDBaseTable<TDEggProbListTable, TDEggProbList, int>.GetInstance().GetInt(rowOffset, 9);

	public static bool operator ==(TDEggProbList left, TDEggProbList right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEggProbList left, TDEggProbList right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEggProbList? left, TDEggProbList? right)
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

	public static bool operator !=(TDEggProbList? left, TDEggProbList? right)
	{
		return !(left == right);
	}
}
