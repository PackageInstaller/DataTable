namespace Azur.Gameplay.Table;

public struct TDAccessoryScoreRule
{
	public int rowOffset;

	public int score_intervil_min => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 0);

	public int score_intervil_max => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 1);

	public int rarity_probability_0 => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 2);

	public int score_max_0 => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 3);

	public int rarity_probability_1 => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 4);

	public int score_max_1 => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 5);

	public int rarity_probability_2 => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 6);

	public int score_max_2 => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 7);

	public int rarity_probability_3 => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 8);

	public int score_max_3 => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 9);

	public int rarity_probability_4 => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 10);

	public int score_max_4 => TDBaseTable<TDAccessoryScoreRuleTable, TDAccessoryScoreRule, int>.GetInstance().GetInt(rowOffset, 11);

	public static bool operator ==(TDAccessoryScoreRule left, TDAccessoryScoreRule right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryScoreRule left, TDAccessoryScoreRule right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryScoreRule? left, TDAccessoryScoreRule? right)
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

	public static bool operator !=(TDAccessoryScoreRule? left, TDAccessoryScoreRule? right)
	{
		return !(left == right);
	}
}
