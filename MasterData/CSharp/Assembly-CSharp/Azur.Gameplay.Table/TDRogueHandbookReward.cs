using Azur.Core.MMap;

namespace Azur.Gameplay.Table;

public struct TDRogueHandbookReward
{
	public int rowOffset;

	public int id => TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetInstance().GetInt(rowOffset, 1);

	public int numrequire => TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetInstance().GetInt(rowOffset, 2);

	public string reward => TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString rewardVStr => TDBaseTable<TDRogueHandbookRewardTable, TDRogueHandbookReward, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDRogueHandbookReward left, TDRogueHandbookReward right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueHandbookReward left, TDRogueHandbookReward right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueHandbookReward? left, TDRogueHandbookReward? right)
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

	public static bool operator !=(TDRogueHandbookReward? left, TDRogueHandbookReward? right)
	{
		return !(left == right);
	}
}
