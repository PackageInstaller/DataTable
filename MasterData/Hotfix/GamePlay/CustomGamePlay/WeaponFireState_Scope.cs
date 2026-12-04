using CSnap.Core;

namespace CustomGamePlay;

internal class WeaponFireState_Scope : WeaponFireState_Instant
{
	public WeaponFireState_Scope(CombatActorWeapon combatActorWeapon, World w)
		: base(combatActorWeapon, w)
	{
	}
}
