using System;

namespace CustomGamePlay;

public struct TeamSense : IEquatable<TeamSense>
{
	public GenericTeamId teamA;

	public GenericTeamId teamB;

	public bool Equals(TeamSense other)
	{
		if (teamA == other.teamA)
		{
			return teamB == other.teamB;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(teamA, teamB);
	}
}
