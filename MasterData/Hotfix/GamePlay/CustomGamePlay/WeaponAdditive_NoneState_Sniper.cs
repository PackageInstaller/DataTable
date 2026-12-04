using CSnap.Core;
using CSnap.HFSM;

namespace CustomGamePlay;

internal class WeaponAdditive_NoneState_Sniper : WeaponAdditive_NoneState_Base
{
	public WeaponAdditive_NoneState_Sniper(CombatActorWeapon combatActorActorWeapon, World w)
		: base(combatActorActorWeapon, w)
	{
	}

	protected override void SetFSMTransition()
	{
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer).AddTransitionFromAny(new Transition<byte>(0, 0, (Transition<byte> t) => (OwnerRoleEntity != null && GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Stun)) || (OwnerRoleEntity != null && GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Freeze))));
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.UpperAdditiveLayer).AddTransition(new Transition<byte>(0, 1, (Transition<byte> t) => (attachedCombatActorWeapon.IsAiming || attachedCombatActorWeapon.IsAimingInput || attachedCombatActorWeapon.IsOpenAim) && !attachedCombatActorWeapon.IsDashingMove && !attachedCombatActorWeapon.IsGallopInput && !WeaponFireTypeUtil.IsIgnoreCharging(attachedWorld, attachedEntity) && WeaponStateUtil.AmmoColdTimeCanFire(attachedWorld, OwnerRoleEntity, attachedEntity) && !WeaponStateUtil.GetWeaponIsReloadState(attachedEntity) && (OwnerRoleEntity == null || !GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Stun)) && (OwnerRoleEntity == null || !GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Freeze))));
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
	}
}
