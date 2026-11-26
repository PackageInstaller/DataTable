using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public struct WorldNavigateGpsInfo
{
	public Vector3 CurrentPos;

	public Quaternion CurrentRotation;

	public Vector3 CurrentVelocity;

	public int EntityId;
}
