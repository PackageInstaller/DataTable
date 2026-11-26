using System.Collections.Generic;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using YooAsset;

namespace Lens.Gameplay.Modules.Azur;

public class AOIItem_PlayableObject : AOIItemBase, IAOICreateEntity, IAOIPosChangeItem, IExcludeDataAccessor, IWorldInstanceCreatedCallback
{
	private PlayableObjectEntityCreateData m_CreateData;

	private EntityHandle m_WorldEntityHandle;

	private Vector3? m_CachePosition;

	private List<EEntityHideSource> m_WorldEntityActiveReasons = new List<EEntityHideSource>();

	private List<EEntityHideSource> m_WorldEntityVisibleReasons = new List<EEntityHideSource>();

	private List<EEntityHideSource> m_WorldEntityActiveShowReasons = new List<EEntityHideSource>();

	private List<EEntityHideSource> m_WorldEntityVisibleShowReasons = new List<EEntityHideSource>();

	public EAOIExcludeType excludeType => EAOIExcludeType.Playable;

	public int excludeId => GetPlayableId();

	public override void OnReset()
	{
		base.OnReset();
		m_CachePosition = null;
		m_CreateData = default;
		m_WorldEntityHandle = null;
		m_WorldEntityActiveReasons.Clear();
		m_WorldEntityVisibleReasons.Clear();
		m_WorldEntityActiveShowReasons.Clear();
		m_WorldEntityVisibleShowReasons.Clear();
	}

	public void Init(AOIBaseInfo baseInfo, PlayableObjectEntityCreateData createData)
	{
		m_AOIBaseInfo = baseInfo;
		m_CreateSource = EAOIItemCreateSource.Playable;
		m_CreateData = createData;
		m_CreateData.worldInstanceCreationData.callback = this;
		m_UserData = createData.worldInstanceCreationData;
	}

	public int GetPlayableId()
	{
		return m_CreateData.unitId;
	}

	protected override void OnItemInRange()
	{
		if (m_EntityID == 0)
		{
			LoadPriority loadPriority = ((!AzurWorld.PlayableUnitMgr.IsPlayableRunning(m_CreateData.unitId)) ? m_CreateData.worldInstanceCreationData.loadPriority : LoadPriority.High);
			if (m_CachePosition.HasValue && (m_CreateData.worldInstanceCreationData.objectType == EWorldObjectType.Npc || m_CreateData.worldInstanceCreationData.objectType == EWorldObjectType.NpcKiBo))
			{
				WorldInstanceCreationData worldInstanceCreationData = m_CreateData.worldInstanceCreationData;
				worldInstanceCreationData.pos = m_CachePosition.Value;
				m_CreateData.worldInstanceCreationData = worldInstanceCreationData;
			}
			m_EntityID = AOIHelper.CreateWorldEntity(m_CreateData.worldInstanceCreationData, loadPriority);
			WorldAOIMgr.ChangeCount(add: true, this);
		}
	}

	protected override void OnItemOutOfRange(EAOIOutOfRangeReason destroyType)
	{
		if (m_EntityID != 0 && m_WorldEntityHandle != null)
		{
			m_WorldEntityActiveReasons.Clear();
			m_WorldEntityVisibleReasons.Clear();
			m_WorldEntityActiveShowReasons.Clear();
			m_WorldEntityVisibleShowReasons.Clear();
			if (m_WorldEntityHandle != null && m_WorldEntityHandle.IsValid())
			{
				AzurWorld.visbleMgr.GetEntitySingleHideReasonForAOI(m_WorldEntityHandle, ref m_WorldEntityActiveReasons, ref m_WorldEntityVisibleReasons);
				AzurWorld.visbleMgr.GetEntitySingleShowReasonForAOI(m_WorldEntityHandle, ref m_WorldEntityActiveShowReasons, ref m_WorldEntityVisibleShowReasons);
			}
			m_CreateData.callbacks?.OnBeforeEntityDestroy(m_WorldEntityHandle);
			AOIHelper.RemoveEntityWithEntityId(m_EntityID);
			int entityID = m_EntityID;
			m_EntityID = 0;
			m_WorldEntityHandle = null;
			m_CreateData.callbacks?.OnEntityDestroyed(entityID);
			WorldAOIMgr.ChangeCount(add: false, this);
		}
		else if (m_EntityID != 0)
		{
			AOIHelper.RemoveEntityWithEntityId(m_EntityID);
			m_EntityID = 0;
			m_WorldEntityHandle = null;
			m_CreateData.callbacks?.OnEntityDestroyed(m_EntityID);
			WorldAOIMgr.ChangeCount(add: false, this);
		}
	}

