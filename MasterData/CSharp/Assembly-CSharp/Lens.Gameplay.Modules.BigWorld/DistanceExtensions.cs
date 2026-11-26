using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class DistanceExtensions
{
	private static List<Collider> colliders = new List<Collider>();

	private static bool IsOther(EntityHandle resultHandle, EntityHandle otherHandle)
	{
		if (resultHandle == otherHandle)
		{
			return true;
		}
		if (resultHandle.GetEntity<AliveEntity>() is HeroEntity heroEntity)
		{
			return heroEntity.data.mountPetEntity == otherHandle;
		}
		return false;
	}

	public static float CollisionDistanceWith(this EntityHandle selfHandle, EntityHandle otherHandle, bool squared = false)
	{
		AliveEntity entity = selfHandle.GetEntity<AliveEntity>();
		AliveEntity entity2 = otherHandle.GetEntity<AliveEntity>();
		if (entity2.transform == null)
		{
			return float.MaxValue;
		}
		Vector3 vector = (entity.transform.rigidbody ? (entity.transform.rigidbody.centerOfMass + entity.transform.position) : entity.transform.position);
		Vector3 vector2 = (entity2.transform.rigidbody ? (entity2.transform.rigidbody.centerOfMass + entity2.transform.position) : entity2.transform.position);
		Vector3 vector4;
		foreach (CollisionInfo item in CollisionManager.Raycast(new LineRaycast
		{
			origin = vector,
			dir = (vector2 - vector).normalized,
			maxDistance = 100f
		}, CollisionFilter.DEFAULT))
		{
			if (!IsOther(item.entity, otherHandle))
			{
				continue;
			}
			Collider collider = null;
			ICollider obj = entity.model as ICollider;
			float num = 0f;
			colliders.Clear();
			obj.GetAllColliders(colliders);
			foreach (Collider collider2 in colliders)
			{
				if (collider2.enabled)
				{
					float num2 = collider2.bounds.size.x * collider2.bounds.size.y * collider2.bounds.size.z;
					if (num2 > num)
					{
						num = num2;
						collider = collider2;
					}
				}
			}
			colliders.Clear();
			if (collider != null && collider.enabled)
			{
				Vector3 vector3 = collider.bounds.ClosestPoint(item.point);
				vector4 = item.point - vector3;
				return squared ? vector4.sqrMagnitude : vector4.magnitude;
			}
			vector4 = item.point - entity.transform.worldPosition;
			return squared ? vector4.sqrMagnitude : vector4.magnitude;
		}
		vector4 = entity.transform.position - entity2.transform.position;
		if (!squared)
		{
			return vector4.magnitude;
		}
		return vector4.sqrMagnitude;
	}

	public static float AbsDistanceWith(this AliveEntity self, AliveEntity other, bool squared = false)
	{
		if (other == null || !other.IsValid() || other.transform == null)
		{
			return float.MaxValue;
		}
		if (self == null || !self.IsValid() || self.transform == null)
		{
			return float.MaxValue;
		}
		Vector3 vector = (self.transform.rigidbody ? (self.transform.rigidbody.centerOfMass + self.transform.position) : self.transform.position);
		Vector3 vector2 = (other.transform.rigidbody ? (other.transform.rigidbody.centerOfMass + other.transform.position) : other.transform.position);
		Vector3 vector3 = vector - vector2;
		if (!squared)
		{
			return vector3.magnitude;
		}
		return vector3.sqrMagnitude;
	}

	public static float AbsDistanceWith(this AliveEntity self, Vector3 other, bool squared = false)
	{
		if (self == null || !self.IsValid() || self.transform == null)
		{
			return float.MaxValue;
		}
		Vector3 vector = (self.transform.rigidbody ? (self.transform.rigidbody.centerOfMass + self.transform.position) : self.transform.position) - other;
		if (!squared)
		{
			return vector.magnitude;
		}
		return vector.sqrMagnitude;
	}

	public static float HitDistanceWith(this EntityHandle selfEntityHandle, EntityHandle otherEntityHandle, bool squared = false)
	{
		AliveEntity entity = selfEntityHandle.GetEntity<AliveEntity>();
		AliveEntity entity2 = otherEntityHandle.GetEntity<AliveEntity>();
		if (entity2.transform == null)
		{
			return float.MaxValue;
		}
		Vector3 vector = (entity.transform.rigidbody ? (entity.transform.rigidbody.centerOfMass + entity.transform.position) : entity.transform.position);
		Vector3 vector2 = (entity2.transform.rigidbody ? (entity2.transform.rigidbody.centerOfMass + entity2.transform.position) : entity2.transform.position);
		foreach (CollisionInfo item in CollisionManager.Raycast(new LineRaycast
		{
			origin = vector,
			dir = (vector2 - vector).normalized,
			maxDistance = 100f
		}, CollisionFilter.DEFAULT))
		{
			if (item.entity == otherEntityHandle)
			{
				Vector3 vector3 = item.point - entity.transform.worldPosition;
				return squared ? vector3.sqrMagnitude : vector3.magnitude;
			}
		}
		Vector3 vector4 = entity.transform.position - entity2.transform.position;
		if (!squared)
		{
			return vector4.magnitude;
		}
		return vector4.sqrMagnitude;
	}

	public static float CollisionDistanceWith(this AliveEntity self, Vector3 point)
	{
		float num = self.data.collisionProperty.radius;
		return (self.transform.position - point).magnitude - num;
	}

	public static float CollisionDistanceWith(this Vector3 point, AliveEntity other)
	{
		float num = other.data.collisionProperty.radius;
		return (point - other.transform.position).magnitude - num;
	}

	public static Vector3 Offset(this AliveEntity self, Vector3 offset)
	{
		float num = self.data.collisionProperty.radius;
		if (num > 0f)
		{
			offset += offset.normalized * num;
		}
		return self.transform.position + offset;
	}

	public static Vector3 ClosestPoint(this AliveEntity self, AliveEntity target)
	{
		float num = self.data.collisionProperty.radius;
		float num2 = target.data.collisionProperty.radius;
		Vector3 position = target.transform.position;
		Vector3 vector = (self.transform.position - position).normalized * (num + num2);
		return position + vector;
	}
}
