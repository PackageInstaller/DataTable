using System;

namespace Lens.Gameplay.Modules.Azur;

public readonly struct ChallengeMutexKey : IEquatable<ChallengeMutexKey>
{
	public EChallengeMutexKey Source { get; }

	public int DetailId { get; }

	public ChallengeMutexKey(EChallengeMutexKey source, int detailId = 0)
	{
		Source = source;
		DetailId = detailId;
	}

	public bool Equals(ChallengeMutexKey other)
	{
		if (Source == other.Source)
		{
			return DetailId == other.DetailId;
		}
		return false;
	}

	public override bool Equals(object obj)
	{
		if (obj is ChallengeMutexKey other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return ((int)Source * 397) ^ DetailId;
	}

	public static bool operator ==(ChallengeMutexKey left, ChallengeMutexKey right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(ChallengeMutexKey left, ChallengeMutexKey right)
	{
		return !left.Equals(right);
	}
}
