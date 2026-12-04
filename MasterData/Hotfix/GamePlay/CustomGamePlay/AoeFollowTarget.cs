using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBehaviorType(EAoeBehaviorType.AoeOnTween, 2, 10)]
public class AoeFollowTarget : AoeTweenBehaviorBase
{
	public uint TargetId;

	public float3 PositionBias;

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		AoeDataInfo aoeDataInfoWithEntity = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(aoeEntity.ID);
		switch (paramA.GetByIndex(0))
		{
		case 0:
			TargetId = aoeDataInfoWithEntity.CasterId;
			break;
		case 1:
			TargetId = aoeDataInfoWithEntity.OwnerId;
			break;
		case 2:
			TargetId = aoeDataInfoWithEntity.ReferId;
			break;
		}
		PositionBias.x = (float)paramB.GetByIndex(0) * 0.001f;
		PositionBias.y = (float)paramB.GetByIndex(1) * 0.001f;
		PositionBias.z = (float)paramB.GetByIndex(2) * 0.001f;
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
		if (TargetId == 0)
		{
			return float3.zero;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		AllAoeDataComponent singletonComponent = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(entity.ID);
		AoeNetDataComponent component = OwnerWorld.GetEntity(OwnerEntityId).GetComponent<AoeNetDataComponent, Game>();
		component.FollowEntityId = TargetId;
		component.FollowBias = PositionBias;
		Entity entity2 = OwnerWorld.GetEntity(TargetId);
		if (entity2 != null)
		{
			CombatActor baseCombatActor = entity2.GetComponent<BaseCombatActorComponent>().BaseCombatActor;
			float3 logicForwardVector = baseCombatActor.GetLogicForwardVector();
			float3 float5 = new float3(0f, 1f, 0f);
			float3 float6 = math.cross(float5, logicForwardVector);
			float3 float7 = PositionBias.x * float6 + PositionBias.y * float5 + PositionBias.z * logicForwardVector;
			if (singletonComponent.GetAoeModelInfoWithEntity(entity.ID).bIsNeedCreateOnGround)
			{
				float y = aoeDataInfoWithEntity.Position.y;
				aoeDataInfoWithEntity.Position = baseCombatActor.GetLogicPos() + float7;
				aoeDataInfoWithEntity.Position.y = y;
			}
			else
			{
				aoeDataInfoWithEntity.Position = baseCombatActor.GetLogicPos() + float7;
			}
		}
		else
		{
			List<FBulletClientInfo> bulletClientInfos = OwnerWorld.GetSingletonComponent<ClientInfoComponent>().BulletClientInfos;
			for (int i = 0; i < bulletClientInfos.Count; i++)
			{
				FBulletClientInfo fBulletClientInfo = bulletClientInfos[i];
				if (fBulletClientInfo.EntityId == TargetId)
				{
					if (singletonComponent.GetAoeModelInfoWithEntity(entity.ID).bIsNeedCreateOnGround)
					{
						float3 position = new float3(fBulletClientInfo.Position.x, aoeDataInfoWithEntity.Position.y, fBulletClientInfo.Position.z);
						aoeDataInfoWithEntity.Position = position;
					}
					else
					{
						aoeDataInfoWithEntity.Position = fBulletClientInfo.Position;
					}
					return float3.zero;
				}
			}
		}
		return aoeDataInfoWithEntity.ForwardVector;
	}
}
