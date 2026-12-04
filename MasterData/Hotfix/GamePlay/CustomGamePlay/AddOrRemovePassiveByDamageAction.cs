#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

[GenerateTemplate]
[SkillActionType(ESkillActionType.AddOrRemovePassiveByDamage)]
public class AddOrRemovePassiveByDamageAction : SkillActionBase
{
	protected override void OnExecute(uint entityId, uint senderId, uint casterId, SkillActionConfig Config, FSkillActionExecuteParam executeParam)
	{
		if (Config.ActionParamA.Count < 1 || Config.ActionParamB.Count < 1 || (!OwnerWorld.IsRunningDedicatedServer() && !OwnerWorld.IsStandalone) || executeParam.SkillActionExecuteWay != ESkillActionExecuteWay.PassiveSkill)
		{
			return;
		}
		ApplyDamageInfo applyDamageInfo = null;
		if (executeParam.PassiveCommandArgs is OnHitCommandArgs onHitCommandArgs)
		{
			applyDamageInfo = onHitCommandArgs.CurApplyDamageInfo;
		}
		else if (executeParam.PassiveCommandArgs is OnGetHitCommandArgs onGetHitCommandArgs)
		{
			applyDamageInfo = onGetHitCommandArgs.CurApplyDamageInfo;
		}
		else if (executeParam.PassiveCommandArgs is OnBeforeGetDamageCommandArgs onBeforeGetDamageCommandArgs)
		{
			applyDamageInfo = onBeforeGetDamageCommandArgs.CurApplyDamageInfo;
		}
		else if (executeParam.PassiveCommandArgs is OnCauseDamageCommandArgs onCauseDamageCommandArgs)
		{
			applyDamageInfo = onCauseDamageCommandArgs.CurApplyDamageInfo;
		}
		else if (executeParam.PassiveCommandArgs is OnHurtCommandArgs onHurtCommandArgs)
		{
			applyDamageInfo = onHurtCommandArgs.CurApplyDamageInfo;
		}
		uint num = DecideTarget(Config.ActionParamB, entityId, senderId, casterId);
		bool isAdd = Config.ActionParamD.GetByIndex(0) == 0;
		float num2 = (float)Config.ActionParamD.GetByIndex(1) * 0.001f;
		int num3 = (int)((float)applyDamageInfo.DamageNum.TotalDamageNum * num2);
		if (num3 <= 0)
		{
			return;
		}
		if (Config.ActionParamB.Count > 1)
		{
			int byIndex = Config.ActionParamB.GetByIndex(1);
			TargetFilterContext targetFilterContext = new TargetFilterContext(OwnerWorld, num, entityId);
			List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
			TargetFilterUtils.GetEntityWithFilterPrefab(OwnerWorld, byIndex, targetFilterContext, list);
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i] != null)
				{
					AddOrRemovePassive(OwnerWorld, list[i].ID, entityId, Config, isAdd, num3, ref executeParam);
				}
			}
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
		else
		{
			AddOrRemovePassive(OwnerWorld, num, entityId, Config, isAdd, num3, ref executeParam);
		}
	}

	private void AddOrRemovePassive(World world, uint targetEntityId, uint casterEntityId, SkillActionConfig Config, bool isAdd, int stack, ref FSkillActionExecuteParam executeParam)
	{
		switch (Config.ActionParamC.GetByIndex(0))
		{
		case 0:
			AddOrRemovePassiveByID(world, casterEntityId, targetEntityId, Config, isAdd, stack, ref executeParam);
			break;
		case 1:
			AddOrRemovePassiveByTag(world, casterEntityId, targetEntityId, Config, isAdd, stack, ref executeParam);
			break;
		}
	}

	private void AddOrRemovePassiveByTag(World world, uint targetEntityId, uint casterEntityId, SkillActionConfig Config, bool isAdd, int stack, ref FSkillActionExecuteParam executeParam)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent>();
		if (component == null)
		{
			return;
		}
		GamePlayTagContainerCfg obj = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		obj.AddTagListToContainer(world, Config.ActionParamA);
		EGamePlayTagMatchType byIndex = (EGamePlayTagMatchType)Config.ActionParamC.GetByIndex(1);
		bool isAggressive = Config.ActionParamD.GetByIndex(2) > 0;
		List<int> list = CollectionPool<List<int>, int>.Get();
		for (int i = 0; i < component.PassiveSkillComp.AllSkillList.Count; i++)
		{
			PassiveSkillBase passiveSkillBase = component.PassiveSkillComp.AllSkillList[i];
			if (passiveSkillBase.GetSkillCfg().PassiveGamePlayTagContainer.HasTagByMatchType(world, obj, byIndex))
			{
				list.Add(passiveSkillBase.SkillID);
			}
		}
		foreach (int item in list)
		{
			if (isAdd)
			{
				HandleAddSinglePassive(world, item, targetEntityId, casterEntityId, component, stack, isAggressive, ref executeParam);
			}
			else
			{
				HandleRemoveSinglePassive(world, item, targetEntityId, casterEntityId, component, stack, isAggressive, ref executeParam);
			}
		}
		CollectionPool<List<int>, int>.Release(list);
		CommonObjectPool.Instance().RecycleToPool(ref obj);
	}

	private void AddOrRemovePassiveByID(World world, uint targetEntityId, uint casterEntityId, SkillActionConfig Config, bool isAdd, int stack, ref FSkillActionExecuteParam executeParam)
	{
		Entity entity = world.GetEntity(targetEntityId);
		if (entity == null)
		{
			return;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent>();
		if (component == null)
		{
			return;
		}
		List<int> actionParamA = Config.ActionParamA;
		bool isAggressive = Config.ActionParamD.GetByIndex(2) > 0;
		foreach (int item in actionParamA)
		{
			if (item == executeParam.PassiveSkillBase?.SkillID)
			{
				Log.Error($"[AddOrRemovePassiveByDamageAction][exception] PassiveId:{item}] repeat add self!!! checkConfig!!!");
				break;
			}
			if (isAdd)
			{
				HandleAddSinglePassive(world, item, targetEntityId, casterEntityId, component, stack, isAggressive, ref executeParam);
			}
			else
			{
				HandleRemoveSinglePassive(world, item, targetEntityId, casterEntityId, component, stack, isAggressive, ref executeParam);
			}
		}
	}

	private void HandleAddSinglePassive(World world, int passiveId, uint targetEntityId, uint casterEntityId, PassiveSkillComponent passiveSkillComponent, int stack, bool isAggressive, ref FSkillActionExecuteParam executeParam)
	{
		bool flag = passiveSkillComponent.PassiveSkillComp.AllSkillDic.ContainsKey(passiveId);
		if (isAggressive || flag)
		{
			PassiveSkillFromParams fromParams = PassiveSkillFromParams.Default();
			fromParams.targetEntity = world.GetEntity(targetEntityId);
			fromParams.casterEntity = world.GetEntity(casterEntityId);
			fromParams.skillId = passiveId;
			fromParams.BDSource = executeParam.BDSource;
			fromParams.addStack = stack;
			fromParams.RankFactorThousand = executeParam.RankFactor.RankFactorThousand;
			PassiveSkillUtils.AddPassiveSkill(world, fromParams);
			if (!flag && executeParam.SkillActionExecuteWay == ESkillActionExecuteWay.PassiveSkill && executeParam.PassiveSkillBase != null && casterEntityId == targetEntityId)
			{
				executeParam.PassiveSkillBase.AddBindingPassiveId(passiveId);
			}
		}
	}

	private void HandleRemoveSinglePassive(World world, int passiveId, uint targetEntityId, uint casterEntityId, PassiveSkillComponent passiveSkillComponent, int stack, bool isAggressive, ref FSkillActionExecuteParam executeParam)
	{
		if (passiveSkillComponent.PassiveSkillComp.AllSkillDic.TryGetValue(passiveId, out PassiveSkillBase value))
		{
			if (!isAggressive && value.GetStack() <= stack)
			{
				stack = value.GetStack() - 1;
			}
			PassiveSkillUtils.RemovePassiveSKill(world, targetEntityId, casterEntityId, passiveId, stack, executeParam.BDSource);
		}
	}
}
