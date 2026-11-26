using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDGachaUpReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDGachaUpRewardTable, TDGachaUpReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int upRewardId => TDBaseTable<TDGachaUpRewardTable, TDGachaUpReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int upCount => TDBaseTable<TDGachaUpRewardTable, TDGachaUpReward, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDGachaUpRewardTable, TDGachaUpReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDGachaUpRewardTable, TDGachaUpReward, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDGachaUpReward left, TDGachaUpReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGachaUpReward left, TDGachaUpReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGachaUpReward? left, TDGachaUpReward? right)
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

	public static bool operator !=(TDGachaUpReward? left, TDGachaUpReward? right)
	{
		return !(left == right);
	}
}
