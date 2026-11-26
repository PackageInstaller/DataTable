using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Extension;
using Azur.Gameplay.Table;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Pathfinding.RVO;
using UnityEngine;
using UnityEngine.Pool;

namespace Azur.Gameplay.Units.World;

public class WorldInstance : MonoBehaviour, IWorldInstance
{
	public int spawnerId;

	public EWorldObjectType objectType;

	public int worldInstanceId;

	public RVOController rvoCtrl;

	private float m_AOIDist3D;

	private float m_AOIDist2D;

	private int m_DegradeParam = 100;

	private int m_DegradeUpdateAcc;

	private float m_PendingDegradeDeltaTime;

	private bool m_LogicActive;

	private bool m_ViewActive;

	private EventListHandler<bool> m_OnLogicActiveChangeListeners = new EventListHandler<bool>();

	private EventListHandler<bool> m_OnViewActiveChangeListeners = new EventListHandler<bool>();

	public ulong worldUnitID { get; protected set; }

	public float AOIDist3D => m_AOIDist3D;

	public float AOIDist2D => m_AOIDist2D;

	public bool HasAOIDistance { get; private set; }

	public int DegradeParam => m_DegradeParam;

	public bool IsDegradeSilenced => m_DegradeParam <= 0;

	public bool LogicActive => m_LogicActive;

	public bool ViewActive => m_ViewActive;

	public void Init(int worldInstanceId)
	{
		this.worldInstanceId = worldInstanceId;
		HasAOIDistance = false;
		m_LogicActive = true;
		m_ViewActive = true;
		OnInit();
	}

	protected virtual void OnInit()
	{
	}

	public void Dispose()
	{
		CheckMeshLODUnload();
		OnDispose();
		m_DegradeParam = 100;
		m_DegradeUpdateAcc = 0;
		m_PendingDegradeDeltaTime = 0f;
		HasAOIDistance = false;
		m_OnLogicActiveChangeListeners.Clear();
		m_OnViewActiveChangeListeners.Clear();
	}

	private void OnDestroy()
	{
		m_OnLogicActiveChangeListeners = null;
		m_OnViewActiveChangeListeners = null;
	}

	protected virtual void OnDispose()
	{
	}

	public virtual void UpdateInstance(float dt)
	{
	}

	public void SetWorldUnitId(ulong worldUnitID)
	{
		this.worldUnitID = worldUnitID;
		CheckMeshLODLoad();
	}

	public virtual void RefreshAOILevel(EAOILevel aoiLevel)
	{
	}

	public void SetAOIDist(float dist3D, float dist2D)
	{
		m_AOIDist3D = dist3D;
		m_AOIDist2D = dist2D;
		HasAOIDistance = true;
	}

	public void SetDegradeParam(int param)
	{
		param = WorldDegradeParam.Clamp(param);
		if (m_DegradeParam != param)
		{
			m_DegradeParam = param;
			OnDegradeParamChanged(param);
		}
	}

	public void ClearDegradeParam()
	{
		SetDegradeParam(100);
	}

	public bool TryGetUpdateDeltaTime(float deltaTime, out float updateDeltaTime)
	{
		if (IsDegradeSilenced)
		{
			m_PendingDegradeDeltaTime = 0f;
			updateDeltaTime = 0f;
			return false;
		}
		if (m_DegradeParam < 100)
		{
			m_PendingDegradeDeltaTime += deltaTime;
			m_DegradeUpdateAcc += m_DegradeParam;
			if (m_DegradeUpdateAcc < 100)
			{
				updateDeltaTime = 0f;
				return false;
			}
			m_DegradeUpdateAcc -= 100;
			updateDeltaTime = m_PendingDegradeDeltaTime;
			m_PendingDegradeDeltaTime = 0f;
			return true;
		}
		updateDeltaTime = deltaTime + m_PendingDegradeDeltaTime;
		m_PendingDegradeDeltaTime = 0f;
		return true;
	}

	protected virtual void OnDegradeParamChanged(int param)
	{
		m_DegradeUpdateAcc = (int)((long)worldInstanceId * 37L % 100);
	}

