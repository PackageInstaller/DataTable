using System;

namespace BlackJack.ProjectU.Scene;

public struct DeadActorEffectData : IEquatable<DeadActorEffectData>
{
	public int DeadActorId;

	public int KillerActorId;

	public int KillEffectId;

	public bool Equals(DeadActorEffectData p1)
	{
		if (DeadActorId == p1.DeadActorId)
		{
			return KillerActorId == p1.KillerActorId;
		}
		return false;
	}

	public override bool Equals(object p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 is DeadActorEffectData)
		{
			return Equals((DeadActorEffectData)p1);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return DeadActorId;
	}
}