	private void WorldEntityCreateCallback(IWorldInstance worldInstance)
	{
		WorldEntity worldEntity = worldInstance as WorldEntity;
		m_WorldEntityHandle = worldEntity.BindHandle;
		worldEntity?.SetVisible(visible: true);
		worldEntity?.RefreshAOILevel(m_AOILevel);
		m_EntityID = worldEntity.data.entityId;
		m_CreateData.callbacks?.OnEntityCreateStart(m_EntityID);
		AzurWorld.visbleMgr.ResumeEntityHideReasonForAOI(m_EntityID, m_WorldEntityActiveReasons, m_WorldEntityVisibleReasons);
		AzurWorld.visbleMgr.ResumeEntityShowReasonForAOI(m_EntityID, m_WorldEntityActiveShowReasons, m_WorldEntityVisibleShowReasons);
		m_WorldEntityActiveReasons.Clear();
		m_WorldEntityVisibleReasons.Clear();
		m_WorldEntityActiveShowReasons.Clear();
		m_WorldEntityVisibleShowReasons.Clear();
		RefreshEffectDist();
		m_CreateData.callbacks?.OnEntityCreated(m_WorldEntityHandle);
		WorldAOIMgr.ChangeCount(add: true, this);
	}

	protected override void OnDistChange()
	{
		base.OnDistChange();
		if (GetEntityHandle()?.entity is WorldItemEntity worldItemEntity)
		{
			worldItemEntity.UpdateWorldItemEntityDis();
		}
	}

	protected override void OnDistUpdateChange()
	{
		RefreshEntityDist();
	}

	private void RefreshEntityDist()
	{
		Entity entity = GetEntityHandle()?.entity;
		if (entity != null)
		{
			entity.AOIDist2D = m_Dist2D;
			entity.AOIDist3D = m_Dist3D;
			entity.AOIEffectDist2D = m_EffectDist2D;
		}
	}

	public EntityHandle GetEntityHandle()
	{
		return m_WorldEntityHandle;
	}

	public override void RefreshPos()
	{
		if (m_WorldEntityHandle != null && m_WorldEntityHandle.IsValid() && m_WorldEntityHandle.entity.data.entityId == m_EntityID)
		{
			Vector3 position = m_WorldEntityHandle.entity.transform.position;
			Vector3 value = position;
			Vector3? cachePosition = m_CachePosition;
			if (value != cachePosition)
			{
				SetPos(position, internalUpdate: true);
				m_CachePosition = position;
			}
		}
	}

	protected override void OnVisibleAOILevelChange(EAOILevel level)
	{
		base.OnVisibleAOILevelChange(level);
		EntityHandle entity = AOIHelper.GetEntity(m_EntityID);
		if (entity != null)
		{
			if (entity.entity is WorldEntity worldEntity)
			{
				worldEntity.RefreshAOILevel(level);
			}
			m_CreateData.callbacks?.OnAOILevelChange(level);
		}
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		WorldEntityCreateCallback(worldInstance);
	}

	public PlayableObjectEntityCreateData GetPlayableObjectCreateData()
	{
		return m_CreateData;
	}
}
