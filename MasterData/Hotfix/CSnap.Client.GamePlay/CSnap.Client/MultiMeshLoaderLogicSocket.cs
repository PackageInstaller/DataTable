using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.Rendering;

namespace CSnap.Client;

public class MultiMeshLoaderLogicSocket : EntityActorLogicSocket
{
	public delegate void MultiMeshLoadCompleteCallback(List<MeshLoaderContainer> meshLoaderContainers);

	protected List<MeshLoaderContainer> childMeshLoaderContainers;

	protected bool m_LoadComplete;

	public List<Renderer> MeshAllRenderers;

	public List<Material> MeshAllMaterials;

	public Material[] MeshMaterialArray;

	public List<LODGroup> LodGroups;

	public List<GameObject> AvatarMeshes;

	public MultiMeshLoadCompleteCallback MeshLoadCompleteCallBack;

	public virtual bool LoadComplete => m_LoadComplete;

	private void CollectMeshRenderers()
	{
		if (!m_LoadComplete)
		{
			return;
		}
		MeshAllRenderers = new List<Renderer>();
		LodGroups = new List<LODGroup>();
		AvatarMeshes = new List<GameObject>();
		foreach (MeshLoaderContainer childMeshLoaderContainer in childMeshLoaderContainers)
		{
			MeshAllRenderers.AddRange(childMeshLoaderContainer.MeshLoader.AllRenderer);
			MeshAllMaterials.AddRange(childMeshLoaderContainer.MeshLoader.AllMaterials);
			AvatarMeshes.Add(childMeshLoaderContainer.MeshLoader.AvatarMesh);
			LODGroup component = childMeshLoaderContainer.MeshLoader.AvatarMesh.GetComponent<LODGroup>();
			if (component != null)
			{
				LodGroups.Add(component);
			}
		}
		MeshMaterialArray = MeshAllMaterials.ToArray();
	}

	protected override void OnInit()
	{
		m_LoadComplete = false;
		InitEntityActorData();
		foreach (MeshLoaderContainer childMeshLoaderContainer in childMeshLoaderContainers)
		{
			BaseMeshLoader baseMeshLoader = new BaseMeshLoader(Entity, World, childMeshLoaderContainer.MeshPrefabName, childMeshLoaderContainer.MeshSocketTs, childMeshLoaderContainer.AsyncLoad);
			baseMeshLoader.Priority = childMeshLoaderContainer.Priority;
			baseMeshLoader.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(baseMeshLoader.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(OnChildMeshLoadComplete));
			childMeshLoaderContainer.MeshLoader = baseMeshLoader;
		}
		BeginLoadMesh();
	}

	public virtual void InitEntityActorData()
	{
		if (childMeshLoaderContainers == null)
		{
			childMeshLoaderContainers = CollectionPool<List<MeshLoaderContainer>, MeshLoaderContainer>.Get();
		}
	}

	protected override void OnShutDown()
	{
		m_LoadComplete = false;
		CommonObjectPool.Instance().RecycleContainerAllToPool(childMeshLoaderContainers);
		CollectionPool<List<MeshLoaderContainer>, MeshLoaderContainer>.Release(childMeshLoaderContainers);
		childMeshLoaderContainers = null;
	}

	protected override void OnReset()
	{
		foreach (MeshLoaderContainer childMeshLoaderContainer in childMeshLoaderContainers)
		{
			childMeshLoaderContainer.MeshLoader.Reset();
		}
	}

	public virtual void BeginLoadMesh(uint entityID = 0u)
	{
		m_LoadComplete = false;
		foreach (MeshLoaderContainer childMeshLoaderContainer in childMeshLoaderContainers)
		{
			childMeshLoaderContainer.MeshLoader.BeginLoadMesh(entityID);
		}
	}

