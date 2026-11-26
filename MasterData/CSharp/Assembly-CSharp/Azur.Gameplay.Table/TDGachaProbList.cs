namespace Azur.Gameplay.Table;

public struct TDGachaProbList
{
	public int rowOffset;

	public int probList => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 0);

	public int probability_SSR => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 1);

	public int probability_SR => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 2);

	public int probability_R => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 3);

	public int ratio_up_SSR_hero => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 4);

	public int ratio_up_SSR_soulessence => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 5);

	public int ratio_nonUP_SSR_hero => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 6);

	public int ratio_nonUP_SSR_soulessence => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 7);

	public int ratio_up_SR_hero => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 8);

	public int ratio_up_SR_soulessence => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 9);

	public int ratio_nonUP_SR_hero => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 10);

	public int ratio_nonUP_SR_soulessence => TDBaseTable<TDGachaProbListTable, TDGachaProbList, int>.GetInstance().GetInt(rowOffset, 11);

	public static bool operator ==(TDGachaProbList left, TDGachaProbList right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGachaProbList left, TDGachaProbList right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGachaProbList? left, TDGachaProbList? right)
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

	public static bool operator !=(TDGachaProbList? left, TDGachaProbList? right)
	{
		return !(left == right);
	}
}
