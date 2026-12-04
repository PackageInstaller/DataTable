using System;
using CSnap.Core;

namespace CustomGamePlay;

public struct GenericTeamId : IEquatable<GenericTeamId>
{
	public ECamp Camp;

	public static GenericTeamId NoTeam;

	public uint TeamId { get; private set; }

	public GenericTeamId(uint inTeamId, ECamp camp)
	{
		TeamId = inTeamId;
		Camp = camp;
	}

	static GenericTeamId()
	{
		NoTeam = new GenericTeamId(0u, ECamp.kNone);
	}

	public static TeamAttitude GetAttitudeDefault(World _world, GenericTeamId teamA, GenericTeamId teamB)
	{
		return TeamUtils.GetTeamAttitude(_world, teamA, teamB);
	}

	public static bool operator ==(GenericTeamId self, GenericTeamId other)
	{
		return self.Equals(other);
	}

	public static bool operator !=(GenericTeamId self, GenericTeamId other)
	{
		return !(self == other);
	}

	public bool Equals(GenericTeamId other)
	{
		if (TeamId == other.TeamId)
		{
			return Camp == other.Camp;
		}
		return false;
	}

	public override bool Equals(object? obj)
	{
		if (obj is GenericTeamId other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return (int)TeamId;
	}
}
