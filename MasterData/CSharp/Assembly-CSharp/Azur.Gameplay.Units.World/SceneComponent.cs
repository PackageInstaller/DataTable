using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Units.World.UnitMove;
using Azur.Gameplay.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Units.World;

public class SceneComponent : AzurUnitComponent
{
	private WorldUnit m_TargetUnit;

	private ESceneViewType m_SceneViewType;

	private Dictionary<ESceneViewType, int> m_InstanceMap;

	private bool m_LastEntityLogicVisible = true;

	private bool m_LastEntityViewVisible = true;

	public int WorldMapId => m_TargetUnit.WorldMapId;

	public ESceneViewType SceneViewType => m_SceneViewType;

	protected override void OnCreate()
	{
		m_TargetUnit = m_Target as WorldUnit;
		if (m_TargetUnit == null)
		{
			MJLog.LogError("SceneComponent初始化失败, 目标Unit不是WorldUnit: {0}", m_Target, ELogModule.World);
		}
		else
		{
			m_InstanceMap = new Dictionary<ESceneViewType, int>(2);
		}
	}

	protected override void OnDispose()
	{
		ClearAll();
		m_InstanceMap = null;
		m_TargetUnit = null;
	}

	public void Init(ESceneViewType viewType, int id)
	{
		if (m_InstanceMap != null)
		{
			m_SceneViewType = viewType;
			m_InstanceMap.set_Item(viewType, id);
		}
	}

	public void Clear(ESceneViewType viewType)
	{
		m_InstanceMap?.Remove(viewType);
		if (viewType == ESceneViewType.WorldEntity)
		{
			ClearCachedEntityVisible();
		}
	}

	public void ClearAll()
	{
		m_InstanceMap?.Clear();
		if (m_SceneViewType == ESceneViewType.WorldEntity)
		{
			ClearCachedEntityVisible();
		}
		m_SceneViewType = ESceneViewType.None;
	}

	public bool GetInstance<T>(out T instance) where T : class, IWorldInstance
	{
		return TryGetCertainInstance<T>(m_SceneViewType, out instance);
	}

	public bool TryGetCertainInstance<T>(ESceneViewType viewType, out T instance) where T : class, IWorldInstance
	{
		instance = null;
		switch (viewType)
		{
		case ESceneViewType.None:
			return false;
		case ESceneViewType.WorldEntity:
		{
			if (TryGetWorldEntityInternal(out var worldEntity))
			{
				instance = worldEntity as T;
			}
			break;
		}
		case ESceneViewType.WorldInstance:
		{
			if (TryGetWorldInstanceInternal(out var worldInstance))
			{
				instance = worldInstance as T;
			}
			break;
		}
		default:
			MJLog.LogError("SceneComponent.Init: 未知的实例类型: {0}", m_SceneViewType, ELogModule.World);
			break;
		}
		return instance != null;
	}

	private bool TryGetWorldEntityInternal(out WorldEntity worldEntity)
	{
		worldEntity = null;
		if (m_InstanceMap == null || !m_InstanceMap.TryGetValue(ESceneViewType.WorldEntity, out var value))
		{
			return false;
		}
		EntityHandle entity = EntityManager.GetEntity(value);
		if (entity == null)
		{
			return false;
		}
		worldEntity = entity.GetEntity<WorldEntity>();
		return worldEntity != null;
	}

	private bool TryGetWorldInstanceInternal(out WorldInstance worldInstance)
	{
		worldInstance = null;
		if (m_InstanceMap == null || !m_InstanceMap.TryGetValue(ESceneViewType.WorldInstance, out var value))
		{
			return false;
		}
		if (!AzurWorld.WorldInstanceMgr.TryGetWorldInstance<WorldInstance>(value, out worldInstance))
		{
			return false;
		}
		if (!worldInstance)
		{
			return false;
		}
		return true;
	}

	public bool TryGetCurrentTransform(out Transform transform)
	{
		transform = null;
		switch (m_SceneViewType)
		{
		case ESceneViewType.WorldEntity:
		{
			if (TryGetWorldEntityInternal(out var worldEntity))
			{
				transform = worldEntity.transform.GetRawTransform();
			}
			break;
		}
		case ESceneViewType.WorldInstance:
		{
			if (TryGetWorldInstanceInternal(out var worldInstance))
			{
				transform = worldInstance.transform;
			}
			break;
		}
		}
		if ((bool)transform)
		{
			return true;
		}
		return false;
	}

	public string TryGetCurrentName()
	{
		if (TryGetCurrentTransform(out var transform))
		{
			return transform.name;
		}
		return string.Empty;
	}

	public bool TryGetCurrentPos(out Vector3 pos)
	{
		bool result = false;
		pos = Vector3.negativeInfinity;
		if (TryGetCurrentTransform(out var transform))
		{
			pos = transform.position;
			result = true;
		}
		return result;
	}

