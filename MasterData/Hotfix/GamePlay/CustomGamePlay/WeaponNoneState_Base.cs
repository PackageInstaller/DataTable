using CSnap.Core;

namespace CustomGamePlay;

internal class WeaponNoneState_Base : WeaponFSMState_Base
{
	public WeaponNoneState_Base(CombatActorWeapon combatWeapon, World w)
		: base(combatWeapon, w)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}
}
