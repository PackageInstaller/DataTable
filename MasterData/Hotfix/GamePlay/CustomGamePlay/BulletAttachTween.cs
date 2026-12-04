using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBehaviorType(EBulletBehaviorType.EBulletOnTween, 4, 10)]
public class BulletAttachTween : BulletTweenBehaviorBase
{
	public uint EntityId;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		EntityId = (uint)paramB[0];
	}

	protected override void OnReset()
	{
		EntityId = 0u;
	}

	public override float3 DoTween(out float3 notChangeDirectionDelta)
	{
		notChangeDirectionDelta = float3.zero;
		Entity entity = OwnerWorld.GetEntity(EntityId);
		CombatActor combatActor = ((entity == null) ? null : entity.GetComponent<BaseCombatActorComponent>()?.BaseCombatActor);
		if (entity != null && combatActor != null)
		{
			return combatActor.GetLogicPos() + float3.up;
		}
		return float3.zero;
	}
}
