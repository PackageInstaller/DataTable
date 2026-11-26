using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public struct CollisionInfo
{
	public EntityHandle entity;

	public Vector3 point;

	public Vector3 normal;

	public Collider collider;

	public PreciseCollisionType collisionType;

	public int GetColliderIndex()
	{
		return CollisionManager.GetColliderIndex(collider);
	}

	public bool IsValid()
	{
		if (entity == null || !entity.IsValid() || collider == null)
		{
			return false;
		}
		return true;
	}

	public bool IsEntityValid()
	{
		if (entity == null || !entity.IsValid())
		{
			return false;
		}
		return true;
	}
}
