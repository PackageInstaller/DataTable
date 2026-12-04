using UnityEngine;

namespace IQIGame.Collections;

public class NativeObbCollider : NativeColliderBase
{
	public Vector3 offset;

	public Vector3 size;

	public override dynamic Collider
	{
		get
		{
			Vector3 right = transform.right;
			Vector3 up = transform.up;
			Vector3 forward = transform.forward;
			Vector3 vector = size * 0.5f;
			return new NativeObb
			{
				point = offset + transform.position,
				axisX = right * vector.x,
				axisY = up * vector.y,
				axisZ = forward * vector.z
			};
		}
	}
}
