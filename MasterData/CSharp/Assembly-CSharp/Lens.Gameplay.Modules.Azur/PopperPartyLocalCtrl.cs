using System;
using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Log;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CharacterMovement;
using Lens.Gameplay.UI.Util;
using Protocal.Cs;
using Protocal.ProtoID;
using Runtime.Collision;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartyLocalCtrl
{
	private PopperPartyMgr m_Mgr;

	private bool m_ReqTransferFlag;

	private Dictionary<uint, bool> m_WaiPlayerCreateDict = new Dictionary<uint, bool>();

	private CapsuleCollider m_MainControlCapsule;

	private EntityHandle m_MainControl;

	public CapsuleCollider GetMainControlCapsule()
	{
		return m_MainControlCapsule;
	}

	public void OnMainControlSet(EntityHandle handle, uint playerUID)
	{
		if (m_Mgr != null && m_Mgr.IsInPopperPary())
		{
			m_MainControl = handle;
			m_MainControlCapsule = handle.GetEntity<AliveEntity>().transform.gameObject.GetComponent<CapsuleCollider>();
			if (!OnCheckPlayerDead(handle))
			{
				CharacterMovement characterMovement = handle.GetEntity<AliveEntity>().characterMovement;
				characterMovement.BeforeFilterCollided = (Action<EntityHandle>)Delegate.Remove(characterMovement.BeforeFilterCollided, new Action<EntityHandle>(OnTriggerEnter));
				characterMovement.BeforeFilterCollided = (Action<EntityHandle>)Delegate.Combine(characterMovement.BeforeFilterCollided, new Action<EntityHandle>(OnTriggerEnter));
				characterMovement.Collided -= OnItemTrigger;
				characterMovement.Collided += OnItemTrigger;
			}
		}
	}

	private void OnItemTrigger(ref CollisionResult collisionResult)
	{
		if (!m_Mgr.IsInPopperPary())
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collisionResult.collider);
		AliveEntity entity = controllingEntity.GetEntity<AliveEntity>();
		WorldItemEntity worldItemEntity = entityFromCollider.entityHandle?.GetEntity<WorldItemEntity>();
		NpcEntity npcEntity = entityFromCollider.entityHandle?.GetEntity<NpcEntity>();
		if (entity != null)
		{
			if (worldItemEntity != null)
			{
				HandleItemEntityTrigger(ref collisionResult, worldItemEntity, controllingEntity, entity);
			}
			else if (npcEntity != null)
			{
				HandleNpcEntityTrigger(ref collisionResult, controllingEntity, npcEntity, entity);
			}
		}
	}

	private void HandleNpcEntityTrigger(ref CollisionResult collisionResult, EntityHandle playerEntity, NpcEntity npcEntity, AliveEntity aliveEntity)
	{
		EWorldObjectType worldType = npcEntity.data.worldType;
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collisionResult.collider);
		if (EWorldObjectType.PopperPartyLavaArmadillo == worldType || EWorldObjectType.PopperPartyWildBoarBoss == worldType)
		{
			ConfigObject element = SkillConfigManager.GetElement(AzurWorld.popperPartyMgr.TryGetElementIDByType((int)worldType));
			if (!(element == null))
			{
				PartyStateElement partyStateElement = ElementRuntimeTypeMap.ParseToElement(element) as PartyStateElement;
				partyStateElement.Parse(element, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
				partyStateElement.SetExecutor(entityFromCollider.entityHandle, playerEntity);
				partyStateElement.SetAttackerCacheInfo(collisionResult.point, collisionResult.normal);
				aliveEntity.Execute(partyStateElement);
			}
		}
	}

	private void HandleItemEntityTrigger(ref CollisionResult collisionResult, WorldItemEntity itemEntity, EntityHandle playerEntity, AliveEntity aliveEntity)
	{
		EWorldObjectType worldType = itemEntity.data.worldType;
		PreciseCollisionAttribute entityFromCollider = CollisionManager.GetEntityFromCollider(collisionResult.collider);
		if (IsHitValid(itemEntity, worldType))
		{
			ConfigObject element = SkillConfigManager.GetElement(AzurWorld.popperPartyMgr.TryGetElementIDByType((int)worldType));
			if (!(element == null))
			{
				PartyStateElement partyStateElement = ElementRuntimeTypeMap.ParseToElement(element) as PartyStateElement;
				partyStateElement.Parse(element, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
				partyStateElement.SetExecutor(entityFromCollider.entityHandle, playerEntity);
				partyStateElement.SetAttackerCacheInfo(collisionResult.point, collisionResult.normal);
				aliveEntity.Execute(partyStateElement);
			}
		}
		else
		{
			if (worldType != EWorldObjectType.PopperPartyBow)
			{
				return;
			}
			PopperPartyProperty popperPartyProperty = itemEntity.worldData.popperPartyProperty;
			if (popperPartyProperty != null && !popperPartyProperty.InBowCd)
			{
				ConfigObject element2 = SkillConfigManager.GetElement(AzurWorld.popperPartyMgr.TryGetElementIDByType((int)worldType));
				if (!(element2 == null) && ClassManager.Get(ElementRuntimeTypeMap.GetElementRuntimeType(element2.type)) is PartyStateElement partyStateElement2)
				{
					popperPartyProperty.SetBowCdState(value: true);
					partyStateElement2.Parse(element2, SkillSourceStruct.s_default, CustomBattleVerifyInfo.s_null);
					partyStateElement2.SetExecutor(entityFromCollider.entityHandle, playerEntity);
					partyStateElement2.SetAttackerCacheInfo(collisionResult.point, collisionResult.normal);
					aliveEntity.Execute(partyStateElement2);
				}
			}
		}
	}

	private bool IsHitValid(WorldItemEntity itemEntity, EWorldObjectType itemType)
	{
		switch (itemType)
		{
		case EWorldObjectType.PopperPartyRotatingFan:
		case EWorldObjectType.PopperPartyRotHarmmer:
			return true;
		case EWorldObjectType.PopperPartySpringPunch:
			if (itemEntity.worldData.popperPartyProperty.isPlayingPunch)
			{
				return true;
			}
			break;
		}
		return false;
	}

	private void OnTriggerEnter(EntityHandle obj)
	{
		TryTransferBomb(isStay: true, obj);
		WorldEntity entity = obj.GetEntity<WorldEntity>();
	}

	public void OnOtherPlayerCreate(EntityHandle handle)
	{
		if (m_Mgr.IsInPopperPary() && handle != null && handle.IsValid() && !OnCheckPlayerDead(handle))
		{
			InvokeManager.Call((int a) =>
			{
				PlayOtherBornEffect(handle);
			}, 0, 5);
			RegColliderDetector(handle);
		}
	}

	private void PlayOtherBornEffect(EntityHandle handle)
	{
		MediaPackUtility.MediaPackPlay("22_0002", handle, 3f, EEffectBindType.Local, "", Vector3.zero);
	}

	private bool OnCheckPlayerDead(EntityHandle handle)
	{
		uint num = (uint)DataUtil.GetUuid2PlayerId(((handle?.GetEntity<HeroEntity>())?.data?.UUID).GetValueOrDefault());
		bool flag = false;
		foreach (KeyValuePair<uint, bool> item in m_WaiPlayerCreateDict)
		{
			if (item.Key == num)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		EnterObserveState(num, m_WaiPlayerCreateDict.get_Item(num));
		m_WaiPlayerCreateDict.Remove(num);
		return true;
	}

	public void EnterObserveState(uint playerId, bool isInitState)
	{
		EntityHandle entityHandle = null;
		if (playerId == NetManager.PlayerID)
		{
			entityHandle = EntityManager.ControllingHeroEntity;
		}
		else
		{
			foreach (EntityHandle aliveHero in EntityManager.GetAliveHeros())
			{
				if (m_Mgr.GetPlayerUUID(aliveHero) == playerId)
				{
					entityHandle = aliveHero;
					break;
				}
			}
		}
		AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			if (isInitState)
			{
				AzurWorld.popperPartyMgr.OnDeadStateEnd(entityHandle);
			}
			else
			{
				aliveEntity.state.ForceChangeState(EFsmStateType.PopperPartyDeadState);
			}
		}
		else
		{
			m_WaiPlayerCreateDict.set_Item(playerId, isInitState);
		}
	}

	public void OnHaveBombPlayerChangeClear()
	{
		m_ReqTransferFlag = false;
	}

	private void RegColliderDetector(EntityHandle entityHandle)
	{
		AliveEntity entity = entityHandle.GetEntity<AliveEntity>();
		if (entity.GetSystem<AliveColliderTriggerSystem>() == null)
		{
			entity.AddSystem(ClassManager.Get<AliveColliderTriggerSystem>());
		}
		AddColliderTriggerArgs addColliderTriggerArgs = ClassManager.Get<AddColliderTriggerArgs>();
		ColliderTriggerAction data = new ColliderTriggerAction
		{
			action = OnCollisionProbeEnter,
			triggerType = EColliderTriggerType.Enter,
			collisionMask = ECollisionMask.Hero
		};
		addColliderTriggerArgs.data = data;
		CapsuleCollider componentInChildren = entity.transform.gameObject.GetComponentInChildren<CapsuleCollider>();
		VirtualTriggerParam param = (addColliderTriggerArgs.param = new VirtualTriggerParam
		{
			colliderType = EColliderType.Capsule,
			center = componentInChildren.center,
			radius = componentInChildren.radius,
			height = componentInChildren.height
		});
		entity.Transmit(ETransmitType.AddColliderTrigger, addColliderTriggerArgs);
		addColliderTriggerArgs = ClassManager.Get<AddColliderTriggerArgs>();
		ColliderTriggerAction data2 = new ColliderTriggerAction
		{
			action = OnCollisionProbeExit,
			triggerType = EColliderTriggerType.Exit,
			collisionMask = ECollisionMask.Hero
		};
		addColliderTriggerArgs.data = data2;
		addColliderTriggerArgs.param = param;
		entity.Transmit(ETransmitType.AddColliderTrigger, addColliderTriggerArgs);
		addColliderTriggerArgs = ClassManager.Get<AddColliderTriggerArgs>();
		ColliderTriggerAction data3 = new ColliderTriggerAction
		{
			action = OnCollisionProbeStay,
			triggerType = EColliderTriggerType.Stay,
			collisionMask = ECollisionMask.Hero
		};
		addColliderTriggerArgs.data = data3;
		addColliderTriggerArgs.param = param;
		entity.Transmit(ETransmitType.AddColliderTrigger, addColliderTriggerArgs);
	}

	private void OnCollisionProbeStay(ICollisionProbe obj)
	{
		if (obj is IEntityCollisionProbe entityCollisionProbe)
		{
			TryTransferBomb(isStay: true, entityCollisionProbe.entityHandle);
		}
	}

	private void OnCollisionProbeExit(ICollisionProbe obj)
	{
		if (obj is IEntityCollisionProbe { entityHandle: { } entityHandle })
		{
			entityHandle.GetEntity<HeroEntity>();
		}
	}

	private void OnCollisionProbeEnter(ICollisionProbe obj)
	{
		if (obj is IEntityCollisionProbe entityCollisionProbe)
		{
			TryTransferBomb(isStay: false, entityCollisionProbe.entityHandle);
		}
	}

	private void TryTransferBomb(bool isStay, EntityHandle entityHandle)
	{
		HeroEntity heroEntity = entityHandle?.GetEntity<HeroEntity>();
		uint playerUUID = m_Mgr.GetPlayerUUID(entityHandle);
		if (heroEntity != null)
		{
			RealTransfer(heroEntity, playerUUID);
		}
	}

	private void RealTransfer(HeroEntity heroEntity, uint id)
	{
		if (m_Mgr.IsSelfHaveBomb())
		{
			double nowMillisecond = TimeUtility.NowMillisecond;
			long bombCanTransferTime = m_Mgr.GetBombCanTransferTime();
			if (!(nowMillisecond <= (double)bombCanTransferTime) && !m_ReqTransferFlag && m_Mgr.CanPlayerBeTransfer(id))
			{
				m_ReqTransferFlag = true;
				PopperPartyTransferBompReq popperPartyTransferBompReq = ProtoFactory.Get<PopperPartyTransferBompReq>();
				popperPartyTransferBompReq.playerId = id;
				NetManager.SendMessage(CSProtoIDType.CSProtoPopperPartyTransferBomp, popperPartyTransferBompReq, OnTransferRet);
			}
		}
	}

	private void OnTransferRet(int errorcode, object msgdata)
	{
		m_ReqTransferFlag = false;
		if (errorcode != 0)
		{
			MJLog.LogError("[PopperParty]OnTransferFail[{0}]", errorcode, ELogModule.PopperParty);
		}
	}

	public void OnQuit()
	{
		if (m_MainControl != null && m_MainControl.IsValid())
		{
			CharacterMovement characterMovement = m_MainControl.GetEntity<AliveEntity>()?.characterMovement;
			if (!(null == characterMovement))
			{
				characterMovement.BeforeFilterCollided = (Action<EntityHandle>)Delegate.Remove(characterMovement.BeforeFilterCollided, new Action<EntityHandle>(OnTriggerEnter));
				characterMovement.Collided -= OnItemTrigger;
			}
		}
	}

	public void OnStart()
	{
		m_WaiPlayerCreateDict.Clear();
		m_ReqTransferFlag = false;
		m_MainControlCapsule = null;
	}

	public void Init(PopperPartyMgr mgr)
	{
		m_Mgr = mgr;
	}

	public void Dispose()
	{
		OnQuit();
	}
}
