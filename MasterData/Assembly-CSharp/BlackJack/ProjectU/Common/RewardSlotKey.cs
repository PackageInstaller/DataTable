using System;

namespace BlackJack.ProjectU.Common;

public struct RewardSlotKey : IEquatable<RewardSlotKey>
{
	public int Difficulty;

	public int ProsperityId;

	public bool Equals(RewardSlotKey _1)
	{
		if (Difficulty == _1.Difficulty)
		{
			return ProsperityId == _1.ProsperityId;
		}
		return false;
	}

	public override bool Equals(object _1)
	{
		if (_1 is RewardSlotKey rewardSlotKey)
		{
			return Equals(rewardSlotKey);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (Difficulty * 397) ^ ProsperityId;
	}
}
