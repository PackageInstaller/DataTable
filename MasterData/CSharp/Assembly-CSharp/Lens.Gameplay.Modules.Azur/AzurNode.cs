using System;
using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class AzurNode
{
	public string name;

	protected Dictionary<int, AliveEntity> m_AttachedEntities = new Dictionary<int, AliveEntity>();

	protected Dictionary<int, WorldInstance> m_AttachedWorldInstance = new Dictionary<int, WorldInstance>();

	protected HashSet<GameObject> m_AttachedObjects = new HashSet<GameObject>();

	protected List<GameObject> m_RemovedObjects = new List<GameObject>();

	private Dictionary<Renderer, bool> m_RendererViewStates = new Dictionary<Renderer, bool>();

	public Transform transform { get; private set; }

	public bool active { get; private set; }

	public bool viewActive { get; private set; }

	public IReadOnlyDictionary<int, AliveEntity> attachedEntities => m_AttachedEntities;

	public IReadOnlyDictionary<int, WorldInstance> attachedWorldInstances => m_AttachedWorldInstance;

	public event Action<int, string> OnAttachEntity;

	public event Action<int, string> OnDetachEntity;

	public event Action<int, string> OnAttachWorldInstance;

	public event Action<int, string> OnDetachWorldInstance;

	public void Init(string name)
	{
		this.name = name;
		GameObject gameObject = new GameObject(this.name);
		transform = gameObject.transform;
		active = true;
		viewActive = true;
	}

	public void Destroy()
	{
		name = string.Empty;
		active = false;
		viewActive = false;
		RestoreRendererViewStates();
		m_AttachedEntities.Clear();
		m_AttachedWorldInstance.Clear();
		m_AttachedObjects.Clear();
		m_RemovedObjects.Clear();
		OnAttachEntity = null;
		OnDetachEntity = null;
		OnAttachWorldInstance = null;
		OnDetachWorldInstance = null;
		UnityEngine.Object.Destroy(transform.gameObject);
		transform = null;
	}

	public virtual void AttachToNode(EntityHandle handle, bool setParent = true)
	{
		AliveEntity entity = handle.GetEntity<AliveEntity>();
		m_AttachedEntities.set_Item(entity.data.entityId, entity);
		entity.data.relatedWorldNode = name;
		if (setParent)
		{
			entity.transform.SetParent(transform);
		}
		AzurWorld.visbleMgr.SetEntityVisible(active, entity.data.entityId, EEntityHideSource.AzurWorldNode);
		AzurWorld.visbleMgr.SetEntityViewVisibleForAzurNode(viewActive, entity.data.entityId);
		OnAttachEntity?.Invoke(entity.data.entityId, name);
	}

	public virtual void AttachToNode(WorldInstance worldInstance, bool setParent = true)
	{
		int worldInstanceId = worldInstance.worldInstanceId;
		m_AttachedWorldInstance.set_Item(worldInstanceId, worldInstance);
		if (setParent)
		{
			worldInstance.transform.SetParent(transform);
		}
		AzurWorld.visbleMgr.SetWorldInstanceVisible(active, worldInstanceId, EEntityHideSource.AzurWorldNode);
		AzurWorld.visbleMgr.SetWorldInstanceViewVisibleForAzurNode(viewActive, worldInstanceId);
		OnAttachWorldInstance?.Invoke(worldInstanceId, name);
	}

	public virtual void AttachToNode(GameObject go, bool setParent = true)
	{
		m_AttachedObjects.Add(go);
		if (setParent)
		{
			go.transform.SetParent(transform);
		}
		if (!viewActive)
		{
			SetGameObjectViewActive(go, visible: false);
		}
	}

	public virtual void Deattach(int entityId, bool refresh)
	{
		m_AttachedEntities.Remove(entityId);
		if (refresh)
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, entityId, EEntityHideSource.AzurWorldNode);
			AzurWorld.visbleMgr.SetEntityViewVisibleForAzurNode(show: true, entityId);
		}
		OnDetachEntity?.Invoke(entityId, name);
	}

	public virtual void Detach(WorldInstance worldInstance, bool refresh)
	{
		int worldInstanceId = worldInstance.worldInstanceId;
		m_AttachedWorldInstance.Remove(worldInstanceId);
		if (refresh)
		{
			AzurWorld.visbleMgr.SetWorldInstanceVisible(isVisible: true, worldInstanceId, EEntityHideSource.AzurWorldNode);
			AzurWorld.visbleMgr.SetWorldInstanceViewVisibleForAzurNode(isVisible: true, worldInstanceId);
		}
		OnDetachWorldInstance?.Invoke(worldInstanceId, name);
	}

	public virtual void Deattach(GameObject go)
	{
		m_AttachedObjects.Remove(go);
		SetGameObjectViewActive(go, visible: true);
	}

	public void SetActive(bool active)
	{
		if ((bool)transform && this.active != active)
		{
			InterSetActive(active);
			this.active = active;
		}
	}

	public void SetViewActive(bool viewActive)
	{
		if ((bool)transform && this.viewActive != viewActive)
		{
			this.viewActive = viewActive;
			InterSetViewActive(viewActive);
		}
	}

	protected void SetAttachedEntitiesVisible(bool visible, bool viewOnly)
	{
		foreach (int key in m_AttachedEntities.Keys)
		{
			if (viewOnly)
			{
				AzurWorld.visbleMgr.SetEntityViewVisibleForAzurNode(visible, key);
			}
			else
			{
				AzurWorld.visbleMgr.SetEntityVisible(visible, key, EEntityHideSource.AzurWorldNode);
			}
		}
		foreach (int key2 in m_AttachedWorldInstance.Keys)
		{
			if (viewOnly)
			{
				AzurWorld.visbleMgr.SetWorldInstanceViewVisibleForAzurNode(visible, key2);
			}
			else
			{
				AzurWorld.visbleMgr.SetWorldInstanceVisible(visible, key2, EEntityHideSource.AzurWorldNode);
			}
		}
	}

	protected virtual void InterSetViewActive(bool visible)
	{
		SetAttachedEntitiesVisible(visible, viewOnly: true);
		if (visible)
		{
			RestoreRendererViewStates();
		}
		foreach (GameObject attachedObject in m_AttachedObjects)
		{
			SetGameObjectViewActive(attachedObject, visible);
		}
	}

	private void RestoreRendererViewStates()
	{
		foreach (KeyValuePair<Renderer, bool> rendererViewState in m_RendererViewStates)
		{
			if ((bool)rendererViewState.Key)
			{
				rendererViewState.Key.forceRenderingOff = rendererViewState.Value;
			}
		}
		m_RendererViewStates.Clear();
	}

	protected void SetChildrenViewActive(bool visible)
	{
		ModelControl[] componentsInChildren = transform.GetComponentsInChildren<ModelControl>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			int entityId = componentsInChildren[i].entityId;
			if (!m_AttachedEntities.ContainsKey(entityId) && EntityManager.GetEntity(entityId) != null)
			{
				AzurWorld.visbleMgr.SetEntityViewVisibleForAzurNode(visible, entityId);
			}
		}
		WorldInstance[] componentsInChildren2 = transform.GetComponentsInChildren<WorldInstance>(includeInactive: true);
		foreach (WorldInstance worldInstance in componentsInChildren2)
		{
			if (!m_AttachedWorldInstance.ContainsKey(worldInstance.worldInstanceId))
			{
				AzurWorld.visbleMgr.SetWorldInstanceViewVisibleForAzurNode(visible, worldInstance.worldInstanceId);
			}
		}
		Renderer[] componentsInChildren3 = transform.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren3)
		{
			ModelControl componentInParent = renderer.GetComponentInParent<ModelControl>(includeInactive: true);
			if ((!componentInParent || EntityManager.GetEntity(componentInParent.entityId) == null) && !renderer.GetComponentInParent<WorldInstance>(includeInactive: true))
			{
				SetRendererViewActive(renderer, visible);
			}
		}
	}

	protected void SetGameObjectViewActive(GameObject go, bool visible)
	{
		if ((bool)go)
		{
			Renderer[] componentsInChildren = go.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer renderer in componentsInChildren)
			{
				SetRendererViewActive(renderer, visible);
			}
		}
	}

	private void SetRendererViewActive(Renderer renderer, bool visible)
	{
		if (visible)
		{
			if (m_RendererViewStates.TryGetValue(renderer, out var value))
			{
				renderer.forceRenderingOff = value;
				m_RendererViewStates.Remove(renderer);
			}
		}
		else
		{
			if (!m_RendererViewStates.ContainsKey(renderer))
			{
				m_RendererViewStates.Add(renderer, renderer.forceRenderingOff);
			}
			renderer.forceRenderingOff = true;
		}
	}

	protected virtual void InterSetActive(bool active)
	{
		if (!transform)
		{
			return;
		}
		SetAttachedEntitiesVisible(active, viewOnly: false);
		foreach (GameObject attachedObject in m_AttachedObjects)
		{
			if (attachedObject != null)
			{
				attachedObject.SetActive(active);
			}
			else
			{
				m_RemovedObjects.Add(attachedObject);
			}
		}
		foreach (GameObject removedObject in m_RemovedObjects)
		{
			m_AttachedObjects.Remove(removedObject);
		}
		m_RemovedObjects.Clear();
	}
}
