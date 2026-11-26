namespace Azur.Gameplay.Table;

public struct TDHomeLaborEfficiency
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetInstance().GetInt(rowOffset, 0);

	public int timeReduct => TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetInstance().GetInt(rowOffset, 1);

	public int seedRecycle => TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetInstance().GetInt(rowOffset, 2);

	public int seedHarvest => TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetInstance().GetInt(rowOffset, 3);

	public int waterTimeReduct => TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetInstance().GetInt(rowOffset, 4);

	public int accessoryTimeReduct => TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetInstance().GetInt(rowOffset, 5);

	public int gatherTimeReduct => TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetInstance().GetInt(rowOffset, 6);

	public int eggTimeReduct => TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetInstance().GetInt(rowOffset, 7);

	public int pastureTimeReduct => TDBaseTable<TDHomeLaborEfficiencyTable, TDHomeLaborEfficiency, int>.GetInstance().GetInt(rowOffset, 8);

	public static bool operator ==(TDHomeLaborEfficiency left, TDHomeLaborEfficiency right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeLaborEfficiency left, TDHomeLaborEfficiency right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeLaborEfficiency? left, TDHomeLaborEfficiency? right)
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

	public static bool operator !=(TDHomeLaborEfficiency? left, TDHomeLaborEfficiency? right)
	{
		return !(left == right);
	}
}
