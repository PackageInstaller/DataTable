using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public abstract class WorldRangeCheckTargetWrapper : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual bool GetTarget(out Transform target, out float boundsSize)
	{
		boundsSize = 0f;
		target = null;
		return false;
	}

	public virtual bool IsTargetVisible()
	{
		return true;
	}

	public virtual void OnReset()
	{
	}
}
