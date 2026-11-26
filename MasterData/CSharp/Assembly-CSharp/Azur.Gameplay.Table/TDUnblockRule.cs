namespace Azur.Gameplay.Table;

public struct TDUnblockRule
{
	public int rowOffset;

	public int id => TDBaseTable<TDUnblockRuleTable, TDUnblockRule, int>.GetInstance().GetInt(rowOffset, 0);

	public int spawnerID => TDBaseTable<TDUnblockRuleTable, TDUnblockRule, int>.GetInstance().GetInt(rowOffset, 1);

	public int spawnerType => TDBaseTable<TDUnblockRuleTable, TDUnblockRule, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDUnblockRule left, TDUnblockRule right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDUnblockRule left, TDUnblockRule right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDUnblockRule? left, TDUnblockRule? right)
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

	public static bool operator !=(TDUnblockRule? left, TDUnblockRule? right)
	{
		return !(left == right);
	}
}
