namespace Azur.Gameplay.Table;

public struct TDWorldDifficultyObjLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldDifficultyObjLevelTable, TDWorldDifficultyObjLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupid => TDBaseTable<TDWorldDifficultyObjLevelTable, TDWorldDifficultyObjLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int difficultLv => TDBaseTable<TDWorldDifficultyObjLevelTable, TDWorldDifficultyObjLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public int monsterLevel => TDBaseTable<TDWorldDifficultyObjLevelTable, TDWorldDifficultyObjLevel, int>.GetInstance().GetInt(rowOffset, 3);

	public int mapid => TDBaseTable<TDWorldDifficultyObjLevelTable, TDWorldDifficultyObjLevel, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDWorldDifficultyObjLevel left, TDWorldDifficultyObjLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldDifficultyObjLevel left, TDWorldDifficultyObjLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldDifficultyObjLevel? left, TDWorldDifficultyObjLevel? right)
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

	public static bool operator !=(TDWorldDifficultyObjLevel? left, TDWorldDifficultyObjLevel? right)
	{
		return !(left == right);
	}
}
