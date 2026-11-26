using UnityEngine;

namespace Azur.Gameplay.Range;

public class SphereRangeLogic : BaseRangeLogic
{
	public float radius { private get; set; }

	public override bool CheckInRange(Vector3 point, float checkRadius)
	{
		float num = radius + checkRadius;
		return (point - position).sqrMagnitude <= num * num;
	}
}