	public virtual void SetMeshAttachedToSocket(int index, Transform transform, Action<object> callback, Vector3 pos = default(Vector3), Vector3 rot = default(Vector3))
	{
		if (index >= childMeshLoaderContainers.Count)
		{
			return;
		}
		for (int i = 0; i < childMeshLoaderContainers.Count; i++)
		{
			if (index == i)
			{
				childMeshLoaderContainers.get_Item(i).MeshLoader.SetMeshAttachedToSocket(transform, callback, pos, rot);
			}
		}
	}

	protected virtual void OnMeshLoadComplete(List<MeshLoaderContainer> containers)
	{
		MeshLoadCompleteCallBack?.Invoke(containers);
	}

	public virtual Transform FindTransformFromAvatarMesh(string socketName, int deep = 0)
	{
		foreach (MeshLoaderContainer childMeshLoaderContainer in childMeshLoaderContainers)
		{
			Transform transform = childMeshLoaderContainer.MeshLoader.FindTransformFromAvatarMesh(socketName, deep);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	public virtual void SetAllRendererEnabled(bool value)
	{
		if (!m_LoadComplete)
		{
			return;
		}
		foreach (MeshLoaderContainer childMeshLoaderContainer in childMeshLoaderContainers)
		{
			BaseMeshLoader meshLoader = childMeshLoaderContainer.MeshLoader;
			if (meshLoader == null)
			{
				continue;
			}
			foreach (Renderer item in meshLoader.AllRenderer)
			{
				item.enabled = value;
			}
		}
	}

	public virtual void SetAllRendererForceRenderingOff(bool value)
	{
		if (!m_LoadComplete || !(EntityActor is IVisibleProxy visibleProxy))
		{
			return;
		}
		foreach (MeshLoaderContainer childMeshLoaderContainer in childMeshLoaderContainers)
		{
			BaseMeshLoader meshLoader = childMeshLoaderContainer.MeshLoader;
			if (meshLoader == null)
			{
				continue;
			}
			IVisibleProxy.VisibleState visibleState = visibleProxy.GetVisibleState();
			bool flag = ((Enum)visibleState).HasFlag((Enum)(object)IVisibleProxy.VisibleState.Translucent);
			foreach (Renderer item in meshLoader.AllRenderer)
			{
				if (!(item != null))
				{
					continue;
				}
				if (flag)
				{
					if (visibleProxy.GetCurOutLineState() == EOutlineState.Friend && visibleProxy.GetCullingGroupLOD() > 2)
					{
						item.enabled = false;
						continue;
					}
					item.shadowCastingMode = ((!value) ? ShadowCastingMode.On : ShadowCastingMode.Off);
					item.enabled = true;
				}
				else
				{
					item.shadowCastingMode = ShadowCastingMode.On;
					item.enabled = !value;
				}
			}
		}
	}

	protected void OnChildMeshLoadComplete(AssetLogicLoader meshloader)
	{
		if (!(meshloader is BaseMeshLoader baseMeshLoader))
		{
			return;
		}
		baseMeshLoader.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Remove(baseMeshLoader.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(OnChildMeshLoadComplete));
		_ = baseMeshLoader.AvatarMesh;
		for (int i = 0; i < childMeshLoaderContainers.Count; i++)
		{
			MeshLoaderContainer meshLoaderContainer = childMeshLoaderContainers.get_Item(i);
			if (meshLoaderContainer.MeshLoader == baseMeshLoader)
			{
				baseMeshLoader.SetMeshAttachedToSocket(meshLoaderContainer.MeshSocketTs, null, meshLoaderContainer.LocalPosition, meshLoaderContainer.LocalRotationEuler, meshLoaderContainer.LocalScale);
				break;
			}
		}
		foreach (MeshLoaderContainer childMeshLoaderContainer in childMeshLoaderContainers)
		{
			if (childMeshLoaderContainer.MeshLoader.AvatarMesh == null)
			{
				return;
			}
		}
		m_LoadComplete = true;
		CollectMeshRenderers();
		OnMeshLoadComplete(childMeshLoaderContainers);
	}
}
