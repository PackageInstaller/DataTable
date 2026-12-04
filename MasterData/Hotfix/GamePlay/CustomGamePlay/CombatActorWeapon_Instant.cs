using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class CombatActorWeapon_Instant : CombatActorWeapon
{
	public InstantFireBulletSystem InstantFireSystem;

	public CombatActorWeapon_Instant(World pWorld, Entity wpEntity)
		: base(pWorld, wpEntity)
	{
		InstantFireSystem = new InstantFireBulletSystem(AttachedWorld);
	}
}
