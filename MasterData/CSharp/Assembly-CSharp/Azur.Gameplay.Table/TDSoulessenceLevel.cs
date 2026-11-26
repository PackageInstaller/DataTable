namespace Azur.Gameplay.Table;

public struct TDSoulessenceLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDSoulessenceLevelTable, TDSoulessenceLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int lv => TDBaseTable<TDSoulessenceLevelTable, TDSoulessenceLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int rarity => TDBaseTable<TDSoulessenceLevelTable, TDSoulessenceLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public int exp => TDBaseTable<TDSoulessenceLevelTable, TDSoulessenceLevel, int>.GetInstance().GetInt(rowOffset, 3);

	public int exp_all => TDBaseTable<TDSoulessenceLevelTable, TDSoulessenceLevel, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDSoulessenceLevel left, TDSoulessenceLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSoulessenceLevel left, TDSoulessenceLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSoulessenceLevel? left, TDSoulessenceLevel? right)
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

	public static bool operator !=(TDSoulessenceLevel? left, TDSoulessenceLevel? right)
	{
		return !(left == right);
	}
}
