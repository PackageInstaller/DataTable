using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

public class CombatActorDropItem : CombatActor
{
	public CombatActorDropItem(World pWorld, Entity attachedEntity)
		: base(pWorld, attachedEntity)
	{
	}

	public override float3 GetLogicPos()
	{
		return base.GetLogicPos();
	}

	public override quaternion GetLogicRotation()
	{
		return base.GetLogicRotation();
	}
}
