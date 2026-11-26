using Azur.Gameplay.STP;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public readonly struct STPPreBookHandle
{
	internal readonly STPUnit Target;

	internal readonly STPPreBookComponent Owner;

	internal readonly ulong Serial;

	public readonly int EntityId;

	public readonly ulong WorldUnitId;

	public readonly int STPId;

	public readonly Vector3 Position;

	public bool IsValid
	{
		get
		{
			if (Target != null)
			{
				return Target.IsPreBookValid(this);
			}
			return false;
		}
	}

	internal STPPreBookHandle(STPUnit target, STPPreBookComponent owner, ulong serial, int entityId, ulong worldUnitId)
	{
		Target = target;
		Owner = owner;
		Serial = serial;
		EntityId = entityId;
		WorldUnitId = worldUnitId;
		STPId = target.ConfigID;
		Position = target.Position;
	}

	internal bool Matches(in STPPreBookHandle other)
	{
		if (Serial != 0L && Serial == other.Serial)
		{
			return Target == other.Target;
		}
		return false;
	}
}
