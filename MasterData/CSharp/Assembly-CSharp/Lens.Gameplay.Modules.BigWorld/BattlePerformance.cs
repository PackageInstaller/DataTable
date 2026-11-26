using System;
using Gameplay.Modules.BigWorld.Core.Enum;
using Lens.Framework;
using Lens.Framework.Managers;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class BattlePerformance
{
	private ITimeline m_playableDirector;

	private EntityHandle m_item;

	private int m_tmpPauseInputCount;

	private bool m_used;

	public void Update()
	{
		if (m_item != null && m_item.IsValid() && m_used && m_item.GetEntity<AliveEntity>().data.skillSyncInfo.skillState == ESkillStateType.None)
		{
			EntityManager.RemoveEntityWithEntityId(m_item.GetEntity<AliveEntity>().data.entityId);
			m_item = null;
		}
	}

	public void PlayTimeline(string path, BattleFieldData fieldData, Action callBack)
	{
	}

	public void OnFinalKill(int entityId)
	{
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		if (entity == null || entity.data.aliveState != EEntityAliveState.Alive)
		{
			return;
		}
		AliveEntity entity2 = EntityManager.GetEntity(entityId).GetEntity<AliveEntity>();
		if (entity2 != null)
		{
			TmpPauseInput(pause: true);
			if (!(entity2.data is MonsterData { HasCorpseTimeOverride: not false }))
			{
				entity2.data.SetCorpseTime(entity2.data.unitConfig.corpseTime);
			}
			entity2.data.SetFinalKilled(finalKill: true);
			BattleManager.SetFinalKilled(finalKilled: true);
			NewCameraTacticsBase tactics = CameraManager.GetTactics();
			tactics?.AddOrGetCameraComponent<CameraShakeComponent>(tactics.cineMachineCamera).StopShake();
			MediaPackUtility.CustomMediaPackPlay(EntityManager.ControllingEntity, EMediaPackBattleEvent.FinalKill);
		}
	}

	public void CreateSpecialEffectsItem(EntityHandle owner, EntityHandle attach, int skillId = 48010601)
	{
		m_used = false;
		EntityManager.CreateItem(new EntityManager.CreateItemData
		{
			configID = 480106,
			position = Vector3.zero,
			rotation = Quaternion.identity,
			campType = ECampType.Monster,
			level = 1,
			networkState = EPlayerNetworkState.LocalControlled
		}, (EntityHandle entity) =>
		{
			AliveEntity entity2 = entity.GetEntity<AliveEntity>();
			if (entity2 != null && entity2.data != null)
			{
				entity2.data.SetOwner(owner);
				m_item = entity;
			}
		}, (ItemData itemdata) =>
		{
			itemdata.UUID = EntityManager.GetUUID(itemdata.entityId, 0, 0, FightObjType.FONone);
		});
	}

	public void DestorySpecialEffectsItem()
	{
		if (m_item != null)
		{
			EntityManager.RemoveEntityWithEntityId(m_item.GetEntity<AliveEntity>().data.entityId);
			m_item = null;
		}
	}

	public bool PlayFullScreenSpecialEffects(EntityHandle attach, int skillId = 48010601)
	{
		m_used = true;
		if (m_item != null)
		{
			AliveEntity entity = attach.GetEntity<AliveEntity>();
			AliveEntity aliveEntity = m_item?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				aliveEntity.data.SetPosition(entity.transform.position);
				aliveEntity.data.SetRotation(entity.transform.rotation);
				aliveEntity.data.SetCampType(entity.data.campType);
				using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
				skillTransmitArgs.skillId = skillId;
				skillTransmitArgs.isRotateToTarget = false;
				m_item?.GetEntity<AliveEntity>().Transmit(ETransmitType.SkillStart, skillTransmitArgs);
				return true;
			}
		}
		return false;
	}

	public void PlayFullScreenSpecialEffects(EntityHandle owner, EntityHandle attach, int skillId = 48010601)
	{
		AliveEntity entity = attach.GetEntity<AliveEntity>();
		EntityManager.CreateItem(new EntityManager.CreateItemData
		{
			configID = 480106,
			position = entity.transform.position,
			rotation = entity.transform.rotation,
			campType = entity.data.campType,
			level = 1,
			networkState = EPlayerNetworkState.LocalControlled
		}, (EntityHandle entityHandle) =>
		{
			AliveEntity entity2 = entityHandle.GetEntity<AliveEntity>();
			if (entity2 == null || entity2.data == null)
			{
				return;
			}
			entity2.data.SetOwner(owner);
			using SkillTransmitArgs skillTransmitArgs = ClassManager.Get<SkillTransmitArgs>();
			skillTransmitArgs.skillId = skillId;
			skillTransmitArgs.isRotateToTarget = false;
			entity2.Transmit(ETransmitType.SkillStart, skillTransmitArgs);
			m_item = entityHandle;
		}, (ItemData itemdata) =>
		{
			itemdata.UUID = EntityManager.GetUUID(itemdata.entityId, 0, 0, FightObjType.FONone);
		});
	}

	public void TmpPauseInput(bool pause)
	{
		if (pause)
		{
			m_tmpPauseInputCount++;
		}
		else
		{
			m_tmpPauseInputCount = Mathf.Max(0, --m_tmpPauseInputCount);
		}
		TmpPauseInputArgs tmpPauseInputArgs = ClassManager.Get<TmpPauseInputArgs>();
		tmpPauseInputArgs.pause = m_tmpPauseInputCount > 0;
		ExternalManager.DispatchEvent(EExternalEventType.TmpPauseInput, tmpPauseInputArgs);
		ClassManager.Free(tmpPauseInputArgs);
	}

	public void EndBattle()
	{
		if (m_playableDirector != null)
		{
			TimelineManager.Free(m_playableDirector);
			m_playableDirector = null;
		}
		CameraManager.RemoveTacticsWithType(ECameraType.StartBattle);
		BattleManager.SetFinalKilled(finalKilled: false);
		TmpPauseInput(pause: false);
	}
}
