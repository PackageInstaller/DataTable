using UnityEngine;

namespace CSnap.Client;

public interface IMapHandler
{
	void Init(Transform mask, Transform container, Transform elementContainer);

	void Shutdown();

	void Update();

	Vector2 TransformPosition(Vector3 position, bool isMap = false);

	Vector3 TransformRotation(Vector3 rotation);

	bool CheckInView(Vector2 hudPosition, float radius = 0f);

	bool CheckInBounds(Vector2 hudPosition, float radius = 0f);

	Vector2 KeepInBounds(Vector2 hudPosition, out bool outOfBounds);

	Vector3 OutBoundsRotation(Vector2 hudPosition);
}
