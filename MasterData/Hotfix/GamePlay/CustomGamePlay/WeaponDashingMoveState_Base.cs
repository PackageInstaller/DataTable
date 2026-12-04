using CSnap.Core;
using CSnap.HFSM;

namespace CustomGamePlay;

internal class WeaponDashingMoveState_Base : WeaponFSMState_Base
{
	public WeaponDashingMoveState_Base(CombatActorWeapon combatActorActorWeapon, World w)
		: base(combatActorActorWeapon, w)
	{
	}

	protected override void SetFSMTransition()
	{
		base.SetFSMTransition();
		if (IsAutonomousEntity())
		{
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransitionFromAny(new Transition<byte>(0, 6, (Transition<byte> t) => attachedCombatActorWeapon.IsDashingMove));
			weaponFsmComp.FSMInstance.GetLayerFsm(EWeaponLayer.BaseLayer).AddTransition(new Transition<byte>(6, 2, (Transition<byte> t) => !attachedCombatActorWeapon.IsDashingMove));
		}
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}
}
