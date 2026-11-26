using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class DynamicCreateEntityAndPlayAnim : BaseCommonAction, IWorldInstanceCreatedCallback
{
	private int m_EntityId;

	private int m_SpawnerId;

	private EWorldObjectType m_ObjectType;

	private Vector3 m_Position;

	private Vector3 m_Rotation;

	private Vector3 m_CenterPoint;

	private Transform m_EntityParent;

	private List<int> m_HideEntityId = new List<int>();

	private List<DynamicCreateEntityAndPlayAnimData.AnimData> m_AnimNameList;

	private int m_PlayAnimIndex;

	private int m_HandlerID;

	private bool m_IsPreload;

	private bool m_IsPreloadFinish;

	private bool m_IsPreloadStart;

	private bool m_IsLoop;

	private string m_AnimName;

	private bool m_IsExitIdle;

	private float m_CurrentTime;

	private DynamicCreateEntityAndPlayAnimData.AnimData m_CurrentAnimData;

	private int m_PerformID;

	protected override void OnPreload()
	{
		if (m_CurrentStatus >= ECommonActionStatus.Running)
		{
			return;
		}
		m_IsPreload = true;
		m_IsPreloadFinish = false;
		m_IsPreloadStart = false;
		if (GetConfigData<DynamicCreateEntityAndPlayAnimData>() == null)
		{
			return;
		}
		DynamicCreateEntityAndPlayAnimData dynamicCreateEntityAndPlayAnimData = GetConfigData<DynamicCreateEntityAndPlayAnimData>();
		m_SpawnerId = dynamicCreateEntityAndPlayAnimData.spawnerId;
		m_Position = dynamicCreateEntityAndPlayAnimData.position;
		m_Rotation = dynamicCreateEntityAndPlayAnimData.rotation;
		if (GetBlackBoardValue<Transform>("entityParent", out m_EntityParent))
		{
			GetBlackBoardValue<Vector3>("centerPoint", out m_CenterPoint);
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.DefaultEntityCreated, OnObjDefaultEntityCreated);
			InitAnim();
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_SpawnerId);
			if (!(data == null))
			{
				m_ObjectType = data.GetObjectType();
				HideEntity();
				CreateEntity(data);
			}
		}
	}

	protected override void OnExecute()
	{
		if (m_IsPreload)
		{
			m_IsPreload = false;
			SetStatus(ECommonActionStatus.Running);
			if (m_IsPreloadFinish)
			{
				AzurWorld.visbleMgr.SetEntityVisible(show: true, m_EntityId, EEntityHideSource.DungeonPreloadHide);
				m_PlayAnimIndex = 0;
				SetEntityAnim();
			}
			else if (m_EntityId == 0)
			{
				CreateEntityBySpawner();
			}
			return;
		}
		if (GetConfigData<DynamicCreateEntityAndPlayAnimData>() == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		DynamicCreateEntityAndPlayAnimData dynamicCreateEntityAndPlayAnimData = GetConfigData<DynamicCreateEntityAndPlayAnimData>();
		m_SpawnerId = dynamicCreateEntityAndPlayAnimData.spawnerId;
		m_Position = dynamicCreateEntityAndPlayAnimData.position;
		m_Rotation = dynamicCreateEntityAndPlayAnimData.rotation;
		if (!GetBlackBoardValue<Transform>("entityParent", out m_EntityParent))
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		GetBlackBoardValue<Vector3>("centerPoint", out m_CenterPoint);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.DefaultEntityCreated, OnObjDefaultEntityCreated);
		SetStatus(ECommonActionStatus.Running);
		InitAnim();
		CreateEntityBySpawner();
	}

	private void InitAnim()
	{
		DynamicCreateEntityAndPlayAnimData dynamicCreateEntityAndPlayAnimData = GetConfigData<DynamicCreateEntityAndPlayAnimData>();
		m_AnimNameList = dynamicCreateEntityAndPlayAnimData.animList;
	}

	private void CreateEntityBySpawner()
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_SpawnerId);
		if (data == null)
		{
			SetStatus(ECommonActionStatus.Fail);
			return;
		}
		m_ObjectType = data.GetObjectType();
		HideEntity();
		CreateEntity(data);
	}

	private void CreateEntity(TDWorldSpawner tdWorldSpawner)
	{
		WorldInstanceCreationData creationData = new WorldInstanceCreationData
		{
			spawnerId = m_SpawnerId,
			pos = m_CenterPoint + m_Position,
			rot = Quaternion.Euler(m_Rotation),
			callback = this,
			dynamic = true
		};
		if (m_IsPreload)
		{
			m_IsPreloadStart = true;
			EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.EMPActionEntityPreloadStart);
		}
		m_EntityId = EntityManager.CreateWorldEntity(creationData);
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnEntityCreated(worldInstance);
	}

	private void OnEntityCreated(IWorldInstance worldInstance)
	{
		WorldEntity worldEntity = worldInstance as WorldEntity;
		if (m_EntityId == worldEntity.data.entityId)
		{
			worldEntity.transform.SetParent(m_EntityParent);
			if (m_IsPreloadStart)
			{
				EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.EMPActionEntityPreloadFinish);
			}
			if (m_IsPreload)
			{
				m_IsPreloadFinish = true;
				AzurWorld.visbleMgr.SetEntityVisible(show: false, m_EntityId, EEntityHideSource.DungeonPreloadHide);
				SetStatus(ECommonActionStatus.Running);
			}
			else
			{
				SetEntityAnim();
			}
		}
	}

	private void HideEntity()
	{
		List<EntityHandle> allEntities = EntityManager.GetAllEntities();
		if (allEntities == null)
		{
			return;
		}
		for (int i = 0; i < allEntities.Count; i++)
		{
			EntityHandle entityHandle = allEntities.get_Item(i);
			WorldEntity worldEntity = entityHandle?.GetEntity<WorldEntity>();
			if (worldEntity != null && !worldEntity.worldData.dynamic && worldEntity.worldData.spawnerId == m_SpawnerId && worldEntity.data.entityId != m_EntityId)
			{
				EntityManager.SetEntityHide(entityHandle, EEntityHideSource.EMPCreateEntity, hide: true);
				m_HideEntityId.Add(worldEntity.data.entityId);
			}
		}
	}

	private void OnObjDefaultEntityCreated(EWorldObjectEvent id, VarList args)
	{
		if (args.GetObject(2) is EntityHandle entityHandle)
		{
			WorldEntity entity = entityHandle.GetEntity<WorldEntity>();
			if (entity != null && !entity.worldData.dynamic && entity.worldData.spawnerId == m_SpawnerId && entity.data.entityId != m_EntityId)
			{
				EntityManager.SetEntityHide(entityHandle, EEntityHideSource.EMPCreateEntity, hide: true);
				m_HideEntityId.Add(entity.data.entityId);
			}
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_EntityId != 0 && m_PlayAnimIndex < m_AnimNameList.Count)
		{
			EntityManager.GetEntity(m_EntityId);
		}
	}

	private void ClearEntityAnim()
	{
		if (m_PlayAnimIndex < m_AnimNameList.Count)
		{
			EntityHandle entity = EntityManager.GetEntity(m_EntityId);
			if (entity != null && entity.entity != null)
			{
				entity.entity.data.animator.SetBool(AnimParamHash.ToHash(m_CurrentAnimData.animName), value: false);
			}
		}
	}

	private void SetEntityAnim()
	{
		if (m_PlayAnimIndex >= m_AnimNameList.Count)
		{
			m_PlayAnimIndex = 0;
		}
		if (m_AnimNameList.Count == 0)
		{
			SetStatus(ECommonActionStatus.Success);
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(m_EntityId);
		if (entity != null && entity.entity != null && entity.entity is WorldEntity entity2)
		{
			m_CurrentAnimData = m_AnimNameList.get_Item(m_PlayAnimIndex);
			if (m_ObjectType == EWorldObjectType.NpcKiBo)
			{
				PlayKiboNpcAnim(entity, m_CurrentAnimData);
			}
			else
			{
				PlayNpcAnim(entity2, m_CurrentAnimData);
			}
			SetStatus(ECommonActionStatus.Running);
		}
	}

	private void PlayNpcAnim(WorldEntity entity, DynamicCreateEntityAndPlayAnimData.AnimData animData)
	{
		entity.PlayWorldAnimation(animData.animName, animData.waitTime, OnAnimationEndCall, OnAnimationHandlerCreateCall, animData.weaponeId);
	}

	private void OnAnimationEndCall(bool success)
	{
		if (m_EntityId != 0)
		{
			m_PerformID = 0;
			m_HandlerID = 0;
			SetStatus(success ? ECommonActionStatus.Success : ECommonActionStatus.Fail);
			m_PlayAnimIndex++;
			SetEntityAnim();
		}
	}

	private void OnAnimationHandlerCreateCall(int handlerID)
	{
		m_HandlerID = handlerID;
	}

	private void PlayKiboNpcAnim(EntityHandle entityHandle, DynamicCreateEntityAndPlayAnimData.AnimData animData)
	{
		PresentationUtility.SyncSetPerformAction(entityHandle, PresentationUtility.EPerformActionType.PlayAnimation, animData.animName, 0f, animData.waitTime, hideHud: false, needAutoStop: true, OnPerformEnd);
		entityHandle.entity.state.SetTrigger(entityHandle.entity.state.globalData.Perform);
	}

	private void OnPerformEnd(int entityId, bool success)
	{
		if (m_EntityId == entityId)
		{
			OnAnimationEndCall(success);
		}
	}

	protected override void OnStop()
	{
		AzurWorld.visbleMgr.SetEntityVisible(show: true, m_EntityId, EEntityHideSource.DungeonPreloadHide);
		EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.DefaultEntityCreated, OnObjDefaultEntityCreated);
		for (int i = 0; i < m_HideEntityId.Count; i++)
		{
			EntityManager.SetEntityHide(m_HideEntityId.get_Item(i), EEntityHideSource.EMPCreateEntity, hide: false);
		}
		EntityManager.RemoveEntityWithEntityId(m_EntityId);
		m_HideEntityId.Clear();
		m_AnimNameList = null;
		m_SpawnerId = 0;
		m_Position = Vector3.zero;
		m_Rotation = Vector3.zero;
		m_CenterPoint = Vector3.zero;
		m_EntityParent = null;
		m_EntityId = 0;
		m_IsPreload = false;
		m_IsPreloadFinish = false;
		m_IsPreloadStart = false;
	}
}
