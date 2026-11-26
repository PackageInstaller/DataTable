using Lens.Framework;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BaseRangeChecker : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void OnReset()
	{
	}

	public virtual bool IsInRange(Vector3 targetPosition)
	{
		return false;
	}
}