	public void SetLogicActive(bool active)
	{
		if (m_LogicActive == active)
		{
			if (gameObject.activeSelf != active)
			{
				gameObject.SetActive(active);
			}
		}
		else
		{
			m_LogicActive = active;
			OnLogicActive();
		}
	}

	public void SetViewActive(bool active)
	{
		if (m_ViewActive != active)
		{
			m_ViewActive = active;
			OnViewActive();
		}
	}

	protected virtual void OnLogicActive()
	{
		gameObject.SetActive(m_LogicActive);
		m_OnLogicActiveChangeListeners.Invoke(m_LogicActive);
	}

	protected virtual void OnViewActive()
	{
		m_OnViewActiveChangeListeners.Invoke(m_ViewActive);
	}

	public void AddOnLogicActiveChangeListener(Action<bool> listener)
	{
		m_OnLogicActiveChangeListeners.Add(listener);
	}

	public void AddOnViewActiveChangeListener(Action<bool> listener)
	{
		m_OnViewActiveChangeListeners.Add(listener);
	}

	public void RemoveOnLogicActiveChangeListener(Action<bool> listener)
	{
		m_OnLogicActiveChangeListeners.Remove(listener);
	}

	public void RemoveOnViewActiveChangeListener(Action<bool> listener)
	{
		m_OnViewActiveChangeListeners.Remove(listener);
	}

	public void ConvertCollidersLayer()
	{
		if (objectType == EWorldObjectType.HomeTerrain || objectType == EWorldObjectType.CollisionAirWall || objectType == EWorldObjectType.CommonAirWall || objectType == EWorldObjectType.VehicleItem)
		{
			return;
		}
		ICollider component = GetComponent<ICollider>();
		if (component == null)
		{
			return;
		}
		List<Collider> list = CollectionPool<List<Collider>, Collider>.Get();
		list.Clear();
		component.GetAllColliders(list);
		foreach (Collider item in list)
		{
			if (!WorldItemEntity.ConvertColliderExceptLayers.Contains(item.gameObject.layer))
			{
				item.gameObject.layer = 9;
			}
		}
		CollectionPool<List<Collider>, Collider>.Release(list);
	}

	public void InitRVOController(EColliderDefinitionType colliderType)
	{
		Transform transform = base.transform.FindChildRecursive("RVO", 1);
		if (!transform)
		{
			transform = new GameObject("RVO").transform;
			transform.Reset(base.transform, isResetScale: true);
		}
		transform.gameObject.SetActive(value: true);
		RVOController orAddComponent = transform.gameObject.GetOrAddComponent<RVOController>();
		if (TryGetComponent<CapsuleCollider>(out var component))
		{
			Vector3 center = component.center;
			center.y = 0f;
			transform.localPosition = center;
			orAddComponent.height = component.height;
			orAddComponent.center = orAddComponent.height * 0.5f;
			orAddComponent.radius = component.radius + 0.2f;
		}
		else
		{
			transform.localPosition = Vector3.zero;
			orAddComponent.radius = 0.3f;
			orAddComponent.center = 1f;
			orAddComponent.height = 2f;
		}
		rvoCtrl = orAddComponent;
		AzurWorld.RVOMgr.RefreshRVOCtrl(orAddComponent, colliderType);
	}

	private void CheckMeshLODLoad()
	{
		if (worldUnitID != 0L)
		{
			return;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (!(data != null) || data.BasicType != EWorldBasicType.Item)
		{
			return;
		}
		ItemModelControl component = GetComponent<ItemModelControl>();
		if ((bool)component)
		{
			for (int i = 0; i < component.renderControls.Count; i++)
			{
				component.renderControls.get_Item(i).Init(data.resourceId, 0f);
			}
		}
	}

	private void CheckMeshLODUnload()
	{
		if (worldUnitID != 0L)
		{
			return;
		}
		ItemModelControl component = GetComponent<ItemModelControl>();
		if ((bool)component)
		{
			for (int i = 0; i < component.renderControls.Count; i++)
			{
				component.renderControls.get_Item(i).Dispose();
			}
		}
	}
}
