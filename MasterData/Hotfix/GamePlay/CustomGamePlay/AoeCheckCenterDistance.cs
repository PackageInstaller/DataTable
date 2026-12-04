using System.Collections.Generic;
using CSnap.Core;
using CSnap.Math;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBehaviorType(EAoeBehaviorType.AoeCheckRange, 6, 10)]
public class AoeCheckCenterDistance : AoeCheckRangeBehaviorBase
{
	public bool IsIgnoreOwner;

	public bool IsIgnoreCaster;

	public int CheckNum;

	public bool IsCheckTeamMate;

	public bool bIsIgnoreEnemy;

	public bool bIsIgnoreBlock;

	public bool bIsIncludeDead;

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		IsIgnoreOwner = paramA.Count >= 1 && paramA[0] == 1;
		IsIgnoreCaster = paramA.Count >= 2 && paramA[1] == 1;
		bIsIgnoreEnemy = paramA.Count >= 3 && paramA[2] == 1;
		bIsIgnoreBlock = paramA.Count >= 4 && paramA[3] == 1;
		bIsIncludeDead = paramA.GetByIndex(4) > 0;
		CheckNum = ((paramB.Count >= 1) ? paramB[0] : (-1));
		IsCheckTeamMate = paramC.Count >= 1 && paramC[0] == 1;
		if (CheckNum != -1)
		{
			AoeDataInfo aoeDataInfoWithEntity = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(aoeEntity.ID);
			if (aoeDataInfoWithEntity != null && OwnerWorld != null)
			{
				GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
				obj.AddTagListToContainer(OwnerWorld, aoeModel.AoeTags);
				CheckNum = (int)GamePlayStaticUtils.ApplyPropertyModifier(OwnerWorld, EPropertyEnum.AoeCheckNum, CheckNum, aoeDataInfoWithEntity.OwnerId, obj);
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
		}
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
		AoeDataInfo dynData = singletonComponent.GetAoeDataInfoWithEntity(entity.ID);
		float radius = singletonComponent.GetAoeModelInfoWithEntity(entity.ID).Radius;
		IPhysicsService service = OwnerWorld.GetService<IPhysicsService>(EServiceType.PhysicsService);
		List<ImpactInfo> impactList = CollectionPool<List<ImpactInfo>, ImpactInfo>.Get();
		int num = service.OverlapSphereNonAlloc(OwnerWorld, dynData.Position, radius, PhysicsLayerDefine.GetAoeCheckAllFlag((ETeam)dynData.OwnerTeamId), ref impactList, 35);
		for (int i = 0; i < num; i++)
		{
			Entity entity2 = OwnerWorld.GetEntity(impactList[i].HitEntityId);
			if (entity2 != null && entity2.GetComponent<BaseCombatActorComponent, Game>() != null && entity2.GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor != null && AoeUtils.CheckEntityAttackableToAoe(OwnerWorld, entity2) && (IsCheckTeamMate || !TeamUtils.IsTeamMate(OwnerWorld.GetEntity(dynData.OwnerId), entity2)) && (!bIsIgnoreEnemy || TeamUtils.IsTeamMate(OwnerWorld.GetEntity(dynData.OwnerId), entity2)) && (!IsIgnoreOwner || entity2.ID != dynData.OwnerId) && (!IsIgnoreCaster || entity2.ID != dynData.CasterId) && (bIsIncludeDead || !entity2.HasTag(17)) && !curInRangeList.Contains(entity2.ID) && (!bIsIgnoreBlock || !CheckEntityIsBlockByObstacle(OwnerWorld, entity2, dynData.Position, dynData.OwnerTeamId)))
			{
				curInRangeList.Add(entity2.ID);
			}
		}
		CollectionPool<List<ImpactInfo>, ImpactInfo>.Release(impactList);
		curInRangeList.Sort((uint a, uint b) => math.distance(dynData.Position, OwnerWorld.GetEntity(a).GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos()).CompareTo(math.distance(dynData.Position, OwnerWorld.GetEntity(b).GetComponent<BaseCombatActorComponent, Game>().BaseCombatActor.GetLogicPos())));
		if (CheckNum != -1 && CheckNum >= 0)
		{
			for (int num2 = curInRangeList.Count - 1; num2 >= CheckNum; num2--)
			{
				curInRangeList.RemoveAt(num2);
			}
		}
	}
}
