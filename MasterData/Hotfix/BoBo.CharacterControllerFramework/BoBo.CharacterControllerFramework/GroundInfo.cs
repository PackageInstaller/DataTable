using UnityEngine;

namespace BoBo.CharacterControllerFramework;

public struct GroundInfo(Vector3 point, Vector3 normal, Vector3 tangentNormal, Collider collider, bool isOnFloor)
{
	public readonly Vector3 point = point;

	public readonly Vector3 normal = normal;

	public readonly Vector3 tangentNormal = tangentNormal;

	public readonly Collider collider = collider;

	public readonly bool isOnFloor = isOnFloor;
}
