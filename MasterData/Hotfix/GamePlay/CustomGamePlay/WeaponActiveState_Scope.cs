using CSnap.Core;

namespace CustomGamePlay;

internal class WeaponActiveState_Scope : WeaponActiveState_Base
{
	public WeaponActiveState_Scope(CombatActorWeapon combatWeapon, World w)
		: base(combatWeapon, w)
	{
	}

	protected override void SetFSMTransition()
	{
		base.SetFSMTransition();
	}

	public override void OnEnter()
	{
		base.OnEnter();
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
	}

	public override void OnExit()
	{
		base.OnExit();
	}
}
