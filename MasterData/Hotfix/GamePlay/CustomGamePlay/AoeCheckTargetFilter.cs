using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBehaviorType(EAoeBehaviorType.AoeCheckRange, 7, 10)]
public class AoeCheckTargetFilter : AoeCheckRangeBehaviorBase
{
	public int TargetFilterCfgID;

	public bool bIsOverrideFilterRadius;

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		TargetFilterCfgID = ((paramB.Count > 0) ? paramB[0] : 0);
		bIsOverrideFilterRadius = paramC.Count > 0 && paramC[0] > 0;
	}

	public override void OnReset()
	{
		TargetFilterCfgID = 0;
		bIsOverrideFilterRadius = false;
	}

	public override void CheckRange(ref List<uint> curInRangeList)
	{
		if (OwnerWorld == null)
		{
			return;
		}
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		AllAoeDataComponent singletonComponent = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>();
		AoeDataInfo aoeDataInfoWithEntity = singletonComponent.GetAoeDataInfoWithEntity(entity.ID);
		TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, OwnerEntityId, aoeDataInfoWithEntity.OwnerId, aoeDataInfoWithEntity.Position, aoeDataInfoWithEntity.ForwardVector);
		int targetFilterCfgID = TargetFilterCfgID;
		if (bIsOverrideFilterRadius)
		{
			targetFilterContext.CustomRadius(singletonComponent.GetAoeModelInfoWithEntity(entity.ID).Radius);
		}
		TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, targetFilterCfgID, targetFilterContext, list);
		if (list.Count > 0)
		{
			for (int i = 0; i < list.Count; i++)
			{
				curInRangeList.Add(list[i].ID);
			}
		}
		list?.Clear();
		CollectionPool<List<Entity>, Entity>.Release(list);
	}
}
