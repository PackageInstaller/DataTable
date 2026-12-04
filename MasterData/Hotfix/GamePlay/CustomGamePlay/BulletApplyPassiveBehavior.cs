using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[BulletBenchMarkBehaviorType(EBulletBenchMarkBehaviorType.ApplyPassive, 10)]
public class BulletApplyPassiveBehavior : BulletBenchMarkBehaviorBase
{
	public int PassiveGroupId;

	public float Rate;

	public List<int> AddStackList;

	public override void AnalysisParam(Entity bulletEntity, List<int> paramA, List<int> paramB, List<int> paramC, List<int> paramD, BulletModelBehavior bulletModelBehavior, ref BulletModel bulletModel, ref BulletSpawnParameterStruct bulletSpawnParameterStruct)
	{
		PassiveGroupId = ((paramA.Count > 0) ? paramA[0] : 0);
		Rate = ((paramA.Count > 1) ? ((float)paramA[1] / 1000f) : 1f);
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.AddTagListToContainer(OwnerWorld, bulletModelBehavior.bulletAttribute.BulletTags);
		Rate = GamePlayStaticUtils.ApplyPropertyModifier(OwnerWorld, EPropertyEnum.ApplyPassiveGroupRate, Rate, bulletSpawnParameterStruct.OwnerEntityId, obj);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
		Rate = bulletModel.RankFactor.Modify(Rate);
		AddStackList = paramB;
	}

	protected override void OnReset()
	{
		AddStackList = null;
		PassiveGroupId = 0;
		Rate = 0f;
	}

	public override void OnDoExecute(EBulletBehaviorType bulletBehaviorType)
	{
		Entity entity = OwnerWorld.GetEntity(BulletEntityId);
		BulletDataComponent component = entity.GetComponent<BulletDataComponent, Game>();
		BulletModelDataComponent component2 = entity.GetComponent<BulletModelDataComponent, Game>();
		if (component == null || component2 == null)
		{
			return;
		}
		Entity entity2 = OwnerWorld.GetEntity(component.hitResultList[0].HitEntityId);
		if (entity2 == null || !entity2.HasTag(36) || !BulletUtil.IsBulletAutonomous(OwnerWorld, entity))
		{
			return;
		}
		component.UpdateDamagedTime(entity2.ID, OwnerWorld.CommandFrameTime, EBulletIgnoreCheckType.Passive);
		if (RandomUtil.worldRandomFloat(0f, 1f) < Rate && PassiveGroupId != 0)
		{
			if (OwnerWorld.IsRunningDedicatedServer() || OwnerWorld.IsStandalone)
			{
				PassiveGroupFromParams passiveGroupFromParams = new PassiveGroupFromParams();
				passiveGroupFromParams.CasterEntityId = component.CasterEntityId;
				passiveGroupFromParams.TargetEntityID = entity2.ID;
				passiveGroupFromParams.PassiveGroupID = PassiveGroupId;
				passiveGroupFromParams.BDSource = BDSource;
				PassiveGroupFromParams pParams = passiveGroupFromParams;
				PassiveSkillUtils.AddPassiveSkillGroup(OwnerWorld, pParams, AddStackList);
			}
			else
			{
				PassiveSkillUtils.AddPassiveSkill_ClientRequest(OwnerWorld, OwnerWorld.GetEntity(entity2.ID), OwnerWorld.GetEntity(component.CasterEntityId), PassiveGroupId, BDSource, AddStackList);
			}
		}
	}
}
