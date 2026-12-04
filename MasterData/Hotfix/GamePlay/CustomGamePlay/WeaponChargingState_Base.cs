using CSnap.Core;
using CustomGamePlay.MessageService;
using cfg.GamePlay;
using cfg.common;

namespace CustomGamePlay;

internal class WeaponChargingState_Base : WeaponFSMState_Base
{
	public WeaponChargingState_Base(CombatActorWeapon combatActorWeapon, World w)
		: base(combatActorWeapon, w)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunRaise);
		if (IsAutonomousEntity())
		{
			attachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(4011u, attachedEntity.ID);
			InitialCharge();
		}
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
		ElapseMainState(dt);
		if (IsAutonomousEntity())
		{
			TickChargeDamageMulti();
			if (!HandleCancelCharge())
			{
				HandleChargeFinishAndGoToFire();
			}
		}
	}

	protected void TickChargeDamageMulti()
	{
		WeaponFireLogicInstantConfigData weaponFireLogicInstantConfigData = weaponFireLogicData.FireLogicData as WeaponFireLogicInstantConfigData;
		WeaponAdditionChargeComponent weaponAdditionChargeComponent = attachedCombatActorWeapon.GetWeaponAdditionChargeComponent();
		if (weaponAdditionChargeComponent == null)
		{
			return;
		}
		float currentChargeDamageMultiplierPoint = weaponAdditionChargeComponent.CurrentChargeDamageMultiplierPoint;
		if (!(currentChargeDamageMultiplierPoint >= weaponFireLogicInstantConfigData.MaxChargeDamageMultiplier))
		{
			float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(attachedWorld, OwnerRoleEntity.ID, EPropertyEnum.ChargeDamageMultiplierGrowthRate);
			float num = (1f + finalPropertyValue) * weaponFireLogicInstantConfigData.ChargeDamageMultiplierGrowthRate * attachedWorld.ConstantCommandFrameInterval;
			float num2 = weaponFireLogicInstantConfigData.MaxChargeDamageMultiplier - currentChargeDamageMultiplierPoint;
			if (num2 < num)
			{
				num = num2;
			}
			weaponAdditionChargeComponent.Accumulate(attachedWorld, OwnerRoleEntity, num);
		}
	}

	protected bool HandleCancelCharge()
	{
		if (attachedCombatActorWeapon.IsCancelChargeInput)
		{
			InitialCharge();
			WeaponFireTypeUtil.SetCancelCharging(attachedWorld, attachedEntity, value: true);
			WeaponGotoStateType(EWeaponMainStateType.WS_Active);
			return true;
		}
		return false;
	}

	protected void InitialCharge()
	{
		WeaponAdditionChargeComponent weaponAdditionChargeComponent = attachedCombatActorWeapon.GetWeaponAdditionChargeComponent();
		if (weaponAdditionChargeComponent != null)
		{
			weaponAdditionChargeComponent.IsChargeValueValid = true;
			weaponAdditionChargeComponent.ResetValue();
		}
	}

	protected bool HandleChargeFinishAndGoToFire()
	{
		WeaponFireStateComponent weaponFireStateComponent = attachedEntity?.GetComponent<WeaponFireStateComponent, Game>();
		if (weaponFireStateComponent != null && weaponFireStateComponent.m_WillStopFire)
		{
			WeaponGotoStateType(EWeaponMainStateType.WS_Fire);
			return true;
		}
		return false;
	}

	public override void OnExit()
	{
		base.OnExit();
		attachedCombatActorWeapon.TrySetWeaponBattleState(EWeaponBattleState.GunNotRaise);
		if (IsAutonomousEntity())
		{
			attachedWorld.GetService<IMessageSystem>("MessageService").DoBroadCast(4012u, attachedEntity.ID);
		}
	}
}
