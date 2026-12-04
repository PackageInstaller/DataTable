using CSnap.Core;

namespace CustomGamePlay;

internal class WeaponInactiveState_Base : WeaponFSMState_Base
{
	public WeaponInactiveState_Base(CombatActorWeapon combatWeapon, World w)
		: base(combatWeapon, w)
	{
	}

	public override void OnEnter()
	{
		base.OnEnter();
		RemovePassiveSkillGroup();
		UnEquipWeaponToPlayer();
	}

	public override void OnLogic(float dt)
	{
		base.OnLogic(dt);
	}

	public void UnEquipWeaponToPlayer()
	{
		(attachedCombatActorWeapon.WeaponOwnerActor as IBasePawnActor)?.UnEquipWeaponActorMesh(attachedWorld, attachedCombatActorWeapon.WeaponActor);
		attachedCombatActorWeapon.WeaponActor.SetVisual(value: false);
	}
}
