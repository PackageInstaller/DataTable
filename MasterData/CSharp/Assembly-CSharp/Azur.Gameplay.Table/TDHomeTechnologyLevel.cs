namespace Azur.Gameplay.Table;

public struct TDHomeTechnologyLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDHomeTechnologyLevelTable, TDHomeTechnologyLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int technologyCount => TDBaseTable<TDHomeTechnologyLevelTable, TDHomeTechnologyLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDHomeTechnologyLevel left, TDHomeTechnologyLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHomeTechnologyLevel left, TDHomeTechnologyLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHomeTechnologyLevel? left, TDHomeTechnologyLevel? right)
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

	public static bool operator !=(TDHomeTechnologyLevel? left, TDHomeTechnologyLevel? right)
	{
		return !(left == right);
	}
}
