using UnityEngine;

namespace BoBo.CharacterControllerFramework;

public struct MoveContact(Vector3 position, Vector3 normal, Collider collider)
{
	public readonly Vector3 position = position;

	public readonly Vector3 normal = normal;

	public readonly Collider collider = collider;
}