	public bool TryGetCurrentRot(out Quaternion rot)
	{
		bool result = false;
		rot = Quaternion.identity;
		if (TryGetCurrentTransform(out var transform))
		{
			rot = transform.rotation;
			result = true;
		}
		return result;
	}

	public bool TryGetCurrentScale(out Vector3 scale)
	{
		bool result = false;
		scale = Vector3.one;
		if (TryGetCurrentTransform(out var transform))
		{
			scale = transform.localScale;
			result = true;
		}
		return result;
	}

	public bool TrySetPosition(Vector3 pos)
	{
		bool flag = false;
		switch (m_SceneViewType)
		{
		case ESceneViewType.WorldEntity:
		{
			if (TryGetWorldEntityInternal(out var worldEntity))
			{
				worldEntity.SetPosition(pos);
				flag = true;
			}
			break;
		}
		case ESceneViewType.WorldInstance:
		{
			if (TryGetWorldInstanceInternal(out var worldInstance))
			{
				worldInstance.transform.position = pos;
				if (worldInstance is VATInstance vATInstance)
				{
					vATInstance.RequestGroundCheckAfterTeleport();
				}
				flag = true;
			}
			break;
		}
		case ESceneViewType.None:
		{
			int defaultAOIContainerId = m_TargetUnit.DefaultAOIContainerId;
			if (defaultAOIContainerId != 0)
			{
				AzurWorld.AOI.SetPos(defaultAOIContainerId, pos);
			}
			flag = true;
			break;
		}
		}
		if (flag)
		{
			TrySetLogicPosAndRot();
		}
		return flag;
	}

	public bool TrySetRotation(Quaternion rot)
	{
		bool flag = false;
		switch (m_SceneViewType)
		{
		case ESceneViewType.WorldEntity:
		{
			if (TryGetWorldEntityInternal(out var worldEntity))
			{
				worldEntity.SetRotation(rot);
				worldEntity.data.moveProperty.SetMoveDirection(rot * Vector3.forward);
				flag = true;
			}
			break;
		}
		case ESceneViewType.WorldInstance:
		{
			if (TryGetWorldInstanceInternal(out var worldInstance))
			{
				worldInstance.transform.rotation = rot;
				flag = true;
			}
			break;
		}
		}
		if (flag)
		{
			TrySetLogicPosAndRot();
		}
		return flag;
	}

	private void TrySetLogicPosAndRot()
	{
		if (Macro.LOGIC_MAX_FRAMERATE != 0f)
		{
			UnitMoveComponent component = m_TargetUnit.GetComponent<UnitMoveComponent>();
			if (component != null)
			{
				TryGetCurrentRot(out var rot);
				TryGetCurrentPos(out var pos);
				component.Teleport(pos, rot);
			}
		}
	}

	private void ClearCachedEntityVisible()
	{
		m_LastEntityLogicVisible = true;
		m_LastEntityViewVisible = true;
	}

	public void SetLogicActive(bool active)
	{
		if (TryGetWorldEntityInternal(out var worldEntity))
		{
			if (active == m_LastEntityLogicVisible)
			{
				return;
			}
			m_LastEntityLogicVisible = active;
			worldEntity.SetLogicActive(active, EntityVisibleData.EEntityVisibleSourceType.WorldUnitControl);
		}
		if (TryGetWorldInstanceInternal(out var worldInstance))
		{
			AzurWorld.visbleMgr.SetWorldInstanceLogicActiveForUnit(active, worldInstance.worldInstanceId, EEntityHideSource.WorldUnitControl);
		}
	}

	public virtual void SetViewActive(bool active)
	{
		if (TryGetWorldEntityInternal(out var worldEntity))
		{
			if (active == m_LastEntityViewVisible)
			{
				return;
			}
			m_LastEntityViewVisible = active;
			worldEntity.SetObjActive(active, EntityVisibleData.EEntityVisibleSourceType.WorldUnitControl, EEffectHiddenType.AllHidden);
			worldEntity.SetColliderActive(active, EntityVisibleData.EEntityVisibleSourceType.WorldUnitControl);
		}
		if (TryGetWorldInstanceInternal(out var worldInstance))
		{
			AzurWorld.visbleMgr.SetWorldInstanceViewVisibleForUnit(active, worldInstance.worldInstanceId, EEntityHideSource.WorldUnitControl);
		}
	}

	public int GetEntityId()
	{
		if (m_SceneViewType != ESceneViewType.WorldEntity)
		{
			return 0;
		}
		if (m_InstanceMap == null || !m_InstanceMap.TryGetValue(m_SceneViewType, out var value))
		{
			return 0;
		}
		return value;
	}

	public int GetWorldInstanceId()
	{
		if (m_SceneViewType != ESceneViewType.WorldInstance)
		{
			return 0;
		}
		if (m_InstanceMap == null || !m_InstanceMap.TryGetValue(m_SceneViewType, out var value))
		{
			return 0;
		}
		return value;
	}
}
