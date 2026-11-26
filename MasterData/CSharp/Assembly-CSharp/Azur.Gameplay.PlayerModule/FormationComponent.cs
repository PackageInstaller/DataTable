using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Gameplay.Utility;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class FormationComponent : MyPlayerComponent
{
	private struct CutWorldLoadPlayerTraceRecord
	{
		public string step;

		public string detail;

		public int startFrame;

		public int endFrame;

		public long costMs;
	}

	private readonly List<CutWorldLoadPlayerTraceRecord> m_CutWorldLoadPlayerTraceRecords = new List<CutWorldLoadPlayerTraceRecord>();

	private readonly Stopwatch m_CutWorldLoadPlayerWatch = new Stopwatch();

	private int m_CutWorldLoadPlayerLastFrame;

	private long m_CutWorldLoadPlayerLastMs;

	private bool m_IsCutWorldLoadPlayerTracing;

	private bool m_HasMainControlPosOverride;

	private bool m_PreserveUnchangedMainControlPos;

	private Vector3 m_MainControlPosOverride;

	private Quaternion m_MainControlRotOverride;

	protected override void OnCreate()
	{
		base.OnCreate();
		m_PlayerData.formationSwitchCD = 0.0;
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnFormationHeroDataRefresh, OnFormationHeroDataRefresh);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnFormationVisible, OnFormationVisible);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnLoadFormation, OnLoadFormation);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.OnClearFormation, OnClearFormation);
	}

	protected override void OnDispose()
	{
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnFormationHeroDataRefresh, OnFormationHeroDataRefresh);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnFormationVisible, OnFormationVisible);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnLoadFormation, OnLoadFormation);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.OnClearFormation, OnClearFormation);
		ClearMainControlPosOverride();
		base.OnDispose();
	}

	protected override void OnWorldDispose()
	{
		ClearFormation();
		base.OnWorldDispose();
	}

	private void OnClearFormation(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		ClearMainControlPosOverride();
		ClearFormation();
	}

	private void OnLoadFormation(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		Action callback = vars.GetObject(0) as Action;
		bool isSyncLoadFormation = vars.GetBool(2);
		m_HasMainControlPosOverride = vars.GetBool(3);
		if (m_HasMainControlPosOverride)
		{
			m_MainControlPosOverride = vars.GetV3(4);
			m_MainControlRotOverride = vars.GetQuaternion(5);
		}
		bool skipResetResonance = vars.GetBool(6);
		m_PreserveUnchangedMainControlPos = vars.GetBool(7);
		LoadFormation(callback, isSyncLoadFormation, skipResetResonance);
	}

	private void OnFormationVisible(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		bool formationVisible = vars.GetBool(0);
		SetFormationVisible(formationVisible);
	}

	private void OnFormationHeroDataRefresh(long playerid, EPlayerInternalEvent prop, VarList vars)
	{
		Dictionary<int, HeroCreateData> dictionary = vars.GetObject(0) as Dictionary<int, HeroCreateData>;
		bool isForce = vars.GetBool(1);
		if (dictionary == null)
		{
			return;
		}
		Dictionary<int, FormationHero> formationHeroes = m_PlayerData.formationHeroes;
		if (formationHeroes == null)
		{
			return;
		}
		foreach (KeyValuePair<int, FormationHero> item in formationHeroes)
		{
			int key = item.Key;
			FormationHero value = item.Value;
			if (dictionary.TryGetValue(key, out var value2))
			{
				RefreshFormationHero(key, value2, isForce);
				continue;
			}
			value.disable = false;
			value.createData.OnReset();
			value.Clear();
		}
	}

	private void SetFormationVisible(bool isShow)
	{
		foreach (FormationHero value in m_PlayerData.formationHeroes.Values)
		{
			PlayerUnitHelper.SetPetEntityVisible(value.index, isShow);
			PlayerUnitHelper.SetHeroEntityVisible(value.index, isShow);
		}
	}

	private void ClearFormation()
	{
		foreach (FormationHero value in m_PlayerData.formationHeroes.Values)
		{
			value.Clear();
		}
	}

	private void RefreshFormationHero(int index, HeroCreateData heroData, bool isForce = false)
	{
		FormationHero formationHero = m_PlayerData.GetFormationHero(index);
		if (formationHero == null)
		{
			return;
		}
		bool flag = false;
		bool flag2 = false;
		if (formationHero.createData == null)
		{
			flag = true;
			flag2 = true;
			formationHero.disable = false;
		}
		else
		{
			bool flag3 = heroData.heroGuid != formationHero.createData.heroGuid || heroData.heroConfigId != formationHero.createData.heroConfigId;
			if (isForce | flag3)
			{
				flag = true;
			}
			if (isForce || heroData.petGuid != formationHero.createData.petGuid || heroData.petConfigId != formationHero.createData.petConfigId)
			{
				flag2 = true;
			}
			if (flag3)
			{
				formationHero.disable = false;
			}
		}
		formationHero.SetCreateData(heroData);
		if (flag)
		{
			formationHero.ClearPetEntity();
			formationHero.ClearHeroEntity();
		}
		if (flag2)
		{
			formationHero.ClearPetEntity();
		}
	}

	private void SetMainControl(Action callback = null)
	{
		int switchTargetHeroEntityId = m_PlayerData.GetSwitchTargetHeroEntityId();
		AddCutWorldLoadPlayerTrace("SetMainControlBegin", $"next:{switchTargetHeroEntityId}");
		if (m_PreserveUnchangedMainControlPos && switchTargetHeroEntityId != 0 && m_PlayerData.mainControlEntityId == switchTargetHeroEntityId)
		{
			ClearMainControlPosOverride();
		}
		m_PreserveUnchangedMainControlPos = false;
		if (m_HasMainControlPosOverride)
		{
			AliveEntity aliveEntity = EntityManager.GetAliveEntity(switchTargetHeroEntityId)?.GetEntity<AliveEntity>();
			if (aliveEntity != null)
			{
				aliveEntity.SetPosition(m_MainControlPosOverride, forceMovement: true);
				aliveEntity.SetRotation(m_MainControlRotOverride);
			}
		}
		m_PlayerData.mainControlEntityId = switchTargetHeroEntityId;
		AddCutWorldLoadPlayerTrace("SetMainControlEnd", $"current:{m_PlayerData.mainControlEntityId}");
		if (m_HasMainControlPosOverride)
		{
			AzurWorld.positionMgr.Set(EPosLedgerSource.SwitchControl, m_MainControlPosOverride, m_MainControlRotOverride);
			AzurWorld.positionMgr.Set(EPosLedgerSource.LiveControlling, m_MainControlPosOverride, m_MainControlRotOverride);
			ClearMainControlPosOverride();
		}
		DriveManager.DispatchDrive(EExternalDrive.CreateTeamEnd, null);
		callback?.Invoke();
	}

	private void ClearMainControlPosOverride()
	{
		m_HasMainControlPosOverride = false;
		m_MainControlPosOverride = Vector3.zero;
		m_MainControlRotOverride = Quaternion.identity;
	}

	private void LoadFormation(Action _callback = null, bool isSyncLoadFormation = false, bool skipResetResonance = false)
	{
		BeginCutWorldLoadPlayerTrace($"syncLoad:{isSyncLoadFormation} mainControlIndex:{m_PlayerData.formationMainControlIndex} mainControlType:{m_PlayerData.mainControlType}");
		bool isOpenSyncLoadFormation = false;
		bool old_OPEN_ENTITY_FRAMES_LOAD = false;
		if ((!Macro.isForceSyncLoadAsset & isSyncLoadFormation) && GameFlow.CurRunningFlow != EFlowType.CutWorld)
		{
			Macro.forceSyncLoadAssetMask = ACF.SetFlag(Macro.forceSyncLoadAssetMask, 2);
			old_OPEN_ENTITY_FRAMES_LOAD = Macro.OPEN_ENTITY_FRAMES_LOAD;
			Macro.OPEN_ENTITY_FRAMES_LOAD = false;
			Macro.isLoadingSceneBlockFrames = true;
			isOpenSyncLoadFormation = true;
		}
		Action callback = () =>
		{
			AddCutWorldLoadPlayerTrace("LoadFormationCallback", $"mainControl:{m_PlayerData.mainControlEntityId}");
			if (isOpenSyncLoadFormation)
			{
				Macro.forceSyncLoadAssetMask = ACF.ClearFlag(Macro.forceSyncLoadAssetMask, 2);
				Macro.OPEN_ENTITY_FRAMES_LOAD = old_OPEN_ENTITY_FRAMES_LOAD;
				Macro.isLoadingSceneBlockFrames = false;
			}
			if (!skipResetResonance)
			{
				CommonBoolEventArgs e = ClassManager.Get<CommonBoolEventArgs>();
				e.boolArg = true;
				EL2CType type = EL2CType.ResetResonanceRecord;
				m_PlayerData.playerEntity.entity.DispatchEventL2C(type, e);
				ClassManager.Free(e);
			}
			LogCutWorldLoadPlayerTraceSummary();
			_callback?.Invoke();
		};
		bool flag = CheckFormationReady(callback);
		AddCutWorldLoadPlayerTrace("CheckFormationReadyInitial", $"success:{flag}");
		if (flag)
		{
			return;
		}
		m_PlayerData.heroDataIds.Clear();
		bool flag2 = false;
		int formationMainControlIndex = m_PlayerData.formationMainControlIndex;
		bool isAlreadyCheck = false;
		foreach (FormationHero value in m_PlayerData.formationHeroes.Values)
		{
			m_PlayerData.heroDataIds.Add(new PlayerFormationDatas
			{
				heroGuid = value.createData.heroGuid,
				petGuid = value.createData.petGuid,
				petConfigId = (uint)value.createData.petConfigId
			});
			bool flag3 = value.index == formationMainControlIndex;
			if (!flag2 | flag3)
			{
				CreateFormationEntity(value, OnCreateFormationEntityComplete);
			}
		}
		void OnCreateFormationEntityComplete()
		{
			if (!isAlreadyCheck)
			{
				bool flag4 = CheckFormationReady(callback);
				AddCutWorldLoadPlayerTrace("CheckFormationReadyAfterCreate", $"success:{flag4}");
				if (flag4)
				{
					isAlreadyCheck = true;
				}
			}
		}
	}

	private void CreateFormationEntity(FormationHero formationHero, Action callback = null)
	{
		AddCutWorldLoadPlayerTrace("CreateFormationEntity", $"index:{formationHero.index} heroStatus:{formationHero.heroEntityCreateStatus} petStatus:{formationHero.petEntityCreateStatus} heroId:{formationHero.heroEntityId} petId:{formationHero.petEntityId}");
		if (formationHero.heroEntityCreateStatus == EntityCreateStatus.Completed && formationHero.petEntityCreateStatus == EntityCreateStatus.Completed)
		{
			AddCutWorldLoadPlayerTrace("CreateFormationEntitySkip", $"index:{formationHero.index}");
			callback?.Invoke();
		}
		else if (formationHero.heroEntityCreateStatus == EntityCreateStatus.Completed)
		{
			AddCutWorldLoadPlayerTrace("CreatePetAfterHeroReady", $"index:{formationHero.index} heroId:{formationHero.heroEntityId}");
			CreatePetEntity(formationHero.heroEntityId);
		}
		else if (formationHero.heroEntityCreateStatus == EntityCreateStatus.Waiting)
		{
			formationHero.heroEntityCreateStatus = EntityCreateStatus.Generating;
			HeroCreateData createData = formationHero.createData;
			AddCutWorldLoadPlayerTrace("HeroCreateStart", $"index:{formationHero.index} heroGuid:{createData.heroGuid} heroConfig:{createData.heroConfigId}");
			formationHero.heroEntityId = HeroHelper.CreateHeroEntity(createData, OnHeroEntityCreated);
			if (formationHero.heroEntityId != 0)
			{
				AzurWorld.positionMgr.OnEntityCreateSeed(formationHero.heroEntityId, createData.position, createData.rotation);
			}
		}
		void CreatePetEntity(int heroEntityId)
		{
			if (formationHero.petEntityCreateStatus == EntityCreateStatus.Waiting)
			{
				formationHero.petEntityCreateStatus = EntityCreateStatus.Generating;
				EntityManager.CreatePetData data = default;
				if (formationHero.createData.petGuid != 0L)
				{
					data = PlayerHelper.GetPetCreateDataByGuid(formationHero.createData.petGuid, formationHero.createData.position, formationHero.createData.rotation);
				}
				else if (formationHero.createData.petConfigId != 0)
				{
					data = PlayerHelper.GetPetCreateDataByConfigId(formationHero.createData.petConfigId, formationHero.createData.position, formationHero.createData.rotation);
					data.heroId = formationHero.createData.heroConfigId;
				}
				data.playerUid = m_PlayerData.playerId;
				data.heroEntityId = heroEntityId;
				AddCutWorldLoadPlayerTrace("PetCreateStart", $"index:{formationHero.index} petGuid:{formationHero.createData.petGuid} petConfig:{formationHero.createData.petConfigId}");
				formationHero.petEntityId = PetHelper.CreatePetEntity(data, OnPetEntityCreated);
			}
		}
		void OnHeroEntityCreated(EntityHandle heroEntity)
		{
			AddCutWorldLoadPlayerTrace("HeroCreateEnd", $"index:{formationHero.index} entityId:{heroEntity.entity.data.entityId}");
			OnHeroEntityCreate(heroEntity, formationHero, callback);
			AzurWorld.positionMgr.OnEntityReady(heroEntity.entity.data.entityId, EPosLedgerSource.SwitchControl | EPosLedgerSource.LiveControlling, (PositionSnapshot snapshot) =>
			{
				AliveEntity entity = heroEntity.GetEntity<AliveEntity>();
				if (entity != null)
				{
					entity.SetPosition(snapshot.position);
					entity.SetRotation(snapshot.rotation);
				}
			});
			CreatePetEntity(heroEntity.entity.data.entityId);
		}
		void OnPetEntityCreated(EntityHandle petEntity)
		{
			AddCutWorldLoadPlayerTrace("PetCreateEnd", $"index:{formationHero.index} entityId:{petEntity.entity.data.entityId}");
			OnPetEntityCreate(petEntity, formationHero, callback);
		}
	}

	private void WearPet(FormationHero formationHero)
	{
		if (formationHero.heroEntityCreateStatus != EntityCreateStatus.Completed || formationHero.petEntityCreateStatus != EntityCreateStatus.Completed)
		{
			return;
		}
		if (formationHero.heroEntityId != 0)
		{
			HeroEntity heroEntity = EntityManager.GetEntity(formationHero.heroEntityId)?.entity as HeroEntity;
			if (formationHero.petEntityId != 0)
			{
				EntityHandle entity = EntityManager.GetEntity(formationHero.petEntityId);
				heroEntity?.AddPet(entity);
				using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
				transmitTriggerParams.UUID = (entity?.GetEntity<PetEntity>()?.data.UUID).GetValueOrDefault();
				SmartTriggerManager.Trigger(ETriggerType.EnterTeam, transmitTriggerParams);
			}
		}
		_ = m_PlayerData.GetHeroEntity(formationHero.index)?.entity.data.transform.position;
	}

	private void OnHeroEntityCreate(EntityHandle entityHandle, FormationHero formationHero, Action callback)
	{
		HeroEntity heroEntity = entityHandle.entity as HeroEntity;
		formationHero.heroEntityId = heroEntity.data.entityId;
		AzurWorld.Instance.SetEntityAttachToNode(entityHandle, "[Node-Player]");
		m_PlayerData.playerEntity.GetEntity<PlayerEntity>().AddChild(entityHandle);
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.HeroAddPlayer, VarList.Get() < heroEntity.data.entityId);
		if (AzurWorld.playerMgr.IsActivityNameHudEnabled && formationHero.index == m_PlayerData.formationMainControlIndex)
		{
			TransmitNameHud(entityHandle, m_PlayerData.baseInfoData.playerName, enableActivityHud: true);
		}
		using TransmitTriggerParams transmitTriggerParams = ClassManager.Get<TransmitTriggerParams>();
		transmitTriggerParams.UUID = heroEntity.data.UUID;
		SmartTriggerManager.Trigger(ETriggerType.EnterTeam, transmitTriggerParams);
		formationHero.heroEntityCreateStatus = EntityCreateStatus.Completed;
		heroEntity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		heroEntity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
		heroEntity.state.ForceChangeState(EFsmStateType.Leave);
		formationHero.heroSwitchStatus = EFormationHeroSwitchStatus.Absent;
		LuaShitManager.GetTable("L_PlayerManager").DoAction("createCsEntityEnd", heroEntity.data.entityId, 1);
		WearPet(formationHero);
		callback?.Invoke();
	}

	public void TransmitNameHud(EntityHandle entityHandle, string playerName, bool enableActivityHud = false)
	{
		if (entityHandle != null && entityHandle.IsValid() && !string.IsNullOrEmpty(playerName))
		{
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue("playerName", playerName);
			commonArgs.SetValue("enableActivityHud", enableActivityHud);
			commonArgs.SetValue("isSelfHud", value: true);
			entityHandle.GetEntity<HeroEntity>().Transmit(ETransmitType.OtherPlayerHud, commonArgs);
			commonArgs.Free();
		}
	}

	private void OnPetEntityCreate(EntityHandle petEntityHandle, FormationHero formationHero, Action callback)
	{
		PetEntity petEntity = petEntityHandle.entity as PetEntity;
		formationHero.petEntityId = petEntity.data.entityId;
		AzurWorld.Instance.SetEntityAttachToNode(petEntityHandle, "[World-PlayerPetNode]");
		AzurWorld.playerMgr.Dispatch(EPlayerEvent.ERefreshPetCreateEvent, VarList.Get() < m_PlayerData.playerId < formationHero.createData.heroGuid < formationHero.createData.petGuid);
		formationHero.petEntityCreateStatus = EntityCreateStatus.Completed;
		petEntity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.DisableRemoteSync, EEffectHiddenType.None);
		petEntity.data.SetIsStay(isStay: false);
		petEntity.SetActiveByPos(active: false, dontSync: true);
		petEntity.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.DisableRemoteSync, EEffectHiddenType.None);
		formationHero.petSwitchStatus = EFormationHeroSwitchStatus.Absent;
		WearPet(formationHero);
		HeroEntity heroEntity = EntityManager.GetHero(formationHero.heroEntityId)?.GetEntity<HeroEntity>();
		bool flag = m_PlayerData.playerEntity?.GetEntity<PlayerEntity>()?.data.petIsShow ?? true;
		if (heroEntity != null && formationHero.index == m_PlayerData.formationMainControlIndex)
		{
			heroEntity.data.hidePet = !flag;
		}
		if (heroEntity != null && heroEntity.data.hidePet == flag && formationHero.index == m_PlayerData.formationMainControlIndex)
		{
			petEntity.Transmit(ETransmitType.PetHideShowClick, null);
		}
		LuaShitManager.GetTable("L_PlayerManager").DoAction("createCsEntityEnd", petEntity.data.entityId, 2);
		callback?.Invoke();
	}

	private bool CheckFormationReady(Action callback)
	{
		bool flag = false;
		int formationMainControlIndex = m_PlayerData.formationMainControlIndex;
		foreach (FormationHero value in m_PlayerData.formationHeroes.Values)
		{
			if (flag)
			{
				if (formationMainControlIndex == value.index && value.heroEntityCreateStatus == EntityCreateStatus.Completed && value.petEntityCreateStatus == EntityCreateStatus.Completed)
				{
					break;
				}
			}
			else if (value.heroEntityCreateStatus != EntityCreateStatus.Completed || value.petEntityCreateStatus != EntityCreateStatus.Completed)
			{
				AddCutWorldLoadPlayerTrace("CheckFormationReadyPending", $"index:{value.index} heroStatus:{value.heroEntityCreateStatus} petStatus:{value.petEntityCreateStatus}");
				return false;
			}
		}
		AddCutWorldLoadPlayerTrace("CheckFormationReadyComplete", $"mainControlIndex:{formationMainControlIndex}");
		OnFormationReady(callback);
		return true;
	}

	private void OnFormationReady(Action callback)
	{
		AddCutWorldLoadPlayerTrace("OnFormationReady", $"mainControlType:{m_PlayerData.mainControlType}");
		InitSwitchStatus();
		AddCutWorldLoadPlayerTrace("InitSwitchStatusEnd", $"mainControl:{m_PlayerData.mainControlEntityId}");
		if (m_PlayerData.mainControlType == EPlayerMainControlType.Formation)
		{
			SetMainControl(callback);
			return;
		}
		ClearMainControlPosOverride();
		callback?.Invoke();
	}

	private void InitSwitchStatus()
	{
		int switchTargetHeroEntityId = m_PlayerData.GetSwitchTargetHeroEntityId();
		foreach (KeyValuePair<int, FormationHero> formationHero in m_PlayerData.formationHeroes)
		{
			int key = formationHero.Key;
			FormationHero value = formationHero.Value;
			if (switchTargetHeroEntityId == value.heroEntityId)
			{
				if (value.heroSwitchStatus == EFormationHeroSwitchStatus.Absent)
				{
					SetHeroPresent(value, key);
					SetPetPresent(value, key);
				}
				if (value.petSwitchStatus == EFormationHeroSwitchStatus.Absent)
				{
					SetPetPresent(value, key);
				}
			}
			else
			{
				if (value.heroSwitchStatus == EFormationHeroSwitchStatus.Present)
				{
					SetHeroAbsent(value, key);
					SetPetAbsent(value, key);
				}
				if (value.petSwitchStatus == EFormationHeroSwitchStatus.Present)
				{
					SetPetAbsent(value, key);
				}
			}
		}
	}

	private void SetHeroPresent(FormationHero formationHero, int index)
	{
		EntityHandle heroEntity = formationHero.GetHeroEntity();
		if (heroEntity != null)
		{
			HeroEntity entity = heroEntity.GetEntity<HeroEntity>();
			entity.SetObjActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.SetColliderActive(active: true, EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.avatarBehaviour.renderBev.CancelFade(ERenderLayer.RenderSystem);
			entity.avatarBehaviour.renderBev.ApplyFade(1f, ERenderLayer.FormationComponent);
			if (entity.data.aliveState == EEntityAliveState.OverHurt)
			{
				entity.aliveStateNetwork.EnterOverHurt(force: true);
				EventAdapter<EWorldEvent>.instance.DispatchEvent(EWorldEvent.EntityAliveStateChange, VarList.Get() < entity.data.UUID < 1);
			}
			entity.state.ForceChangeState((entity.data.aliveState == EEntityAliveState.OverHurt) ? EFsmStateType.OverHurt : EFsmStateType.Idle);
			formationHero.heroSwitchStatus = EFormationHeroSwitchStatus.Present;
		}
	}

	private void SetHeroAbsent(FormationHero formationHero, int index)
	{
		EntityHandle heroEntity = formationHero.GetHeroEntity();
		if (heroEntity != null)
		{
			HeroEntity entity = heroEntity.GetEntity<HeroEntity>();
			entity.SetObjActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.SetColliderActive(active: false, EntityVisibleData.EEntityVisibleSourceType.Formation);
			entity.avatarBehaviour.renderBev.CancelFade(ERenderLayer.FormationComponent);
			entity.state.ForceChangeState(EFsmStateType.Leave);
			formationHero.heroSwitchStatus = EFormationHeroSwitchStatus.Absent;
		}
	}

	private void SetPetPresent(FormationHero formationHero, int index)
	{
		EntityHandle petEntity = formationHero.GetPetEntity();
		if (petEntity == null)
		{
			return;
		}
		PetEntity entity = petEntity.GetEntity<PetEntity>();
		HeroEntity heroEntity = entity.data.heroEntity?.GetEntity<HeroEntity>();
		if (!(m_PlayerData.playerEntity?.GetEntity<PlayerEntity>()?.data.petIsShow ?? true) || (heroEntity != null && heroEntity.data.hidePet) || MountUtil.IsRidingMountOfType(EMountType.Vehicle) || entity.CheckWaterToDisappear())
		{
			return;
		}
		EntityHandle petEntity2 = m_PlayerData.GetPetEntity(index);
		if (petEntity2 == null)
		{
			return;
		}
		HeroEntity entity2 = entity.data.heroEntity.GetEntity<HeroEntity>();
		Vector3 position = ((entity2.state.GetCurrentStateType() == EFsmStateType.Ride) ? entity2.data.mountPetEntity.entity.data.transform.position : entity2.data.transform.position);
		Vector3 direction = ((entity2.state.GetCurrentStateType() == EFsmStateType.Ride) ? (entity2.data.mountPetEntity.entity.data.transform.rotation * BattleConfigManager.Data.heroSwitchDirection) : (entity2.data.transform.rotation * BattleConfigManager.Data.heroSwitchDirection));
		using HeroSwitchBehaviorArgs heroSwitchBehaviorArgs = ClassManager.Get<HeroSwitchBehaviorArgs>();
		heroSwitchBehaviorArgs.nextHero = petEntity2.GetEntity<PetEntity>().data.heroEntity;
		heroSwitchBehaviorArgs.behaviorType = EFluentBehaviorType.SwitchEnter;
		heroSwitchBehaviorArgs.position = position;
		heroSwitchBehaviorArgs.direction = direction;
		heroSwitchBehaviorArgs.isSwitcHerohEnter = true;
		heroSwitchBehaviorArgs.isSvrSync = false;
		entity.Transmit(ETransmitType.FluentBehavior, heroSwitchBehaviorArgs);
		formationHero.petSwitchStatus = EFormationHeroSwitchStatus.Present;
	}

	private void SetPetAbsent(FormationHero formationHero, int index)
	{
		EntityHandle petEntity = formationHero.GetPetEntity();
		if (petEntity != null)
		{
			PetEntity entity = petEntity.GetEntity<PetEntity>();
			entity.Transmit(ETransmitType.ClearFluentBehavior, null);
			if (entity.data.controlProperty.CheckShowSourceType(EntityVisibleData.EEntityVisibleSourceType.PetEntitySelfControl))
			{
				entity.data.SetIsStay(isStay: false);
				entity.SetActiveByPos(active: false);
			}
			formationHero.petSwitchStatus = EFormationHeroSwitchStatus.Absent;
		}
	}

	private void BeginCutWorldLoadPlayerTrace(string detail)
	{
		if (Macro.isCutWorldTaskCostSummary)
		{
			m_CutWorldLoadPlayerTraceRecords.Clear();
			m_CutWorldLoadPlayerWatch.Restart();
			m_IsCutWorldLoadPlayerTracing = true;
			m_CutWorldLoadPlayerLastFrame = Time.frameCount;
			m_CutWorldLoadPlayerLastMs = 0L;
			AddCutWorldLoadPlayerTrace("LoadFormationStart", detail);
		}
	}

	private void AddCutWorldLoadPlayerTrace(string step, string detail)
	{
		if (Macro.isCutWorldTaskCostSummary && m_IsCutWorldLoadPlayerTracing)
		{
			int frameCount = Time.frameCount;
			long elapsedMilliseconds = m_CutWorldLoadPlayerWatch.ElapsedMilliseconds;
			m_CutWorldLoadPlayerTraceRecords.Add(new CutWorldLoadPlayerTraceRecord
			{
				step = step,
				detail = detail,
				startFrame = m_CutWorldLoadPlayerLastFrame,
				endFrame = frameCount,
				costMs = elapsedMilliseconds - m_CutWorldLoadPlayerLastMs
			});
			m_CutWorldLoadPlayerLastFrame = frameCount;
			m_CutWorldLoadPlayerLastMs = elapsedMilliseconds;
		}
	}

	private void LogCutWorldLoadPlayerTraceSummary()
	{
		if (!Macro.isCutWorldTaskCostSummary || m_CutWorldLoadPlayerTraceRecords.Count <= 0)
		{
			m_IsCutWorldLoadPlayerTracing = false;
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < m_CutWorldLoadPlayerTraceRecords.Count; i++)
		{
			CutWorldLoadPlayerTraceRecord cutWorldLoadPlayerTraceRecord = m_CutWorldLoadPlayerTraceRecords.get_Item(i);
			stringBuilder.AppendFormat("[{0}] {1} frame:{2}->{3} delta:{4} costMs:{5} detail:{6}", i, cutWorldLoadPlayerTraceRecord.step, cutWorldLoadPlayerTraceRecord.startFrame, cutWorldLoadPlayerTraceRecord.endFrame, cutWorldLoadPlayerTraceRecord.endFrame - cutWorldLoadPlayerTraceRecord.startFrame, cutWorldLoadPlayerTraceRecord.costMs, cutWorldLoadPlayerTraceRecord.detail);
			if (i < m_CutWorldLoadPlayerTraceRecords.Count - 1)
			{
				stringBuilder.Append('\n');
			}
		}
		m_CutWorldLoadPlayerTraceRecords.get_Item(0);
		m_CutWorldLoadPlayerTraceRecords.get_Item(m_CutWorldLoadPlayerTraceRecords.Count - 1);
		m_CutWorldLoadPlayerTraceRecords.Clear();
		m_IsCutWorldLoadPlayerTracing = false;
	}
}
