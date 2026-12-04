using System;
using CSnap.Core;

namespace CustomGamePlay;

[Serializable]
public struct AISenseAffiliationFilter : IEquatable<AISenseAffiliationFilter>
{
	public int DetectedEnemies;

	public int DetectedNeutrals;

	public int DetectedFriendlies;

	private static int DetectedAllFlags = GetDetectedAllFlags();

	public static readonly AISenseAffiliationFilter DetectedAllFilter = new AISenseAffiliationFilter
	{
		DetectedEnemies = 1,
		DetectedFriendlies = 1,
		DetectedNeutrals = 1
	};

	public bool DetectedAll
	{
		get
		{
			if (DetectedEnemies != 0 && DetectedNeutrals != 0)
			{
				return DetectedFriendlies != 0;
			}
			return false;
		}
	}

	public int GetAsFlags()
	{
		return (DetectedEnemies << 3) | (DetectedNeutrals << 2) | (DetectedFriendlies << 1);
	}

	public static int GetDetectedAllFlags()
	{
		return 14;
	}

	public static bool ShouldSenseTeam(World _world, GenericTeamId teamA, GenericTeamId teamB, int affiliationFlags)
	{
		int num = 1 << (int)TeamUtils.GetTeamAttitude(_world, teamA, teamB);
		if (DetectedAllFlags != affiliationFlags)
		{
			return (num & affiliationFlags) != 0;
		}
		return true;
	}

	public static bool ShouldSenseTeam(World world, int teamAttitude, int affiliationFlags)
	{
		int num = 1 << teamAttitude;
		if (DetectedAllFlags != affiliationFlags)
		{
			return (num & affiliationFlags) != 0;
		}
		return true;
	}

	public bool Equals(AISenseAffiliationFilter other)
	{
		if (DetectedEnemies == other.DetectedEnemies && DetectedNeutrals == other.DetectedNeutrals)
		{
			return DetectedFriendlies == other.DetectedFriendlies;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is AISenseAffiliationFilter other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(DetectedEnemies, DetectedNeutrals, DetectedFriendlies);
	}
}
