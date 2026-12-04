using CSnap.Core;
using CustomGamePlay;
using Entitas;

namespace GamePlay;

public class LaserCombatActor : CombatActor
{
	public LaserCombatActor(World pWorld, Entity attachedEntity)
		: base(pWorld, attachedEntity)
	{
	}
}
