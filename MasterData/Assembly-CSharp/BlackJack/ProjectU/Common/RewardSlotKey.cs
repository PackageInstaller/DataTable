using System;

namespace BlackJack.ProjectU.Common;

public struct RewardSlotKey : IEquatable<RewardSlotKey>
{
	public int Difficulty;

	public int ProsperityId;

	public bool Equals(RewardSlotKey p1)
	{
		if (Difficulty == p1.Difficulty)
		{
			return ProsperityId == p1.ProsperityId;
		}
		return false;
	}

	public override bool Equals(object p1)
	{
		if (p1 is RewardSlotKey p2)
		{
			return Equals(p2);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (Difficulty * 397) ^ ProsperityId;
	}
}
