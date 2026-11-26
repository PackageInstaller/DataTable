namespace Azur.Gameplay.Table;

public struct TDJiyiPavillionLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDJiyiPavillionLevelTable, TDJiyiPavillionLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int open_time => TDBaseTable<TDJiyiPavillionLevelTable, TDJiyiPavillionLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int upgrade_cost_gold => TDBaseTable<TDJiyiPavillionLevelTable, TDJiyiPavillionLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public int idle_reward => TDBaseTable<TDJiyiPavillionLevelTable, TDJiyiPavillionLevel, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDJiyiPavillionLevel left, TDJiyiPavillionLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDJiyiPavillionLevel left, TDJiyiPavillionLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDJiyiPavillionLevel? left, TDJiyiPavillionLevel? right)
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

	public static bool operator !=(TDJiyiPavillionLevel? left, TDJiyiPavillionLevel? right)
	{
		return !(left == right);
	}
}
