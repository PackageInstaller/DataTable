namespace Azur.Gameplay.Table;

public struct TDAccessoryRarityScore
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryRarityScoreTable, TDAccessoryRarityScore, int>.GetInstance().GetInt(rowOffset, 0);

	public int rarity => TDBaseTable<TDAccessoryRarityScoreTable, TDAccessoryRarityScore, int>.GetInstance().GetInt(rowOffset, 1);

	public int score_min => TDBaseTable<TDAccessoryRarityScoreTable, TDAccessoryRarityScore, int>.GetInstance().GetInt(rowOffset, 2);

	public int score_max => TDBaseTable<TDAccessoryRarityScoreTable, TDAccessoryRarityScore, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDAccessoryRarityScore left, TDAccessoryRarityScore right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryRarityScore left, TDAccessoryRarityScore right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryRarityScore? left, TDAccessoryRarityScore? right)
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

	public static bool operator !=(TDAccessoryRarityScore? left, TDAccessoryRarityScore? right)
	{
		return !(left == right);
	}
}
