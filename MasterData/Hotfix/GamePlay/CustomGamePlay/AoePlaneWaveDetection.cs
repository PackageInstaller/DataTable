using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBehaviorType(EAoeBehaviorType.AoeCheckRange, 5, 10)]
public class AoePlaneWaveDetection : AoeCheckRangeBehaviorBase
{
	public bool bIsIgnoreOwner;

	public bool bIsIgnoreCaster;

	public float CheckHeight;

	public float CheckThickness;

	public bool bIsCheckTeamMate;

	public bool bIsIgnoreEnemy;

	public bool bIsIgnoreBlock;

	public bool bIsIncludeDead;

	private float LastFrameRadius;

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		bIsIgnoreOwner = paramA.Count >= 1 && paramA[0] == 1;
		bIsIgnoreCaster = paramA.Count >= 2 && paramA[1] == 1;
		bIsIgnoreEnemy = paramA.Count >= 3 && paramA[2] == 1;
		bIsIgnoreBlock = paramA.Count >= 4 && paramA[3] == 1;
		bIsIncludeDead = paramA.GetByIndex(4) > 0;
		CheckHeight = ((paramB.Count >= 1) ? ((float)paramB[0] / 1000f) : 0f);
		CheckThickness = ((paramB.Count >= 2) ? ((float)paramB[1] / 1000f) : 0f);
		bIsCheckTeamMate = paramC.Count >= 1 && paramC[0] == 1;
		LastFrameRadius = aoeModel.Radius;
	}

	public override void OnReset()
	{
	}

	public override void CheckRange(ref List<uint> curInRangeList)
	{
		if (OwnerWorld == null)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		AllAoeDataComponent singletonComponent = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(entity.ID);
		AoeModel aoeModelInfoWithEntity = singletonComponent.GetAoeModelInfoWithEntity(entity.ID);
		float radius = aoeModelInfoWithEntity.Radius;
		IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		int num = service.OverlapSphereNonAlloc(OwnerWorld, aoeDataInfoWithEntity.Position, radius, PhysicsLayerDefine.GetAoeCheckAllFlag((ETeam)aoeDataInfoWithEntity.OwnerTeamId), ref impactList, 20);
		for (int i = 0; i < num; i++)
		{
			Entity entity2 = OwnerWorld.GetEntity(impactList[i].HitEntityId);
			if (entity2 == null || entity2.GetComponent<BaseCombatActorComponent, Game>() == null || entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor == null || !AoeUtils.CheckEntityAttackableToAoe(OwnerWorld, entity2) || (!bIsCheckTeamMate && TeamUtils.IsTeamMate(OwnerWorld.GetEntity(aoeDataInfoWithEntity.OwnerId), entity2)))
			{
				continue;
			}
			float3 logicPos = entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos();
			if (!(math.abs(logicPos.y - aoeDataInfoWithEntity.Position.y) >= CheckHeight))
			{
				float3 position = aoeDataInfoWithEntity.Position;
				position.y = 0f;
				logicPos.y = 0f;
				float num2 = math.distance(position, logicPos);
				float num3 = math.abs(LastFrameRadius - aoeModelInfoWithEntity.Radius);
				float num4 = ((num3 > CheckThickness) ? num3 : CheckThickness);
				if ((!(aoeModelInfoWithEntity.Radius > num4) || !(num2 <= aoeModelInfoWithEntity.Radius - num4)) && (!bIsIgnoreOwner || entity2.ID != aoeDataInfoWithEntity.OwnerId) && (!bIsIgnoreCaster || entity2.ID != aoeDataInfoWithEntity.CasterId) && (bIsIncludeDead || !entity2.HasTag(17)) && (!bIsIgnoreEnemy || TeamUtils.IsTeamMate(OwnerWorld.GetEntity(aoeDataInfoWithEntity.OwnerId), entity2)) && (!bIsIgnoreBlock || !CheckEntityIsBlockByObstacle(OwnerWorld, entity2, aoeDataInfoWithEntity.Position, aoeDataInfoWithEntity.OwnerTeamId)))
				{
					curInRangeList.Add(entity2.ID);
				}
			}
		}
		LastFrameRadius = aoeModelInfoWithEntity.Radius;
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
	}
}
