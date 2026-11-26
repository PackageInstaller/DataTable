using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDGachaAddReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDGachaAddRewardTable, TDGachaAddReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDGachaAddRewardTable, TDGachaAddReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int rarity => TDBaseTable<TDGachaAddRewardTable, TDGachaAddReward, int>.GetInstance().GetInt(rowOffset, 2);

	public int minCount => TDBaseTable<TDGachaAddRewardTable, TDGachaAddReward, int>.GetInstance().GetInt(rowOffset, 3);

	public int maxCount => TDBaseTable<TDGachaAddRewardTable, TDGachaAddReward, int>.GetInstance().GetInt(rowOffset, 4);

	public string reward => TDBaseTable<TDGachaAddRewardTable, TDGachaAddReward, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString rewardVStr => TDBaseTable<TDGachaAddRewardTable, TDGachaAddReward, int>.GetInstance().GetVString(rowOffset, 5);

	public static bool operator ==(TDGachaAddReward left, TDGachaAddReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGachaAddReward left, TDGachaAddReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGachaAddReward? left, TDGachaAddReward? right)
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

	public static bool operator !=(TDGachaAddReward? left, TDGachaAddReward? right)
	{
		return !(left == right);
	}
}
