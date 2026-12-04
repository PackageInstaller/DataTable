using UnityEngine;

namespace CSnap.Client;

public interface IMapModifier
{
	void Init(Transform mask);

	void SetRoomSize(Vector2 roomSize);

	bool CheckInBounds(Vector2 hudPosition, float radius = 0f);

	Vector2 KeepInBounds(Vector2 hudPosition, out bool outOfBounds);

	void ModifierMapState(ref bool lockRotation, ref bool keepCenter);
}
