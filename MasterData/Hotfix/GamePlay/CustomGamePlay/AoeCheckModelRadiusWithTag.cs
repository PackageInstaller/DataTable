using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBehaviorType(EAoeBehaviorType.AoeCheckRange, 2, 10)]
public class AoeCheckModelRadiusWithTag : AoeCheckRangeBehaviorBase
{
	public bool bIsIgnoreOwner;

	public bool bIsIgnoreCaster;

	public List<int> Tags = new List<int>();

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
		Tags.Clear();
		for (int i = 0; i < paramB.Count; i++)
		{
			Tags.Add(paramB[i]);
		}
		bIsCheckTeamMate = paramC.Count >= 1 && paramC[0] == 1;
	}

	public override void OnReset()
	{
		Tags.Clear();
	}

	public override void CheckRange(ref List<uint> curInRangeList)
	{
		if (OwnerWorld == null)
		{
			return;
		}
		curInRangeList.Clear();
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		AllAoeDataComponent singletonComponent = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(entity.ID);
		float radius = singletonComponent.GetAoeModelInfoWithEntity(entity.ID).Radius;
		IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		int num = service.OverlapSphereNonAlloc(OwnerWorld, aoeDataInfoWithEntity.Position, radius, PhysicsLayerDefine.GetAoeCheckAllFlag((ETeam)aoeDataInfoWithEntity.OwnerTeamId), ref impactList, 50);
		for (int i = 0; i < num; i++)
		{
			Entity entity2 = OwnerWorld.GetEntity(impactList[i].HitEntityId);
			if (entity2 != null && AoeUtils.CheckEntityAttackableToAoe(OwnerWorld, entity2) && (!bIsIgnoreOwner || entity2.ID != aoeDataInfoWithEntity.OwnerId) && (!bIsIgnoreCaster || entity2.ID != aoeDataInfoWithEntity.CasterId) && (bIsIncludeDead || !entity2.HasTag(17)) && entity2.HasAnyTags(Tags) && (bIsCheckTeamMate || !TeamUtils.IsTeamMate(OwnerWorld.GetEntity(aoeDataInfoWithEntity.OwnerId), entity2)) && (!bIsIgnoreEnemy || TeamUtils.IsTeamMate(OwnerWorld.GetEntity(aoeDataInfoWithEntity.OwnerId), entity2)) && (!bIsIgnoreBlock || !CheckEntityIsBlockByObstacle(OwnerWorld, entity2, aoeDataInfoWithEntity.Position, aoeDataInfoWithEntity.OwnerTeamId)))
			{
				curInRangeList.Add(entity2.ID);
			}
		}
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
	}
}
