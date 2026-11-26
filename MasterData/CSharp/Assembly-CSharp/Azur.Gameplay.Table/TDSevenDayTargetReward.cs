using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDSevenDayTargetReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int count => TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetInstance().GetInt(rowOffset, 1);

	public string reward => TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString rewardVStr => TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetInstance().GetVString(rowOffset, 2);

	public string showreward => TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString showrewardVStr => TDBaseTable<TDSevenDayTargetRewardTable, TDSevenDayTargetReward, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDSevenDayTargetReward left, TDSevenDayTargetReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDSevenDayTargetReward left, TDSevenDayTargetReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDSevenDayTargetReward? left, TDSevenDayTargetReward? right)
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

	public static bool operator !=(TDSevenDayTargetReward? left, TDSevenDayTargetReward? right)
	{
		return !(left == right);
	}
}
