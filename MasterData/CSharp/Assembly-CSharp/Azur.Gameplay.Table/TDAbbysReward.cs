using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDAbbysReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int num => TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDAbbysRewardTable, TDAbbysReward, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDAbbysReward left, TDAbbysReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAbbysReward left, TDAbbysReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAbbysReward? left, TDAbbysReward? right)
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

	public static bool operator !=(TDAbbysReward? left, TDAbbysReward? right)
	{
		return !(left == right);
	}
}
