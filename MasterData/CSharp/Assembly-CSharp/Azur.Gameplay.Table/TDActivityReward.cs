using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDActivityReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDActivityRewardTable, TDActivityReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int taskType => TDBaseTable<TDActivityRewardTable, TDActivityReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int requireActivity => TDBaseTable<TDActivityRewardTable, TDActivityReward, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDActivityRewardTable, TDActivityReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDActivityRewardTable, TDActivityReward, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDActivityReward left, TDActivityReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDActivityReward left, TDActivityReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDActivityReward? left, TDActivityReward? right)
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

	public static bool operator !=(TDActivityReward? left, TDActivityReward? right)
	{
		return !(left == right);
	}
}
