using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDJourneyPointReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int point => TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int isBigReward => TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance().GetVString(rowOffset, 3);

	public string rewardShow => TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rewardShowVStr => TDBaseTable<TDJourneyPointRewardTable, TDJourneyPointReward, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDJourneyPointReward left, TDJourneyPointReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDJourneyPointReward left, TDJourneyPointReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDJourneyPointReward? left, TDJourneyPointReward? right)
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

	public static bool operator !=(TDJourneyPointReward? left, TDJourneyPointReward? right)
	{
		return !(left == right);
	}
}
