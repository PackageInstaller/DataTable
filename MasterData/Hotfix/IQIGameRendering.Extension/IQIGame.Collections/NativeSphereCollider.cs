using UnityEngine;

namespace IQIGame.Collections;

public class NativeSphereCollider : NativeColliderBase
{
	public Vector3 offset;

	public float Radius;

	public override dynamic Collider => new NativeSphere
	{
		point = offset + transform.position,
		radius = Radius
	};
}
