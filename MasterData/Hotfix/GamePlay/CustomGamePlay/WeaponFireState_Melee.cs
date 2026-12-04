using CSnap.Core;

namespace CustomGamePlay;

internal class WeaponFireState_Melee : WeaponFireState_Base
{
	public WeaponFireState_Melee(CombatActorWeapon combatActorWeapon, World w)
		: base(combatActorWeapon, w)
	{
	}
}
