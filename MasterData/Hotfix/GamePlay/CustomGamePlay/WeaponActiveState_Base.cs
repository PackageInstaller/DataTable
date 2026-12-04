using CSnap.Core;
using CSnap.HFSM;

namespace CustomGamePlay;

internal class WeaponActiveState_Base : WeaponFSMState_Base
{
	public WeaponActiveState_Base(CombatActorWeapon combatWeapon, World w)
		: base(combatWeapon, w)
	{
	}

	protected override void SetFSMTransition()
	{
		base.SetFSMTransition();
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransitionFromAny(new Transition<byte>(0, 2, (Transition<byte> t) => (OwnerRoleEntity != null && GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Stun)) || (OwnerRoleEntity != null && GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Freeze)) || attachedCombatActorWeapon.IsVaultMove));
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransition(new Transition<byte>(2, 7, (Transition<byte> t) => OwnerRoleEntity != null && !GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Stun) && !GamePlayStaticUtils.IsInStatusEffect(attachedWorld, OwnerRoleEntity.ID, EStatusEffectType.Freeze) && !WeaponFireUtil.CantReload(attachedWorld, attachedEntity) && StateCanReload() && ((attachedCombatActorWeapon.IsReloadInput && CanReload_AmmoNotReachMax()) || !AmmoCanFire())));
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransition(new Transition<byte>(2, 4, (Transition<byte> t) => IsWillGoToCharging() ? true : false));
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransition(new Transition<byte>(2, 3, (Transition<byte> t) => !WeaponStateUtil.GetWeaponIsRaiseGun(attachedEntity) && IsWillGoToFire()));
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransition(new Transition<byte>(2, 5, (Transition<byte> t) => WeaponStateUtil.GetWeaponIsRaiseGun(attachedEntity) && IsWillGoToFire()));
		}
	}

	protected bool IsWillGoToCharging()
	{
		if (WeaponFireTypeUtil.IsChargingWeapon(attachedWorld, attachedEntity) && !WeaponFireTypeUtil.IsIgnoreCharging(attachedWorld, attachedEntity))
		{
			if (attachedCombatActorWeapon.IsFiringInput)
			{
				return CurrentStateCanFire();
			}
			return false;
		}
		return false;
	}

	protected bool IsWillGoToFire()
	{
		if (WeaponFireTypeUtil.IsChargingWeapon(attachedWorld, attachedEntity))
		{
			return false;
		}
		if (IsSingleFireWeapon())
		{
			if (attachedCombatActorWeapon.IsStartFireInput)
			{
				return CurrentStateCanFire();
			}
			return false;
		}
		if (attachedCombatActorWeapon.IsFiringInput)
		{
			return CurrentStateCanFire();
		}
		return false;
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (WeaponFireUtil.GetWeaponClipComponent(attachedWorld, attachedEntity) != null && attachedEntity != null)
		{
			attachedEntity.ModifyComponent<ClipDataComponent, Game>(1);
		}
		BaseFireLogicComponent weaponFireLogicByMode = attachedCombatActorWeapon.GetWeaponFireLogicByMode();
		weaponFireLogicByMode?.DistanceList?.Clear();
		weaponFireLogicByMode?.SpreadList?.Clear();
		CheckEquipWeaponMesh();
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
		CheckEquipWeaponMesh();
	}

	public override void OnExit()
	{
		base.OnExit();
		if (WeaponFireUtil.GetWeaponClipComponent(attachedWorld, attachedEntity) != null && attachedEntity != null)
		{
			attachedEntity.ModifyComponent<ClipDataComponent, Game>(1);
		}
	}
}
