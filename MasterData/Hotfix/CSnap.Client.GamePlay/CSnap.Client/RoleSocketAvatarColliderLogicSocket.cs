using CSnap.Gameplay;
using UnityEngine;

namespace CSnap.Client;

public class RoleSocketAvatarColliderLogicSocket : SocketAvatarColliderLogicSocket
{
	protected override void OnInit()
	{
		if (actorColliders.Count == 0 && actorRoot != null)
		{
			FindActorColliderChildrenRecursive(actorRoot, containParent: true);
		}
	}

	private void FindActorColliderChildrenRecursive(Transform parent, bool containParent = false)
	{
		if (containParent)
		{
			FindActorColliderChildrenRecursiveImpl(parent);
		}
		foreach (Transform item in parent)
		{
			FindActorColliderChildrenRecursiveImpl(item);
			if (item.childCount > 0)
			{
				FindActorColliderChildrenRecursive(item);
			}
		}
	}

	private void FindActorColliderChildrenRecursiveImpl(Transform child)
	{
		ColliderActorBinder component = child.GetComponent<ColliderActorBinder>();
		if (component != null)
		{
			if (component.mCollider == null)
			{
				component.mCollider = component.GetComponent<Collider>();
			}
			if (!actorColliders.Contains(component))
			{
				component.BindColliderToEntityActor(EntityActor);
				actorColliders.Add(component);
			}
		}
	}
}
