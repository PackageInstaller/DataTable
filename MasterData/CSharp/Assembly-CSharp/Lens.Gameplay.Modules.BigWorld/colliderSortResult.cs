using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

internal struct colliderSortResult
{
	public Collider collider;

	public float minDistance;

	public Vector3 point;
}
