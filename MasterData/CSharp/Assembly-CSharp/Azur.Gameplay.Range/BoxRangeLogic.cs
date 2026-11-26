using UnityEngine;

namespace Azur.Gameplay.Range;

public class BoxRangeLogic : BaseRangeLogic
{
	public Vector3 extents { private get; set; }

	public override bool CheckInRange(Vector3 point, float checkRadius)
	{
		Vector3 vector = position + Quaternion.Inverse(rotation) * (point - position);
		Vector3 vector2 = position - extents;
		Vector3 vector3 = position + extents;
		if (checkRadius == 0f)
		{
			if (vector.x >= vector2.x && vector.x <= vector3.x && vector.y >= vector2.y && vector.y <= vector3.y && vector.z >= vector2.z)
			{
				return vector.z <= vector3.z;
			}
			return false;
		}
		Vector3 vector4 = new Vector3(Mathf.Clamp(vector.x, vector2.x, vector3.x), Mathf.Clamp(vector.y, vector2.y, vector3.y), Mathf.Clamp(vector.z, vector2.z, vector3.z));
		return (vector - vector4).sqrMagnitude <= checkRadius * checkRadius;
	}
}
