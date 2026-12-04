using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using UnityEngine;

namespace CSnap.Client;

public class SocketAvatarColliderLogicSocket : EntityActorLogicSocket
{
	public Transform fireLayerRoot;

	public Transform actorRoot;

	public List<Collider> fireColliders = new List<Collider>();

	public List<ColliderActorBinder> actorColliders = new List<ColliderActorBinder>();

	private List<ColliderResolver> FireColliderResolvers = new List<ColliderResolver>(8);

	protected override void OnInit()
	{
	}

	protected override void OnShutDown()
	{
		if (Entity != null && !Entity.HasTag(63))
		{
			Entity.RemoveTag(63);
		}
		UnLoadColliderBinder();
	}

	public void OnMeshLoadComplete(AssetLogicLoader meshloader)
	{
		if (!Entity.HasTag(63))
		{
			Entity.AddTag(63);
		}
		fireColliders.Clear();
		FireColliderResolvers.Clear();
		if (meshloader is BaseMeshLoader baseMeshLoader)
		{
			fireLayerRoot = baseMeshLoader.AvatarMesh.transform;
		}
		RegisterFireCollider(meshloader);
		RegisterColliderActorBinder(meshloader);
	}

	public void RegisterFireCollider(AssetLogicLoader meshloader)
	{
		if (!(meshloader is BaseMeshLoader baseMeshLoader))
		{
			return;
		}
		Transform transform = baseMeshLoader.AvatarMesh.transform;
		if (transform.TryGetComponent<ColliderHelper>(out var component))
		{
			for (int i = 0; i < component.BakedFireColliders.Count; i++)
			{
				ColliderHelper.FireColliderData fireColliderData = component.BakedFireColliders.get_Item(i);
				Collider collider = fireColliderData.collider;
				fireColliders.Add(collider);
				FireColliderResolvers.Add(new ColliderResolver(fireColliderData.cachedName, fireColliderData.cachedTag));
			}
		}
		else if (transform.childCount > 0)
		{
			FindFireColliderChildrenRecursive(transform, containParent: true);
		}
	}

	public void UnRegisterFireCollider(string colliderName)
	{
		if (fireColliders.Count <= 0)
		{
			return;
		}
		for (int num = FireColliderResolvers.Count - 1; num >= 0; num--)
		{
			if (FireColliderResolvers.get_Item(num).Name.Equals(colliderName))
			{
				fireColliders.RemoveAt(num);
				FireColliderResolvers.RemoveAt(num);
			}
		}
	}

	public void RegisterColliderActorBinder(AssetLogicLoader meshloader)
	{
		if (!(meshloader is BaseMeshLoader baseMeshLoader))
		{
			return;
		}
		Transform transform = baseMeshLoader.AvatarMesh.transform;
		if (transform.TryGetComponent<ColliderHelper>(out var component))
		{
			foreach (GameObject colliderActorBinder in component.ColliderActorBinders)
			{
				actorColliders.Add(colliderActorBinder.GetComponent<ColliderActorBinder>());
			}
			return;
		}
		FindColliderActorBinder(transform, "AutoFireBox");
		FindColliderActorBinder(transform, "AimAssistBox");
		FindColliderActorBinder(transform, "SceneCapsuleCollider");
	}

	private void FindColliderActorBinder(Transform avatarMesh, string name)
	{
		Transform transform = avatarMesh.Find(name);
		if (transform != null && transform.TryGetComponent<ColliderActorBinder>(out var component))
		{
			actorColliders.Add(component);
		}
	}

	public List<Collider> GetFireColliderList()
	{
		return fireColliders;
	}

	public List<ColliderResolver> GetFireColliderResolvers()
	{
		return FireColliderResolvers;
	}

	public Transform GetFireColliderBone(string boneName)
	{
		for (int i = 0; i < FireColliderResolvers.Count; i++)
		{
			if (FireColliderResolvers.get_Item(i).Name.Equals(boneName))
			{
				return fireColliders.get_Item(i).transform;
			}
		}
		return null;
	}

	public Collider GetFireColliderBoneCollider(string boneName)
	{
		for (int i = 0; i < FireColliderResolvers.Count; i++)
		{
			if (FireColliderResolvers.get_Item(i).Name.Equals(boneName))
			{
				return fireColliders.get_Item(i);
			}
		}
		return null;
	}

	private void FindFireColliderChildrenRecursive(Transform parent, bool containParent = false)
	{
		if (containParent)
		{
			FindFireColliderChildrenRecursiveImpl(parent);
		}
		foreach (Transform item in parent)
		{
			FindFireColliderChildrenRecursiveImpl(item);
			if (item.childCount > 0)
			{
				FindFireColliderChildrenRecursive(item);
			}
		}
	}

	private void FindFireColliderChildrenRecursiveImpl(Transform child)
	{
		if (UnityLayersUtil.IsFireActor(child.gameObject.layer))
		{
			Collider component = child.GetComponent<Collider>();
			if (component != null && !fireColliders.Contains(component))
			{
				fireColliders.Add(component);
				FireColliderResolvers.Add(new ColliderResolver(component.gameObject.name, component.gameObject.tag));
			}
		}
	}

	public ColliderActorBinder GetColliderActorBinder(string colliderName)
	{
		foreach (ColliderActorBinder actorCollider in actorColliders)
		{
			if (actorCollider != null && actorCollider.Name.Equals(colliderName))
			{
				return actorCollider;
			}
		}
		return null;
	}

	public List<ColliderActorBinder> GetActorColliderList()
	{
		return actorColliders;
	}

	private void UnLoadColliderBinder()
	{
		UnloadFindActorColliderChildrenRecursive(transform, containParent: true);
		foreach (ColliderActorBinder actorCollider in actorColliders)
		{
			if (actorCollider != null)
			{
				actorCollider.UnBindColliderToEntityActor();
			}
		}
		fireColliders.Clear();
		FireColliderResolvers.Clear();
		actorColliders.Clear();
	}

	private void UnloadFindActorColliderChildrenRecursiveImpl(Transform child)
	{
		ColliderActorBinder component = child.GetComponent<ColliderActorBinder>();
		if (component != null)
		{
			component.UnBindColliderToEntityActor();
		}
	}

	private void UnloadFindActorColliderChildrenRecursive(Transform parent, bool containParent = false)
	{
		if (containParent)
		{
			UnloadFindActorColliderChildrenRecursiveImpl(parent);
		}
		foreach (Transform item in parent)
		{
			UnloadFindActorColliderChildrenRecursiveImpl(item);
			if (item.childCount > 0)
			{
				UnloadFindActorColliderChildrenRecursive(item);
			}
		}
	}

	public void SetAvatarAllColliderEnabled(bool value)
	{
		foreach (Collider fireCollider in fireColliders)
		{
			if (fireCollider != null)
			{
				fireCollider.enabled = value;
			}
		}
		foreach (ColliderActorBinder actorCollider in actorColliders)
		{
			if (actorCollider != null && actorCollider.mCollider != null)
			{
				actorCollider.mCollider.enabled = value;
			}
		}
	}
}
