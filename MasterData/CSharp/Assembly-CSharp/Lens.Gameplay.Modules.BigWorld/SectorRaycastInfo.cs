using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct SectorRaycastInfo
{
	public float radius;

	public Vector3 dir;

	public Vector3 topPos;

	public Vector3 botPos;

	public float angle;

	public Quaternion rot;
}
