using Runtime.Collision;
using Runtime.Geometry;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public interface IWorldInteractField : ICollisionField, ICollisionComponent, IHandles, ICollisionTrigger
{
	WorldInteractData GetInteractData();

	void UpdateRange(float range);

	void RebindHostTransform(Transform transform);

	void Disable();
}
