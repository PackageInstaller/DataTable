using System.Collections.Generic;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBehaviorType(EAoeBehaviorType.AoeOnTween, 1, 10)]
public class AoeMoveForward : AoeTweenBehaviorBase
{
	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
	}

	public override void OnReset()
	{
	}

	public override float3 OnTween()
	{
		if (OwnerWorld == null)
		{
			return float3.zero;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		AllAoeDataComponent singletonComponent = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(entity.ID);
		if (singletonComponent.GetAoeModelInfoWithEntity(entity.ID).bIsNeedCreateOnGround)
		{
			float3 forwardVector = aoeDataInfoWithEntity.ForwardVector;
			forwardVector.y = 0f;
			return forwardVector;
		}
		return aoeDataInfoWithEntity.ForwardVector;
	}
}
