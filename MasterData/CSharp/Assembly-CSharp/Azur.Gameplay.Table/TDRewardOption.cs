using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDRewardOption
{
	public int rowOffset;

	public int id => TDBaseTable<TDRewardOptionTable, TDRewardOption, int>.GetInstance().GetInt(rowOffset, 0);

	public int fragmentId => TDBaseTable<TDRewardOptionTable, TDRewardOption, int>.GetInstance().GetInt(rowOffset, 1);

	public int optionIndex => TDBaseTable<TDRewardOptionTable, TDRewardOption, int>.GetInstance().GetInt(rowOffset, 2);

	public int step => TDBaseTable<TDRewardOptionTable, TDRewardOption, int>.GetInstance().GetInt(rowOffset, 3);

	public string unlockCondition => TDBaseTable<TDRewardOptionTable, TDRewardOption, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString unlockConditionVStr => TDBaseTable<TDRewardOptionTable, TDRewardOption, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDRewardOption left, TDRewardOption right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRewardOption left, TDRewardOption right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRewardOption? left, TDRewardOption? right)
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

	public static bool operator !=(TDRewardOption? left, TDRewardOption? right)
	{
		return !(left == right);
	}
}
