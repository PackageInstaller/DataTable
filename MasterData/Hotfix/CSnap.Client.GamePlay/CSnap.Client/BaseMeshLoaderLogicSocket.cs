using System;
using CSnap.Execution;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using UnityEngine.Rendering;

namespace CSnap.Client;

public class BaseMeshLoaderLogicSocket : EntityActorLogicSocket
{
	protected BaseMeshLoader m_MeshLoader;

	public BaseMeshLoader.MeshLoadCompleteCallback MeshLoadCompleteCallBack;

	[SerializeField]
	protected Transform m_DefaultMeshSocketTs;

	[SerializeField]
	protected string m_DefaultMeshPrefabName = "";

	[SerializeField]
	protected bool AsyncLoad;

	protected bool m_LoadComplete;

	public virtual bool LoadComplete => m_LoadComplete;

	protected override void OnInit()
	{
		m_MeshLoader = new BaseMeshLoader(Entity, World, m_DefaultMeshPrefabName, m_DefaultMeshSocketTs, AsyncLoad);
		m_MeshLoader.Priority = TaskPriority.WEAPON;
		BaseMeshLoader meshLoader = m_MeshLoader;
		meshLoader.MeshLoadComplete = (BaseMeshLoader.MeshLoadCompleteCallback)Delegate.Combine(meshLoader.MeshLoadComplete, new BaseMeshLoader.MeshLoadCompleteCallback(OnMeshLoadComplete));
	}

	protected override void OnShutDown()
	{
		m_LoadComplete = false;
		m_MeshLoader?.ShutDown();
	}

	protected override void OnReset()
	{
		m_MeshLoader?.Reset();
	}

	public virtual void BeginLoadMesh(uint entityID = 0u)
	{
		m_LoadComplete = false;
		m_MeshLoader?.BeginLoadMesh(entityID);
	}

	public virtual void SetMeshAttachedToSocket(Transform transform, Action<object> callback, Vector3 pos = default(Vector3), Vector3 rot = default(Vector3))
	{
		m_MeshLoader?.SetMeshAttachedToSocket(transform, callback, pos, rot);
	}

	protected virtual void OnMeshLoadComplete(AssetLogicLoader meshloader)
	{
		m_LoadComplete = true;
		MeshLoadCompleteCallBack?.Invoke(meshloader);
	}

	public virtual Transform FindTransformFromAvatarMesh(string socketName, int deep = 0, bool debugError = true)
	{
		return m_MeshLoader?.FindTransformFromAvatarMesh(socketName, deep, hasChild: false, debugError);
	}

	public virtual GameObject GetModel()
	{
		return m_MeshLoader?.AvatarMesh;
	}

	public virtual BaseMeshLoader GetMeshLoader()
	{
		return m_MeshLoader;
	}

	public virtual void SetAllRendererEnabled(bool value)
	{
		if (m_MeshLoader == null || !m_LoadComplete)
		{
			return;
		}
		foreach (Renderer item in m_MeshLoader.AllRenderer)
		{
			item.enabled = value;
		}
	}

	public virtual void SetAllRendererForceRenderingOff(bool value)
	{
		if (m_MeshLoader == null || !m_LoadComplete)
		{
			return;
		}
		IVisibleProxy.VisibleState visibleState = (EntityActor as RoleEntityActor4Client)?.GetVisibleState() ?? IVisibleProxy.VisibleState.Visible;
		bool flag = ((Enum)visibleState).HasFlag((Enum)(object)IVisibleProxy.VisibleState.Translucent);
		foreach (Renderer item in m_MeshLoader.AllRenderer)
		{
			if (item == null)
			{
				continue;
			}
			if (flag)
			{
				if (EntityActor is RoleEntityActor4Client roleEntityActor4Client && roleEntityActor4Client.GetCurOutLineState() == EOutlineState.Friend && roleEntityActor4Client.CullingGroupLOD >= 2)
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
