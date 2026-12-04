#define LOG_WARNING
using System;
using CSnap.Core;
using CSnap.HFSM;
using CustomGamePlay.MessageService;
using cfg.GamePlay;

namespace CustomGamePlay;

internal class WeaponAimState_Sniper : WeaponFSMState_Additive
{
	private Action _OnVirtualAbilityInterruptAction;

	public WeaponAimState_Sniper(CombatActorWeapon combatActorActorWeapon, World w)
		: base(combatActorActorWeapon, w)
	{
		_OnVirtualAbilityInterruptAction = OnVirtualAbilityInterrupt;
	}

	protected override void SetFSMTransition()
	{
		base.SetFSMTransition();
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer).AddTransition(new Transition<byte>(1, 0, (Transition<byte> t) => (!attachedCombatActorWeapon.IsAiming && !attachedCombatActorWeapon.IsAimingInput) || attachedCombatActorWeapon.IsDashingMove || attachedCombatActorWeapon.IsGallopInput || WeaponFireTypeUtil.IsIgnoreCharging(attachedWorld, attachedEntity) || !WeaponStateUtil.AmmoColdTimeCanFire(attachedWorld, OwnerRoleEntity, attachedEntity) || WeaponStateUtil.GetWeaponIsReloadState(attachedEntity)));
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
		attachedCombatActorWeapon.StartIsJustAfterAds();
		CheckEquipWeaponMesh();
		if (IsAutonomousEntity())
		{
			if (attachedWorld.IsRunningDedicatedServer() || attachedWorld.IsStandalone)
			{
				MoveStateEnterCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateEnterCommandArgs>();
				oneObject.Init(2);
				PassiveSkillUtils.DoCommand(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EOnMoveStateEnter, oneObject);
			}
			FAimStateChangeInfo arg = new FAimStateChangeInfo
			{
				IsEnter = true,
				EntityId = attachedEntity.ID
			};
			attachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(8005u, arg);
		}
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunRaise);
		PlayEnterAimSound_1P();
		if (attachedWorld.IsRunningClient() && attachedEntity.IsAutonomousEntity(attachedWorld))
		{
			if (AbilityUtils.GetAbilitySlotAbility(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Aim) is VirtualAbilityBase virtualAbilityBase)
			{
				virtualAbilityBase.RegisterOnVirtualAbilityInterrupt(_OnVirtualAbilityInterruptAction);
			}
			AbilityUtils.TryTriggerAbilitySlot(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Aim);
		}
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
	}

	public override void OnExit()
	{
		base.OnExit();
		PlayExitAimSound_1P();
		if (IsAutonomousEntity())
		{
			if (attachedWorld.IsRunningDedicatedServer() || attachedWorld.IsStandalone)
			{
				MoveStateExitCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateExitCommandArgs>();
				oneObject.Init(2);
				PassiveSkillUtils.DoCommand(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EOnMoveStateExit, oneObject);
			}
			FAimStateChangeInfo arg = new FAimStateChangeInfo
			{
				IsEnter = false,
				EntityId = attachedEntity.ID
			};
			attachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(8005u, arg);
		}
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunNotRaise);
		if (attachedWorld.IsRunningClient() && attachedEntity.IsAutonomousEntity(attachedWorld))
		{
			if (AbilityUtils.GetAbilitySlotAbility(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Aim) is VirtualAbilityBase virtualAbilityBase)
			{
				virtualAbilityBase.UnregisterOnVirtualAbilityInterrupt(_OnVirtualAbilityInterruptAction);
			}
			AbilityUtils.FinishVirtualAbilityBySlot_Client(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Aim);
		}
	}

	private void PlayEnterAimSound_1P()
	{
		if (!attachedWorld.IsRunningClient() || !IsAutonomousEntity())
		{
			return;
		}
		if (OwnerRoleEntity == null)
		{
			Log.Warning($"[PlayEnterAimSound] weapon={attachedEntity?.ID} OwnerEntity == null");
			return;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
		if (weaponPersistenceConfigData == null)
		{
			Log.Warning($"[PlayEnterAimSound] weapon={attachedEntity?.ID} owner={OwnerRoleEntity?.ID} wpConfigData == null");
			return;
		}
		string zoomingSound1P = weaponPersistenceConfigData.ZoomingSound1P;
		AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, zoomingSound1P);
	}

	private void PlayExitAimSound_1P()
	{
		if (!attachedWorld.IsRunningClient() || !IsAutonomousEntity())
		{
			return;
		}
		if (OwnerRoleEntity == null)
		{
			Log.Warning($"[PlayExitAimSound] weapon={attachedEntity?.ID} OwnerEntity == null");
			return;
		}
		WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
		if (weaponPersistenceConfigData == null)
		{
			Log.Warning($"[PlayExitAimSound] weapon={attachedEntity?.ID} owner={OwnerRoleEntity?.ID} wpConfigData == null");
			return;
		}
		string zoomRecoverSound1P = weaponPersistenceConfigData.ZoomRecoverSound1P;
		AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, zoomRecoverSound1P);
	}

	private void OnVirtualAbilityInterrupt()
	{
		WeaponFireUtil.SetWeaponCurAdditiveStateType(attachedWorld, attachedEntity, EWeaponUpperAdditiveStateType.None);
		attachedCombatActorWeapon.IsAiming = false;
	}
}
