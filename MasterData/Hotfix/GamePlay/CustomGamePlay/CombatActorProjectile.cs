using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

public class CombatActorProjectile : CombatActor
{
	public CombatActorProjectile(World pWorld, Entity attachedEntity)
		: base(pWorld, attachedEntity)
	{
	}

	public override void OnExecute()
	{
	}
}
