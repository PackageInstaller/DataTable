using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckTargetFilter)]
public class ConditionCheck_TargetFilter : ConditionCheckBase
{
	private int condition_CheckLogic;

	private int targetFilterId;

	private int conditionNum;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		targetFilterId = initParam.ParamA.GetByIndex(0);
		conditionNum = initParam.ParamA.GetByIndex(1);
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		int num = condition_CheckLogic;
		TargetFilterContext targetFilterContext = new TargetFilterContext(world, targetId, context.SelfId);
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		TargetFilterUtils.GetEntityWithFilterPrefab(world, targetFilterId, targetFilterContext, list);
		bool result = false;
		switch (num)
		{
		case 0:
			result = list.Count == conditionNum;
			break;
		case 1:
			result = list.Count < conditionNum;
			break;
		case 2:
			result = list.Count > conditionNum;
			break;
		}
		CollectionPool<List<Entity>, Entity>.Release(list);
		return result;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		targetFilterId = 0;
		conditionNum = 0;
	}
}
