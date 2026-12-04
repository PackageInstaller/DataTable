using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckPassiveExist)]
public class ConditionCheck_PassiveExist : ConditionCheckBase
{
	private int condition_CheckLogic;

	private List<int> PassiveIDList;

	private int checkCasterType;

	private int checkCasterSource;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		PassiveIDList = initParam.ParamA;
		checkCasterType = initParam.ParamB.GetByIndex(0);
		checkCasterSource = initParam.ParamB.GetByIndex(1);
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		uint targetId2 = ConditionCheckBase.GetTargetId(world, checkCasterSource, context.SelfId, context.OpponentId, context.CasterId);
		if (world.GetEntity(targetId) == null || world.GetEntity(targetId).GetComponent<PassiveSkillComponent, Game>() == null)
		{
			return false;
		}
		Dictionary<int, PassiveSkillBase> allSkillDic = world.GetEntity(targetId).GetComponent<PassiveSkillComponent, Game>().PassiveSkillComp.AllSkillDic;
		bool flag = condition_CheckLogic == 0;
		bool flag2 = false;
		for (int i = 0; i < PassiveIDList.Count; i++)
		{
			if (!allSkillDic.TryGetValue(PassiveIDList[i], out var value))
			{
				continue;
			}
			if (checkCasterType == 1)
			{
				if (value.GetCasterId() != targetId2)
				{
					continue;
				}
			}
			else if (checkCasterType == 2 && value.GetCasterId() == targetId2)
			{
				continue;
			}
			flag2 = true;
			break;
		}
		return flag == flag2;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		PassiveIDList = null;
		checkCasterType = 0;
		checkCasterSource = 0;
	}
}
