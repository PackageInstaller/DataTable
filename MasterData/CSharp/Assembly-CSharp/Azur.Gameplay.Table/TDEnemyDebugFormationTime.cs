namespace Azur.Gameplay.Table;

public struct TDEnemyDebugFormationTime
{
	public int rowOffset;

	public int id => TDBaseTable<TDEnemyDebugFormationTimeTable, TDEnemyDebugFormationTime, int>.GetInstance().GetInt(rowOffset, 0);

	public int time => TDBaseTable<TDEnemyDebugFormationTimeTable, TDEnemyDebugFormationTime, int>.GetInstance().GetInt(rowOffset, 1);

	public static bool operator ==(TDEnemyDebugFormationTime left, TDEnemyDebugFormationTime right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEnemyDebugFormationTime left, TDEnemyDebugFormationTime right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEnemyDebugFormationTime? left, TDEnemyDebugFormationTime? right)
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

	public static bool operator !=(TDEnemyDebugFormationTime? left, TDEnemyDebugFormationTime? right)
	{
		return !(left == right);
	}
}
