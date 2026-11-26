namespace Azur.Gameplay.Table;

public struct TDShareReward
{
	public int rowOffset;

	public int rewardId => TDBaseTable<TDShareRewardTable, TDShareReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int rewardType => TDBaseTable<TDShareRewardTable, TDShareReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int shareDrop => TDBaseTable<TDShareRewardTable, TDShareReward, int>.GetInstance().GetInt(rowOffset, 2);

	public static bool operator ==(TDShareReward left, TDShareReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDShareReward left, TDShareReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDShareReward? left, TDShareReward? right)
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

	public static bool operator !=(TDShareReward? left, TDShareReward? right)
	{
		return !(left == right);
	}
}
