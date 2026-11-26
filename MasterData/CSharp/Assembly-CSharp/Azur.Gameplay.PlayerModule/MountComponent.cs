using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.PlayableAnimator;
using Protocal.Cs;
using UnityEngine;

namespace Azur.Gameplay.PlayerModule;

public class MountComponent : MyPlayerComponent
{
	private MountEntityProvider m_EntityProvider;

	private RideStateMachine m_RideStateMachine;

	private ReplacedMountData m_replacedMountData;

	internal PlayerUnitMount mountData => m_PlayerData.mountData;

	internal MountManager mountMgr => AzurWorld.mountMgr;

	internal long playerId => m_PlayerData.playerId;

	private MountEntity mountEntity => GetMountEntity()?.GetEntity<MountEntity>();

	protected override void OnCreate()
	{
		base.OnCreate();
		m_RideStateMachine = new RideStateMachine(this);
		m_EntityProvider = new MountEntityProvider(m_PlayerData.mountData, () => m_PlayerData.GetFormationHero().heroEntityId, () => m_PlayerData.playerEntity.GetEntity<PlayerEntity>());
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.LeaveMount, OnLeaveMount);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.ReplaceLoadMount, OnReplaceLoadMount);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.RefreshMountStatus, OnRefreshMountStatus);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.PreLoadMount, OnPreLoadMount);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.RideMount, OnRideMount);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.RiderEntityCleared, OnRiderEntityCleared);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.HandleMountAfterSkillLeave, OnHandleMountAfterSkillLeave);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.RefreshMountForWearSkin, OnRefreshMountForWearSkin);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.ChangeRideState, OnChangeRideState);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.ResetRideState, OnResetRideState);
		m_PlayerUnit.AttachEvent(EPlayerInternalEvent.RollbackLeaveRideState, OnRollbackLeaveRideState);
	}

	protected override void OnDispose()
	{
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.LeaveMount, OnLeaveMount);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.ReplaceLoadMount, OnReplaceLoadMount);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.RefreshMountStatus, OnRefreshMountStatus);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.PreLoadMount, OnPreLoadMount);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.RideMount, OnRideMount);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.RiderEntityCleared, OnRiderEntityCleared);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.HandleMountAfterSkillLeave, OnHandleMountAfterSkillLeave);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.RefreshMountForWearSkin, OnRefreshMountForWearSkin);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.ChangeRideState, OnChangeRideState);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.ResetRideState, OnResetRideState);
		m_PlayerUnit.RemoveEvent(EPlayerInternalEvent.RollbackLeaveRideState, OnRollbackLeaveRideState);
		base.OnDispose();
	}

	protected override void OnWorldDispose()
	{
		LeaveMount(null, isForce: true);
		m_EntityProvider.ClearMountEntity();
		m_EntityProvider.ClearAllPreloadedMounts();
		mountData.Clear();
		m_RideStateMachine.Reset();
		base.OnWorldDispose();
	}

	private EntityHandle GetMountEntity()
	{
		if (mountData.mountEntityId != 0 && mountData.mountEntityCreateStatus == EntityCreateStatus.Completed)
		{
			EntityHandle entity = EntityManager.GetEntity(mountData.mountEntityId);
			if (entity != null && entity.IsValid())
			{
				return entity;
			}
		}
		return null;
	}

	internal void SetMountCdTime()
	{
		mountData.mountCdTime = (double)TimeManager.globalTime + MountDefine.MOUNT_CD_TIME;
		LuaShitManager.GetTable("L_MountStore").DoAction("call", "mountStore_mountReq");
	}

	public bool CheckCanMount()
	{
		if (m_RideStateMachine.CheckCanMount())
		{
			return !mountData.isSkillLeaveAniPlaying;
		}
		return false;
	}

	internal void TriggerPlayerEvent(EPlayerInternalEvent evt)
	{
		m_PlayerUnit.TriggerEvent(evt);
	}

	private void PreCreateMount(ulong equipGuid, EMountPreloadSlot slot = EMountPreloadSlot.Default, Action callback = null)
	{
		if (!MountUtil.CheckSlotCanPreload(slot) || equipGuid == 0L)
		{
			callback?.Invoke();
			return;
		}
		m_EntityProvider.PreloadMount(slot, equipGuid, (callback == null) ? null : ((Action<MountEntity>)((MountEntity _) =>
		{
			callback();
		})));
	}

	private bool CheckRideMountPreconditions(Action callback)
	{
		if (m_PlayerData.mainControlType != EPlayerMainControlType.Mount)
		{
			callback?.Invoke();
			m_RideStateMachine.Reset();
			return false;
		}
		if (AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity())
		{
			m_RideStateMachine.Reset();
			return false;
		}
		if (AzurWorld.PetCatchManagerMgr.IsRealTimePetCatchActive)
		{
			return false;
		}
		if (m_RideStateMachine.IsInAnim || mountData.isSkillLeaveAniPlaying)
		{
			return false;
		}
		bool flag = mountEntity != null && (mountEntity.data.UUID != mountData.mountGuid || mountEntity.data.configId != mountData.mountConfigId);
		if (((mountEntity?.data.rider)?.IsValid() ?? false) & flag)
		{
			ReplaceMount(mountData.mountGuid, callback, isForce: true);
			return false;
		}
		if (m_EntityProvider.IsPreloadedEntity(mountData.mountEntityId) & flag)
		{
			m_EntityProvider.ClearMountEntity();
		}
		return true;
	}

	private void RideMount(Action callback = null, bool isForceUp = false, bool recalcStatus = true)
	{
		if (!CheckRideMountPreconditions(callback))
		{
			return;
		}
		WorldMapPlayerMountStatusType rideMountStatus = mountMgr.GetRideMountStatus();
		bool flag = mountData.mountGuid != 0L && mountData.mountGuid == mountMgr.GetRideMountId() && rideMountStatus != WorldMapPlayerMountStatusType.WmpmstDefault && mountData.mountStatus == rideMountStatus;
		bool syncRiderPos = isForceUp;
		if (!TryPrepareRideContext(ref isForceUp, out var heroEntityId, out var position, out var rotation, out var controllingEntity, (recalcStatus || !flag) && !mountData.GetIsRidingMount()))
		{
			m_RideStateMachine.Reset();
			return;
		}
		syncRiderPos = isForceUp && !syncRiderPos;
		if (mountData.GetIsRidingMount())
		{
			m_PlayerUnit.TriggerEvent(EPlayerInternalEvent.OnRefreshMainHeroPetActive);
			SetMountMainControl();
			callback?.Invoke();
			return;
		}
		BeginRideState(heroEntityId);
		if (isForceUp)
		{
			controllingEntity.state.ForceChangeState(EFsmStateType.RideAReady);
		}
		m_EntityProvider.GetOrLoadMount(mountData, heroEntityId, position, rotation, isForceUp, (MountEntity mount) =>
		{
			if (mount == null)
			{
				AzurWorld.positionMgr.Invalidate(EPosLedgerSource.Mount);
				m_RideStateMachine.Reset();
				callback?.Invoke();
			}
			else
			{
				mountData.mountEntityId = mount.data.entityId;
				StartRideWithEntity(mount, EntityManager.GetEntity(mount.data.entityId), position, isForceUp, callback, syncRiderPos);
			}
		});
	}

	private void BeginRideState(int heroEntityId)
	{
		mountData.riderEntityId = heroEntityId;
		m_RideStateMachine.ChangeState(EMountRideState.RideAnim);
	}

	private bool TryPrepareRideContext(ref bool isForceUp, out int heroEntityId, out Vector3 position, out Quaternion rotation, out HeroEntity controllingEntity, bool recalcStatus = true)
	{
		heroEntityId = 0;
		position = default;
		rotation = default;
		EntityHandle heroEntity = m_PlayerData.GetHeroEntity();
		controllingEntity = heroEntity?.GetEntity<HeroEntity>();
		m_PlayerData.playerEntity?.GetEntity<PlayerEntity>()?.SetControllingEntity(heroEntity);
		if (controllingEntity == null)
		{
			return false;
		}
		FormationHero formationHero = m_PlayerData.GetFormationHero();
		heroEntityId = formationHero.heroEntityId;
		if (recalcStatus)
		{
			MountStatusCalculator.CalculateMountStatus(mountData, controllingEntity, ref isForceUp);
		}
		if (controllingEntity.data.isMainControl)
		{
			AzurWorld.positionMgr.Set(EPosLedgerSource.Mount, controllingEntity.GetRidePos(isForceUp), controllingEntity.data.GetRotation());
		}
		if (!AzurWorld.positionMgr.TryGet(EPosLedgerSource.SwitchControl | EPosLedgerSource.Mount | EPosLedgerSource.LiveControlling, out var snapshot))
		{
			return false;
		}
		position = snapshot.position;
		rotation = snapshot.rotation;
		return true;
	}

	private void StartRideWithEntity(MountEntity mount, EntityHandle mountHandle, Vector3 position, bool isForceUp, Action callback, bool syncRiderPos = true)
	{
		LuaShitManager.GetTable("L_PlayerManager").DoAction("createCsEntityEnd", mount.data.entityId, 3);
		AzurWorld.positionMgr.Set(EPosLedgerSource.Mount, position, mount.data.GetRotation());
		AzurWorld.positionMgr.OnEntityReady(mount.data.entityId, EPosLedgerSource.SwitchControl | EPosLedgerSource.Mount | EPosLedgerSource.LiveControlling, (PositionSnapshot snapshot) =>
		{
			mount.SetPosition(snapshot.position);
			mount.SetRotation(snapshot.rotation);
		});
		if (!m_replacedMountData.replaced)
		{
			RiderCameraTacticsManager.EnterRideCamera();
		}
		AzurWorld.Instance.SetEntityAttachToNode(mountHandle, "[Node-Player]");
		MountElementArgs mountElementArgs = ClassManager.Get<MountElementArgs>();
		mountElementArgs.replacedMountData = m_replacedMountData;
		mountElementArgs.isForce = isForceUp;
		mountElementArgs.mountStatus = (int)mountData.mountStatus;
		mountElementArgs.readyCallback = () =>
		{
			mountData.mountEntityCreateStatus = EntityCreateStatus.Completed;
			SetMountMainControl();
			callback?.Invoke();
		};
		mount.DispatchEventL2C(EL2CType.GetOnMount, mountElementArgs);
		ClassManager.Free(mountElementArgs);
		if (syncRiderPos)
		{
			SyncForceRiderToMount(mount);
		}
	}

	private void SyncForceRiderToMount(MountEntity mount)
	{
		HeroEntity heroEntity = mount.data.rider?.GetEntity<HeroEntity>();
		if (heroEntity != null)
		{
			Vector3 position = mount.data.GetPosition();
			Quaternion rotation = mount.data.GetRotation();
			heroEntity.SetPosition(position, forceMovement: true);
			heroEntity.SetRotation(rotation);
			mount.AttachSaddle();
		}
	}

	private void SetMountMainControl()
	{
		int heroEntityId = m_PlayerData.GetFormationHero().heroEntityId;
		mountData.riderEntityId = heroEntityId;
		RefindMountRider();
		m_PlayerData.mainControlEntityId = mountData.mountEntityId;
		m_RideStateMachine.ChangeState(EMountRideState.Riding);
		ReportMountStatusIfServerMismatch();
	}

	private void ReportMountStatusIfServerMismatch()
	{
		WorldMapPlayerMountStatusType rideMountStatus = mountMgr.GetRideMountStatus();
		if (mountData.mountStatus != rideMountStatus)
		{
			mountMgr.ReqReportMountStatus(mountData.mountStatus);
		}
	}

	private void RefindMountRider()
	{
		FormationHero formationHero = m_PlayerData.GetFormationHero();
		if (formationHero == null || formationHero.heroEntityId == 0 || formationHero.heroEntityCreateStatus != EntityCreateStatus.Completed)
		{
			LeaveMount(null, isForce: true);
			return;
		}
		mountData.riderEntityId = 0;
		MountEntity mountEntity = this.mountEntity;
		if (mountEntity == null)
		{
			return;
		}
		EntityHandle heroHandle = formationHero.GetHeroEntity();
		if (heroHandle == null || !heroHandle.IsValid())
		{
			return;
		}
		HeroEntity entity = heroHandle.GetEntity<HeroEntity>();
		int num = 0;
		EntityHandle rider = mountEntity.data.rider;
		if (rider != null && rider.IsValid())
		{
			num = rider.GetEntity<HeroEntity>().data.entityId;
		}
		if (entity.data.entityId != num)
		{
			mountEntity.RideOffSetRider();
			mountEntity.SetHeroEntity(heroHandle);
			mountEntity.EnterRideSetRider();
			(mountEntity.model as ICollider)?.GetAllCollider((Collider p, int colliderIndex) =>
			{
				CollisionManager.SetEntityForCollider(p, heroHandle);
			});
			mountEntity.AttachSaddle();
			mountEntity.Play(mountEntity.data.animator.GetCurrentAnimatorStateInfo(0).name);
			entity.state.ForceChangeState(EFsmStateType.Ride);
			entity.data.animator.UpdatePlayable();
		}
		mountData.riderEntityId = formationHero.heroEntityId;
	}

	private void LeaveMount(Action callback = null, bool isForce = false, bool castSkill = false)
	{
		if (m_PlayerData.mainControlType != EPlayerMainControlType.Mount)
		{
			callback?.Invoke();
			m_RideStateMachine.Reset();
		}
		else
		{
			if (m_RideStateMachine.IsInAnim)
			{
				return;
			}
			if (mountEntity == null || mountData.riderEntityId == 0)
			{
				m_RideStateMachine.Reset();
				return;
			}
			m_RideStateMachine.ChangeState(EMountRideState.LeaveAnim);
			if (castSkill)
			{
				mountData.isSkillLeaveAniPlaying = true;
				mountData.skillLeaveEntityId = mountData.mountEntityId;
			}
			OutMountArgs outMountArgs = ClassManager.Get<OutMountArgs>();
			outMountArgs.isForce = isForce;
			outMountArgs.outCallback = () =>
			{
				OutMountCallBack(callback, castSkill);
			};
			outMountArgs.castSkill = castSkill;
			mountEntity.data.mountProperty.SaveParagliderStamina(TimeManager.globalTime, mountEntity.data.paragliderStamina);
			mountEntity.DispatchEventL2C(EL2CType.GetOffMount, outMountArgs);
			ClassManager.Free(outMountArgs);
			m_PlayerData.RecordPosAndRotByControllingEnt();
		}
	}

	private void OutMountCallBack(Action callback, bool castSkill = false)
	{
		ulong valueOrDefault = (mountEntity?.data?.UUID).GetValueOrDefault();
		try
		{
			m_EntityProvider.ClearOrResetMount(valueOrDefault, castSkill);
		}
		catch (Exception ex)
		{
			MJLog.LogError("[坐骑] OutMountCallBack异常，mountGuid：{0}，原因见下条", valueOrDefault, ELogModule.PlayerUnit);
			MJLog.LogException(ex, ELogModule.PlayerUnit);
		}
		finally
		{
			m_RideStateMachine.ChangeState(EMountRideState.Idle);
			callback?.Invoke();
		}
	}

	private void RefreshMountStatus(bool force = false)
	{
		if (m_PlayerData.GetHeroEntity() != null)
		{
			switch (mountData.mountStatus)
			{
			case WorldMapPlayerMountStatusType.WmpmstFly:
				DispatchMountStatus(EL2CType.GetMountFly, force);
				break;
			case WorldMapPlayerMountStatusType.WmpmstGlide:
				DispatchMountStatus(EL2CType.GetMountGlide, force);
				break;
			}
		}
	}

	private void DispatchMountStatus(EL2CType type, bool isForce)
	{
		if (mountEntity != null)
		{
			MountFlyElementArgs mountFlyElementArgs = ClassManager.Get<MountFlyElementArgs>();
			mountFlyElementArgs.isForce = isForce;
			mountEntity.DispatchEventL2C(type, mountFlyElementArgs);
			ClassManager.Free(mountFlyElementArgs);
		}
	}

	private void HandleMountAfterSkillLeave()
	{
		m_EntityProvider.ClearOrHideMount(mountData.skillLeaveEntityId);
		mountData.isSkillLeaveAniPlaying = false;
		mountData.skillLeaveEntityId = 0;
		m_PlayerUnit.TriggerEvent(EPlayerInternalEvent.OnRefreshMainHeroPetActive);
	}

	private void OnLeaveMount(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		bool isForce = vars.GetBool(0);
		bool castSkill = vars.GetBool(1);
		Action callback = vars.GetObject(2) as Action;
		LeaveMount(callback, isForce, castSkill);
	}

	private void OnRefreshMountStatus(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		bool force = vars.GetBool(0);
		RefreshMountStatus(force);
	}

	private void OnReplaceLoadMount(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		Action<bool> callback = vars.GetObject(0) as Action<bool>;
		ulong equipGuid = vars.GetUlong(1);
		int slot = vars.GetInt(2);
		ReplaceLoadMount(equipGuid, callback, (EMountPreloadSlot)slot);
	}

	private void OnPreLoadMount(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		ulong equipGuid = vars.GetUlong(0);
		int slot = vars.GetInt(1);
		PreCreateMount(equipGuid, (EMountPreloadSlot)slot);
	}

	private void OnRideMount(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		Action callback = vars.GetObject(0) as Action;
		bool isForceUp = vars.GetBool(1);
		bool recalcStatus = vars.count <= 3 || vars.GetBool(3);
		RideMount(callback, isForceUp, recalcStatus);
	}

	private void OnRiderEntityCleared(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		MountEntity mountEntity = this.mountEntity;
		if (mountEntity != null)
		{
			EntityHandle rider = mountEntity.data.rider;
			if (rider != null && rider.IsValid() && rider.GetEntity<HeroEntity>().data.entityId == mountData.riderEntityId)
			{
				mountEntity.RideOffSetRider();
				mountEntity.RestoreMountScale();
				mountEntity.SetHeroEntity(null);
			}
		}
	}

	private void OnHandleMountAfterSkillLeave(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		if (mountData.isSkillLeaveAniPlaying)
		{
			HandleMountAfterSkillLeave();
		}
	}

	private void OnRefreshMountForWearSkin(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		ulong num = vars.GetUlong(0);
		if (num != 0L && (m_PlayerData.mainControlType != EPlayerMainControlType.Mount || mountData.mountGuid != num))
		{
			m_EntityProvider.ReloadPreloadedMount(num);
		}
	}

	private void OnChangeRideState(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		m_RideStateMachine.ChangeState((EMountRideState)vars.GetInt(0));
	}

	private void OnResetRideState(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		m_RideStateMachine.Reset();
	}

	private void OnRollbackLeaveRideState(long playerId, EPlayerInternalEvent prop, VarList vars)
	{
		if (m_RideStateMachine.IsInLeaveFlow)
		{
			m_RideStateMachine.ForceChangeState(EMountRideState.Riding);
		}
	}

	private void ReplaceMount(ulong equipGuid, Action callback = null, bool isForce = false)
	{
		if (!MountUtil.IsServerMountGuid(equipGuid))
		{
			callback?.Invoke();
			return;
		}
		MountEntity validPreloadedMount = m_EntityProvider.GetValidPreloadedMount(equipGuid);
		if (validPreloadedMount != null)
		{
			DoReplaceMount(validPreloadedMount, equipGuid, callback, isForce);
			return;
		}
		EMountPreloadSlot? slotByMountId = m_EntityProvider.GetSlotByMountId(equipGuid);
		if (slotByMountId.HasValue && MountUtil.CheckSlotCanPreload(slotByMountId.Value))
		{
			callback?.Invoke();
			return;
		}
		bool isForceUp = true;
		if (!TryPrepareRideContext(ref isForceUp, out var heroEntityId, out var position, out var rotation, out var _))
		{
			callback?.Invoke();
			return;
		}
		m_EntityProvider.CreateMountEntityRaw(equipGuid, heroEntityId, position, rotation, mountData.mountStatus, isForceUp: true, (MountEntity mount) =>
		{
			if (mount == null)
			{
				callback?.Invoke();
			}
			else
			{
				DoReplaceMount(mount, equipGuid, callback, isForce);
			}
		});
	}

	private void DoReplaceMount(MountEntity replacementEntity, ulong equipGuid, Action callback, bool isForce)
	{
		SaveReplacedmountData();
		mountData.mountStatus = MountStatusCalculator.GetMountStatusAfterReplace(equipGuid, mountEntity.data.mountStatus, mountEntity.data.skillMountStatus);
		mountEntity.ReplaceLeaveMount(replacementEntity, mountData.mountStatus);
		LeaveMount(() =>
		{
			m_PlayerData.mainControlType = EPlayerMainControlType.Mount;
			mountData.mountGuid = equipGuid;
			mountData.mountEntityCreateStatus = EntityCreateStatus.Completed;
			mountData.riderEntityId = 0;
			EntityHandle entity = EntityManager.GetEntity(replacementEntity.data.entityId);
			mountData.mountEntityId = replacementEntity.data.entityId;
			m_PlayerData.playerEntity.GetEntity<PlayerEntity>().AddMount(entity);
			bool isForceUp = true;
			if (!TryPrepareRideContext(ref isForceUp, out var heroEntityId, out var position, out var rotation, out var _))
			{
				m_RideStateMachine.Reset();
				m_replacedMountData.replaced = false;
				callback?.Invoke();
			}
			else
			{
				BeginRideState(heroEntityId);
				m_EntityProvider.ActivatePreloadedEntity(replacementEntity, heroEntityId, position, rotation);
				StartRideWithEntity(replacementEntity, entity, position, isForceUp: true, callback);
				m_replacedMountData.replaced = false;
			}
		}, isForce);
	}

	private void SaveReplacedmountData()
	{
		m_replacedMountData.run = mountEntity.state.GetBool(mountEntity.state.globalData.Run);
		m_replacedMountData.onGround = mountEntity.state.GetBool(mountEntity.state.globalData.OnGround);
		m_replacedMountData.swim = mountEntity.state.GetBool(mountEntity.state.globalData.Swim);
		m_replacedMountData.stateType = mountEntity.state.GetCurrentStateType();
		Lens.Gameplay.Modules.BigWorld.PlayableAnimator.AnimatorStateInfo currentAnimatorStateInfo = mountEntity.data.animator.GetCurrentAnimatorStateInfo(0);
		m_replacedMountData.animationName = currentAnimatorStateInfo.name;
		m_replacedMountData.normalizedTime = currentAnimatorStateInfo.normalizedTime;
		m_replacedMountData.moveType = mountEntity.data.controlProperty.currentMoveType;
		m_replacedMountData.replaced = true;
	}

	private void ReplaceLoadMount(ulong equipGuid, Action<bool> callback, EMountPreloadSlot slot = EMountPreloadSlot.Default)
	{
		if (!MountUtil.CheckSlotCanPreload(slot))
		{
			callback(obj: true);
			return;
		}
		EntityHandle entityHandle = mountEntity?.data.rider;
		if (entityHandle == null || !entityHandle.IsValid() || mountEntity.data.UUID == equipGuid)
		{
			callback(obj: true);
			return;
		}
		PreCreateMount(equipGuid, slot, () =>
		{
			callback?.Invoke(obj: true);
		});
	}
}
