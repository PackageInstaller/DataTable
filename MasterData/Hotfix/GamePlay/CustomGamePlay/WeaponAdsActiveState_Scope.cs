using System;
using CSnap.Core;
using CSnap.HFSM;

namespace CustomGamePlay;

internal class WeaponAdsActiveState_Scope : WeaponFSMState_Additive
{
	private Action _OnVirtualAbilityInterruptAction;

	public WeaponAdsActiveState_Scope(CombatActorWeapon combatWeapon, World w)
		: base(combatWeapon, w)
	{
		_OnVirtualAbilityInterruptAction = OnVirtualAbilityInterrupt;
	}

	protected override void SetFSMTransition()
	{
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer).AddTransition(new Transition<byte>(3, 4, (Transition<byte> t) => !attachedCombatActorWeapon.IsAiming || attachedCombatActorWeapon.IsDashingMove || attachedCombatActorWeapon.IsGallopInput));
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunRaise);
		if (IsAutonomousEntity() && (attachedWorld.IsRunningDedicatedServer() || attachedWorld.IsStandalone))
		{
			MoveStateEnterCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateEnterCommandArgs>();
			oneObject.Init(2);
			PassiveSkillUtils.DoCommand(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EOnMoveStateEnter, oneObject);
		}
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
		if (IsAutonomousEntity() && (attachedWorld.IsRunningDedicatedServer() || attachedWorld.IsStandalone))
		{
			MoveStateExitCommandArgs oneObject = CommonObjectPool.Instance().GetOneObject<MoveStateExitCommandArgs>();
			oneObject.Init(2);
			PassiveSkillUtils.DoCommand(attachedWorld, OwnerRoleEntity.ID, OwnerRoleEntity.ID, CommandID.EOnMoveStateExit, oneObject);
		}
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunNotRaise);
		if (attachedWorld.IsRunningClient() && attachedEntity.IsAutonomousEntity(attachedWorld))
		{
			if (AbilityUtils.GetAbilitySlotAbility(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Aim) is VirtualAbilityBase virtualAbilityBase)
			{
				virtualAbilityBase.RegisterOnVirtualAbilityInterrupt(_OnVirtualAbilityInterruptAction);
			}
			AbilityUtils.FinishVirtualAbilityBySlot_Client(attachedWorld, OwnerRoleEntity.ID, EAbilitySlotType.Aim);
		}
	}

	private void OnVirtualAbilityInterrupt()
	{
		WeaponFireUtil.SetWeaponCurAdditiveStateType(attachedWorld, attachedEntity, EWeaponUpperAdditiveStateType.None);
	}
}
