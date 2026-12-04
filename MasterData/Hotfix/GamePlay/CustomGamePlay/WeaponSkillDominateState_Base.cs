using System;
using CSnap.Core;
using CSnap.HFSM;
using CustomGamePlay.MessageService;
using cfg.GamePlay;

namespace CustomGamePlay;

internal class WeaponSkillDominateState_Base : WeaponFSMState_Additive
{
	private Action _OnVirtualAbilityInterruptAction;

	public WeaponSkillDominateState_Base(CombatActorWeapon combatActorActorWeapon, World w)
		: base(combatActorActorWeapon, w)
	{
		_OnVirtualAbilityInterruptAction = OnVirtualAbilityInterrupt;
	}

	protected override void SetFSMTransition()
	{
		base.SetFSMTransition();
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer).AddTransition(new Transition<byte>(5, 0, (Transition<byte> t) => !attachedCombatActorWeapon.IsSkillDominate));
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
		CheckEquipWeaponMesh();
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
		if (attachedWorld.IsRunningClient() && CameraUtil.IsCameraOwnerEntity(attachedWorld, OwnerRoleEntity.ID) && OwnerRoleEntity != null)
		{
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
			if (weaponPersistenceConfigData != null)
			{
				string zoomingSound1P = weaponPersistenceConfigData.ZoomingSound1P;
				AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, zoomingSound1P);
			}
		}
	}

	private void PlayExitAimSound_1P()
	{
		if (attachedWorld.IsRunningClient() && CameraUtil.IsCameraOwnerEntity(attachedWorld, OwnerRoleEntity.ID) && OwnerRoleEntity != null)
		{
			WeaponPersistenceConfigComponentData weaponPersistenceConfigData = WeaponConfigManager.Manager.GetWeaponPersistenceConfigData(attachedWorld, attachedEntity);
			if (weaponPersistenceConfigData != null)
			{
				string zoomRecoverSound1P = weaponPersistenceConfigData.ZoomRecoverSound1P;
				AudioUtil.PostWeaponNormalEvent(attachedWorld, OwnerRoleEntity.ID, zoomRecoverSound1P);
			}
		}
	}

	private void OnVirtualAbilityInterrupt()
	{
		WeaponGotoStateType(EWeaponMainStateType.WS_Active);
	}
}
