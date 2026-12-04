using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckEntityTag)]
public class ConditionCheck_EntityTag : ConditionCheckBase
{
	private int condition_CheckLogic;

	private List<int> entityTagList;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		entityTagList = initParam.ParamA;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		int type = condition_CheckLogic;
		return world.GetEntity(targetId)?.CheckTags((EGamePlayTagMatchType)type, entityTagList) ?? true;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		entityTagList = null;
	}
}
