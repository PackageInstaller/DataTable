using CSnap.Gameplay;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Core;

public static class EntityActorUtil
{
	public static bool ColliderIsVehicle(Collider targetCollider)
	{
		return targetCollider.gameObject.layer == UnityLayersUtil.LayerMask_Vehicle;
	}

	public static Entity GetEntityByCollider(Collider targetCollider, bool onlyGetPlayerOrMonster = false)
	{
		if (targetCollider == null)
		{
			return null;
		}
		if (ColliderIsPlayerOrMonsterEntity(targetCollider))
		{
			return ClientGetEntityByColliderBinder(targetCollider);
		}
		if (onlyGetPlayerOrMonster)
		{
			return null;
		}
		TPSBaseEntityActor componentInParent = targetCollider.transform.GetComponentInParent<TPSBaseEntityActor>();
		if (componentInParent == null)
		{
			return null;
		}
		return componentInParent.OwnerEntity;
	}

	public static Entity ClientGetEntityByColliderBinder(Collider targetCollider)
	{
		ColliderActorBinder component = targetCollider.GetComponent<ColliderActorBinder>();
		if (component != null && component.OwnerEntityActor != null && component.OwnerEntityActor.OwnerEntity != null)
		{
			return component.OwnerEntityActor.OwnerEntity;
		}
		return null;
	}

	public static Entity ServerGetEntityByColliderBinder(Collider targetCollider)
	{
		TPSBaseEntityActor component = targetCollider.GetComponent<TPSBaseEntityActor>();
		if (component != null && component.OwnerEntity != null)
		{
			return component.OwnerEntity;
		}
		return null;
	}

	public static bool ColliderIsPlayerOrMonsterEntity(Collider targetCollider)
	{
		if (targetCollider == null)
		{
			return false;
		}
		int layer = targetCollider.gameObject.layer;
		if (layer != UnityLayersUtil.LayerMask_Monster && layer != UnityLayersUtil.LayerMask_Pawn)
		{
			return layer == UnityLayersUtil.LayerMask_FirstPerson;
		}
		return true;
	}

	public static void GetPawnVelocity(World world, Entity entity, ref Vector3 currentVelocity)
	{
		currentVelocity = (entity?.GetComponent<VelocityComponent, Game>())?.DesiredVelocity.ToVector3() ?? Vector3.zero;
	}
}
