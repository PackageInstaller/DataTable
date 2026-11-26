using UnityEngine;

namespace Azur.Gameplay.Range;

public class CapsuleRangeLogic : BaseRangeLogic
{
	public float radius { private get; set; }

	public float halfRawHeight { private get; set; }

	public EAxisDirection axisDirection { private get; set; }

	public override bool CheckInRange(Vector3 point, float checkRadius)
	{
		Vector3 vector = axisDirection switch
		{
			EAxisDirection.XAxis => Vector3.right, 
			EAxisDirection.YAxis => Vector3.up, 
			EAxisDirection.ZAxis => Vector3.forward, 
			_ => Vector3.up, 
		};
		Vector3 vector2 = position;
		if (halfRawHeight > 0f)
		{
			Vector3 vector3 = rotation * vector;
			Vector3 vector4 = vector2 + vector3 * halfRawHeight;
			Vector3 vector5 = vector2 - vector3 * halfRawHeight - vector4;
			float value = Vector3.Dot(point - vector4, vector5) / Vector3.Dot(vector5, vector5);
			value = Mathf.Clamp01(value);
			vector2 = vector4 + value * vector5;
		}
		float sqrMagnitude = (point - vector2).sqrMagnitude;
		float num = radius + checkRadius;
		return sqrMagnitude <= num * num;
	}
}
