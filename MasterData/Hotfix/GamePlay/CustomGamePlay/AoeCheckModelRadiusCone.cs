using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBehaviorType(EAoeBehaviorType.AoeCheckRange, 4, 10)]
public class AoeCheckModelRadiusCone : AoeCheckRangeBehaviorBase
{
	public bool bIsIgnoreOwner;

	public bool bIsIgnoreCaster;

	public float HalfConeAngle;

	public uint TargetEntity;

	public bool bIsCheckTeamMate;

	public bool bIsIgnoreEnemy;

	public bool bIsIgnoreBlock;

	public bool bIsIncludeDead;

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		bIsIgnoreOwner = paramA.Count >= 1 && paramA[0] == 1;
		bIsIgnoreCaster = paramA.Count >= 2 && paramA[1] == 1;
		bIsIgnoreEnemy = paramA.Count >= 3 && paramA[2] == 1;
		bIsIgnoreBlock = paramA.Count >= 4 && paramA[3] == 1;
		bIsIncludeDead = paramA.GetByIndex(4) > 0;
		AoeDataInfo aoeDataInfoWithEntity = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(aoeEntity.ID);
		HalfConeAngle = paramB[0];
		TargetEntity = 0u;
		if (paramB[1] == 0)
		{
			TargetEntity = aoeDataInfoWithEntity.OwnerId;
		}
		else if (paramB[1] == 1)
		{
			TargetEntity = aoeDataInfoWithEntity.CasterId;
		}
		else
		{
			TargetEntity = aoeEntity.ID;
		}
		bIsCheckTeamMate = paramC.Count >= 1 && paramC[0] == 1;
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
		float radius = singletonComponent.GetAoeModelInfoWithEntity(entity.ID).Radius;
		if (OwnerWorld.GetEntity(TargetEntity) == null)
		{
			return;
		}
		float3 to = math.mul(OwnerWorld.GetEntity(TargetEntity).GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicRotation(), float3.forward);
		IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		int num = service.OverlapSphereNonAlloc(OwnerWorld, aoeDataInfoWithEntity.Position, radius, PhysicsLayerDefine.GetAoeCheckAllFlag((ETeam)aoeDataInfoWithEntity.OwnerTeamId), ref impactList, 20);
		for (int i = 0; i < num; i++)
		{
			Entity entity2 = OwnerWorld.GetEntity(impactList[i].HitEntityId);
			if (entity2 != null && AoeUtils.CheckEntityAttackableToAoe(OwnerWorld, entity2) && (!bIsIgnoreOwner || entity2.ID != aoeDataInfoWithEntity.OwnerId) && (!bIsIgnoreCaster || entity2.ID != aoeDataInfoWithEntity.CasterId) && (bIsIncludeDead || !entity2.HasTag(17)) && (bIsCheckTeamMate || !TeamUtils.IsTeamMate(OwnerWorld.GetEntity(aoeDataInfoWithEntity.OwnerId), entity2)) && (!bIsIgnoreEnemy || TeamUtils.IsTeamMate(OwnerWorld.GetEntity(aoeDataInfoWithEntity.OwnerId), entity2)) && (!bIsIgnoreBlock || !CheckEntityIsBlockByObstacle(OwnerWorld, entity2, aoeDataInfoWithEntity.Position, aoeDataInfoWithEntity.OwnerTeamId)) && !((float)math.AngleBetween(math.normalize(entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos() - aoeDataInfoWithEntity.Position), to) >= HalfConeAngle))
			{
				curInRangeList.Add(entity2.ID);
			}
		}
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
	}
}
