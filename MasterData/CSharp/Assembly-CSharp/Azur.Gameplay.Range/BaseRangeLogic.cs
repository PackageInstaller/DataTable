using Lens.Framework;
using UnityEngine;

namespace Azur.Gameplay.Range;

public abstract class BaseRangeLogic : IClass
{
	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public Vector3 position { protected get; set; }

	public Quaternion rotation { protected get; set; }

	void IClass.OnReset()
	{
	}

	public virtual bool CheckInRange(Vector3 point, float checkRadius)
	{
		return false;
	}
}
