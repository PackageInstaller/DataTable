using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[AoeBenchmarkBehaviorType(EAoeBenchMarkBehaviorType.ApplyPassiveGroupInRangeBehavior)]
public class AoeApplyPassiveGroupInRangeBehavior : AoeBenchMarkBehavior
{
	public int PassiveGroupID;

	public float ApplyRate = 1f;

	public float ApplySingleRate = 1f;

	public List<int> AddStackList = new List<int>();

	private float _lastExecuteTime;

	public override void AnalysisParam(Entity aoeEntity, ref AoeModel aoeModel, AoeSpawnParameter aoeSpawnParameter, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD)
	{
		PassiveGroupID = ((paramA.Count > 0) ? paramA[0] : 0);
		ApplyRate = ((paramB.Count > 0) ? ((float)paramB[0] / 1000f) : 1f);
		ApplySingleRate = ((paramB.Count > 1) ? ((float)paramB[1] / 1000f) : 1f);
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.AddTagListToContainer(OwnerWorld, aoeModel.AoeTags);
		ApplyRate = GamePlayStaticUtils.ApplyPropertyModifier(OwnerWorld, EPropertyEnum.ApplyPassiveGroupRate, ApplyRate, aoeSpawnParameter.OwnerEntityId, obj);
		ApplySingleRate = GamePlayStaticUtils.ApplyPropertyModifier(OwnerWorld, EPropertyEnum.ApplyPassiveGroupRate, ApplySingleRate, aoeSpawnParameter.OwnerEntityId, obj);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
		ApplyRate = aoeModel.RankFactor.Modify(ApplyRate);
		AddStackList.Clear();
		for (int i = 0; i < paramC.Count; i++)
		{
			AddStackList.Add(paramC[i]);
		}
	}

	public override void OnReset()
	{
		PassiveGroupID = 0;
		ApplyRate = 1f;
		ApplySingleRate = 1f;
		_lastExecuteTime = 0f;
		AddStackList.Clear();
	}

	public override void DoExecute(EAoeBehaviorType executeType)
	{
		if (OwnerWorld == null)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		AoeDataInfo aoeDataInfoWithEntity = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(entity.ID);
		List<uint> targetEntityList = aoeDataInfoWithEntity.EntityInRange;
		switch (executeType)
		{
		case EAoeBehaviorType.AoeOnEntityEnter:
			if (!EntityEnter_IsAllEntity)
			{
				targetEntityList = aoeDataInfoWithEntity.EntityEnterRange;
			}
			break;
		case EAoeBehaviorType.AoeOnEntityExit:
			if (!EntityExit_IsAllEntity)
			{
				targetEntityList = aoeDataInfoWithEntity.EntityExitRange;
			}
			break;
		case EAoeBehaviorType.AoeOnUpdate:
			if ((float)OwnerWorld.CommandFrame * OwnerWorld.ConstantCommandFrameInterval - _lastExecuteTime < UpdateTime)
			{
				return;
			}
			break;
		}
		RealApplyPassiveSkillGroup(targetEntityList);
		_lastExecuteTime = (float)OwnerWorld.CommandFrame * OwnerWorld.ConstantCommandFrameInterval;
	}

	private void RealApplyPassiveSkillGroup(List<uint> targetEntityList)
	{
		if (OwnerWorld == null)
		{
			return;
		}
		Entity entity = OwnerWorld.GetEntity(OwnerEntityId);
		AoeDataInfo aoeDataInfoWithEntity = OwnerWorld.GetSingletonComponent<AllAoeDataComponent>().GetAoeDataInfoWithEntity(entity.ID);
		if (RandomUtil.worldRandomFloat(0f, 1f) > ApplyRate)
		{
			return;
		}
		for (int i = 0; i < targetEntityList.Count; i++)
		{
			if (!(RandomUtil.worldRandomFloat(0f, 1f) > ApplySingleRate) && PassiveGroupID != 0 && OwnerWorld.GetEntity(targetEntityList[i]) != null)
			{
				AoeNetDataComponent component = entity.GetComponent<AoeNetDataComponent>();
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = aoeDataInfoWithEntity.OwnerId;
				passiveGroupFromParams.TargetEntityID = targetEntityList[i];
				passiveGroupFromParams.PassiveGroupID = PassiveGroupID;
				passiveGroupFromParams.BDSource = component?.BDSource ?? default(BDSource);
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(OwnerWorld, pParams, AddStackList);
			}
		}
	}
}
