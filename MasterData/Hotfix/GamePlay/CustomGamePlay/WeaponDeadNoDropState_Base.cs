using CSnap.Core;
using CSnap.HFSM;

namespace CustomGamePlay;

internal class WeaponDeadNoDropState_Base : WeaponFSMState_Base
{
	public WeaponDeadNoDropState_Base(CombatActorWeapon combatWeapon, World w)
		: base(combatWeapon, w)
	{
	}

	protected override void SetFSMTransition()
	{
		base.SetFSMTransition();
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransition(new Transition<byte>(9, 2, (Transition<byte> t) => OwnerRoleEntity != null && PawnUtil.IsAlive(OwnerRoleEntity)));
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
		if (WeaponFireTypeUtil.IsChargingWeapon(attachedWorld, attachedEntity))
		{
			attachedCombatActorWeapon.GetWeaponAdditionChargeComponent()?.ResetValue();
		}
	}
}
