using System;

namespace BlackJack.ProjectU.Scene;

public struct DeadActorEffectData : IEquatable<DeadActorEffectData>
{
	public int DeadActorId;

	public int KillerActorId;

	public int KillEffectId;

	public bool Equals(DeadActorEffectData _1)
	{
		if (DeadActorId == _1.DeadActorId)
		{
			return KillerActorId == _1.KillerActorId;
		}
		return false;
	}

	public override bool Equals(object _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 is DeadActorEffectData)
		{
			return Equals((DeadActorEffectData)_1);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return DeadActorId;
	}
}
