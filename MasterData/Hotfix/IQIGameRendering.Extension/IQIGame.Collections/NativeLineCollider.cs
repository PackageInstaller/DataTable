using UnityEngine;

namespace IQIGame.Collections;

public class NativeLineCollider : NativeColliderBase
{
	public Transform target;

	public override dynamic Collider => new NativeLine
	{
		point = transform.position,
		target = target.position
	};
}
