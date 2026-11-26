using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDTowerReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDTowerRewardTable, TDTowerReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int score => TDBaseTable<TDTowerRewardTable, TDTowerReward, int>.GetInstance().GetInt(rowOffset, 1);

	public string reward => TDBaseTable<TDTowerRewardTable, TDTowerReward, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString rewardVStr => TDBaseTable<TDTowerRewardTable, TDTowerReward, int>.GetInstance().GetVString(rowOffset, 2);

	public static bool operator ==(TDTowerReward left, TDTowerReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTowerReward left, TDTowerReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTowerReward? left, TDTowerReward? right)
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

	public static bool operator !=(TDTowerReward? left, TDTowerReward? right)
	{
		return !(left == right);
	}
}
