using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct BoxRaycast
{
	public Vector3 center;

	public Quaternion rot;

	public Vector3 halfExtents;

	public static BoxRaycast s_nullBoxRayCast = new BoxRaycast
	{
		rot = Quaternion.identity,
		center = Vector3.zero,
		halfExtents = Vector3.zero
	};

	public static bool operator ==(BoxRaycast x, BoxRaycast y)
	{
		if (x.center == y.center && x.rot == y.rot)
		{
			return x.halfExtents == y.halfExtents;
		}
		return false;
	}

	public static bool operator !=(BoxRaycast x, BoxRaycast y)
	{
		if (!(x.center != y.center) && !(x.rot != y.rot))
		{
			return x.halfExtents != y.halfExtents;
		}
		return true;
	}
}
