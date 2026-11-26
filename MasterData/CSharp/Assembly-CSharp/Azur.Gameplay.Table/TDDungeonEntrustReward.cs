using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDDungeonEntrustReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int starNum => TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>.GetInstance().GetInt(rowOffset, 1);

	public string reward => TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString rewardVStr => TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>.GetInstance().GetVString(rowOffset, 2);

	public int dungeonEntrustType => TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>.GetInstance().GetInt(rowOffset, 3);

	public int dungeonEntrustGroup => TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>.GetInstance().GetInt(rowOffset, 4);

	public int timelimit => TDBaseTable<TDDungeonEntrustRewardTable, TDDungeonEntrustReward, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDDungeonEntrustReward left, TDDungeonEntrustReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDungeonEntrustReward left, TDDungeonEntrustReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDungeonEntrustReward? left, TDDungeonEntrustReward? right)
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

	public static bool operator !=(TDDungeonEntrustReward? left, TDDungeonEntrustReward? right)
	{
		return !(left == right);
	}
}
