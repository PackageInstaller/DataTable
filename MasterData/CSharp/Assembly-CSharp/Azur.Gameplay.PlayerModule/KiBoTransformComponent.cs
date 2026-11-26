using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Gameplay.Utility;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class KiBoTransformComponent : MyPlayerComponent
{
	private int m_cameraIndex;

	private const string LOG_TAG = "[TransSkill]";

	private const int ROLLING_ARMADILLO_ENEMY_ID = 310056;

	private const int ROLLING_ARMADILLO_SKILL_ID = 31005650;

	private bool m_HasStoppedRollingArmadilloSkill;

	private PlayerManager m_PlayerMgr => AzurWorld.playerMgr;

	private EntityHandle kiBoEntity => m_PlayerData.kiBoTransformData.GetEntity();

	protected override void OnCreate()
	{
		base.OnCreate();
		ExternalManager.AddEvent(EExternalEventType.OnCastSkill, OnCastSkill);
		ExternalManager.AddEvent(EExternalEventType.OnStopSkill, OnStopSkill);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.SwitchOutKiboTransform, OnSwitchOutKiboTransform);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.SwitchToKiboTransform, OnSwitchToKiboTransform);
	}

	protected override void OnDispose()
	{
		if (m_cameraIndex > 0)
		{
			(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).ResetWorldCameraParams(m_cameraIndex);
			m_cameraIndex = -1;
		}
		CameraManager.isNeedShowFace = true;
		ExternalManager.RemoveEvent(EExternalEventType.OnCastSkill, OnCastSkill);
		ExternalManager.RemoveEvent(EExternalEventType.OnStopSkill, OnStopSkill);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.SwitchOutKiboTransform, OnSwitchOutKiboTransform);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.SwitchToKiboTransform, OnSwitchToKiboTransform);
		base.OnDispose();
	}

	protected override void OnWorldDispose()
	{
		if (m_cameraIndex > 0)
		{
			(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).ResetWorldCameraParams(m_cameraIndex);
			m_cameraIndex = -1;
		}
		CameraManager.isNeedShowFace = true;
		ClearTransformKiBo();
		base.OnWorldDispose();
	}

	private void ClearTransformKiBo()
	{
		m_PlayerData.kiBoTransformData.Clear();
	}

	private void OnSwitchToKiboTransform(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		vars.GetObject(0);
		vars.GetBool(1);
		bool flag = vars.GetBool(2);
		m_PlayerData.playerEntity.GetEntity<PlayerEntity>().SetControllingEntity(m_PlayerData.GetHeroEntity());
		AzurWorld.positionMgr.Invalidate(EPosLedgerSource.SwitchControl);
		bool isOpenSyncLoadFormation;
		bool old_OPEN_ENTITY_FRAMES_LOAD;
		if (TryGetSnapshotOrHeroEntity(out var snapshot))
		{
			CameraManager.isNeedShowFace = false;
			EntityManager.CreateControllableData data = new EntityManager.CreateControllableData
			{
				configID = m_PlayerData.kiBoTransformData.configId,
				lv = m_PlayerData.kiBoTransformData.level,
				position = snapshot.position,
				rotation = snapshot.rotation,
				campType = ECampType.Monster,
				defaultScene = EEntityScene.Battle,
				guid = m_PlayerData.kiBoTransformData.guid,
				useServerHpLogic = m_PlayerData.kiBoTransformData.useServerHpLogic
			};
			m_PlayerData.kiBoTransformData.entityCreateStatus = EntityCreateStatus.Generating;
			PlayTransformMonsterEffect();
			isOpenSyncLoadFormation = false;
			old_OPEN_ENTITY_FRAMES_LOAD = false;
			_ = Time.realtimeSinceStartup;
			if ((!Macro.isForceSyncLoadAsset & flag) && GameFlow.CurRunningFlow != EFlowType.CutWorld)
			{
				Macro.forceSyncLoadAssetMask = ACF.SetFlag(Macro.forceSyncLoadAssetMask, 2);
				old_OPEN_ENTITY_FRAMES_LOAD = Macro.OPEN_ENTITY_FRAMES_LOAD;
				Macro.OPEN_ENTITY_FRAMES_LOAD = false;
				Macro.isLoadingSceneBlockFrames = true;
				isOpenSyncLoadFormation = true;
			}
			m_PlayerData.kiBoTransformData.entityId = EntityManager.CreateControllableEntity(data, OnControllableEntityCreated);
			if (m_PlayerData.kiBoTransformData.entityId != 0)
			{
				AzurWorld.positionMgr.OnEntityCreateSeed(m_PlayerData.kiBoTransformData.entityId, data.position, data.rotation);
			}
		}
		void OnControllableEntityCreated(EntityHandle entityHandle)
		{
			if (isOpenSyncLoadFormation)
			{
				Macro.forceSyncLoadAssetMask = ACF.ClearFlag(Macro.forceSyncLoadAssetMask, 2);
				Macro.OPEN_ENTITY_FRAMES_LOAD = old_OPEN_ENTITY_FRAMES_LOAD;
				Macro.isLoadingSceneBlockFrames = false;
			}
			OnEntityCreated(entityHandle);
		}
	}

	private void OnEntityCreated(EntityHandle entityHandle)
	{
		m_PlayerData.kiBoTransformData.entityCreateStatus = EntityCreateStatus.Completed;
		ControllableEntity entity = entityHandle.entity as ControllableEntity;
		m_PlayerData.kiBoTransformData.entityId = entity.data.entityId;
		LuaShitManager.GetTable("L_PlayerManager").DoAction("createCsEntityEnd", entity.data.entityId, 4);
		AzurWorld.Instance.SetEntityAttachToNode(entityHandle, "[Node-Player]");
		m_PlayerData.playerEntity.GetEntity<PlayerEntity>().AddControllable(entityHandle);
		PlayerUnitHelper.SetPetEntityVisible(isShow: false);
		PlayerUnitHelper.SetHeroEntityVisible(isShow: false);
		m_PlayerData.mainControlEntityId = entity.data.entityId;
		AzurWorld.positionMgr.OnEntityReady(entity.data.entityId, EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling, (PositionSnapshot snapshot) =>
		{
			entity.SetPosition(snapshot.position);
			entity.SetRotation(snapshot.rotation);
		});
		m_PlayerMgr.Dispatch(EPlayerEvent.ETransformMonsterEvent, VarList.Get() < m_PlayerData.kiBoTransformData.configId);
		NewBigWorldCameraTacticsManager newBigWorldCameraTacticsManager = CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager;
		string petTransformCameraPath = entity.data.unitConfig.GetPetTransformCameraPath();
		List<float> monsterCameraDistance = entity.data.unitConfig.GetMonsterCameraDistance();
		if (monsterCameraDistance.Count == 2)
		{
			m_cameraIndex = newBigWorldCameraTacticsManager.ChangeWorldCameraParams(EWorldCameraType.PetTransform, petTransformCameraPath, 0, monsterCameraDistance.get_Item(0), monsterCameraDistance.get_Item(1));
		}
		else
		{
			m_cameraIndex = newBigWorldCameraTacticsManager.ChangeWorldCameraParams(EWorldCameraType.PetTransform, petTransformCameraPath, 0);
		}
	}

	private void TransformOutKiBo(Action callback = null, bool isForce = false)
	{
		EntityHandle preferredEntity = (isForce ? kiBoEntity : null);
		if (!TryGetSnapshotOrHeroEntity(out var snapshot, preferredEntity))
		{
			return;
		}
		int formationMainControlIndex = m_PlayerData.formationMainControlIndex;
		HeroEntity heroEntity = m_PlayerData.GetHeroEntity(formationMainControlIndex)?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			PlayerUnitHelper.SetPetEntityVisible(isShow: true);
			PlayerUnitHelper.SetHeroEntityVisible(isShow: true);
			CameraManager.isNeedShowFace = true;
			heroEntity.SafeSetPosition(snapshot.position);
			AzurWorld.positionMgr.Set(EPosLedgerSource.SwitchControl, snapshot.position, snapshot.rotation);
			AzurWorld.positionMgr.Set(EPosLedgerSource.LiveControlling, snapshot.position, snapshot.rotation);
			heroEntity.GetPlayer()?.GetEntity<PlayerEntity>()?.Transmit(ETransmitType.ResetPreInputCache, null);
			if (m_PlayerData.kiBoTransformData.entityId != 0)
			{
				AzurWorld.service.entity.RemoveSyncData(m_PlayerData.kiBoTransformData.guid);
				ClearTransformKiBo();
				PlayTransformMonsterEffect();
				m_PlayerMgr.Dispatch(EPlayerEvent.ETransformMonsterEvent, VarList.Get() < 0);
				(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).ResetWorldCameraParams(m_cameraIndex);
				m_cameraIndex = -1;
			}
		}
	}

	private void PlayTransformMonsterEffect()
	{
		Entity entity = EntityManager.GetAliveEntity(m_PlayerData.mainControlEntityId)?.entity;
		if (entity != null)
		{
			MediaPackUtility.MediaPackPlayOnPosition(KiBoTransformDefine.KIBO_TRANSFORM_EFFECT_NAME, 5f, entity.data.GetPosition(), Quaternion.identity);
		}
	}

	private bool TryGetSnapshotOrHeroEntity(out PositionSnapshot snapshot, EntityHandle preferredEntity = null)
	{
		if (AzurWorld.positionMgr.TryGet(EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling, out snapshot))
		{
			return true;
		}
		if (TryFillSnapshotFromEntity(preferredEntity, out snapshot) || TryFillSnapshotFromEntity(m_PlayerData.GetHeroEntity(), out snapshot))
		{
			return true;
		}
		return false;
	}

	private static bool TryFillSnapshotFromEntity(EntityHandle entityHandle, out PositionSnapshot snapshot)
	{
		snapshot = default;
		AliveEntity aliveEntity = entityHandle?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return false;
		}
		snapshot.position = aliveEntity.data.GetPosition();
		snapshot.rotation = aliveEntity.data.GetRotation();
		return true;
	}

	private void OnCastSkill(BaseEventArgs baseEventArgs)
	{
		if (baseEventArgs is CommonIntEventArgs { entityId: var entityId } e && entityId == kiBoEntity?.entity.data.entityId)
		{
			if (e.intArg == 31005650)
			{
				m_HasStoppedRollingArmadilloSkill = false;
			}
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnKiboTransferSkillStart);
		}
	}

	private void OnStopSkill(BaseEventArgs baseEventArgs)
	{
		if (baseEventArgs is CommonTwoIntEventArgs { entityId: var entityId } e && entityId == kiBoEntity?.entity.data.entityId)
		{
			if (m_PlayerData.kiBoTransformData.configId == 310056)
			{
				HandleRollingArmadilloStopSkill(e);
			}
			else
			{
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnKiboTransferSkillStop);
			}
		}
	}

	private void HandleRollingArmadilloStopSkill(CommonTwoIntEventArgs args)
	{
		if (args.int1Arg == 31005650 && !m_HasStoppedRollingArmadilloSkill)
		{
			m_HasStoppedRollingArmadilloSkill = true;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnKiboTransferSkillStop);
		}
	}

	private void OnSwitchOutKiboTransform(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		Action callback = vars.GetObject(0) as Action;
		bool isForce = vars.GetBool(1);
		TransformOutKiBo(callback, isForce);
	}
}
