using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDRogueReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int rewardGroupId => TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int difficulty => TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance().GetInt(rowOffset, 2);

	public string rewardDisplay => TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardDisplayVStr => TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance().GetVString(rowOffset, 3);

	public string rewardDisplayShow => TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString rewardDisplayShowVStr => TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance().GetVString(rowOffset, 4);

	public string firstPassReward => TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString firstPassRewardVStr => TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance().GetVString(rowOffset, 5);

	public int difficultygather => TDBaseTable<TDRogueRewardTable, TDRogueReward, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDRogueReward left, TDRogueReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueReward left, TDRogueReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueReward? left, TDRogueReward? right)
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

	public static bool operator !=(TDRogueReward? left, TDRogueReward? right)
	{
		return !(left == right);
	}
}
