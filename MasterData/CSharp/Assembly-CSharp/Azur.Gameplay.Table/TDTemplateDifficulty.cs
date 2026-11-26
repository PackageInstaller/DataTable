namespace Azur.Gameplay.Table;

public struct TDTemplateDifficulty
{
	public int rowOffset;

	public int id => TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetInstance().GetInt(rowOffset, 0);

	public int difficulty => TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetInstance().GetInt(rowOffset, 2);

	public int level => TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetInstance().GetInt(rowOffset, 3);

	public int baseAttribute => TDBaseTable<TDTemplateDifficultyTable, TDTemplateDifficulty, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDTemplateDifficulty left, TDTemplateDifficulty right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTemplateDifficulty left, TDTemplateDifficulty right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTemplateDifficulty? left, TDTemplateDifficulty? right)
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

	public static bool operator !=(TDTemplateDifficulty? left, TDTemplateDifficulty? right)
	{
		return !(left == right);
	}
}
