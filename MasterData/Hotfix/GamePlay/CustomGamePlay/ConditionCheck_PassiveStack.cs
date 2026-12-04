using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckPassiveStack)]
public class ConditionCheck_PassiveStack : ConditionCheckBase
{
	private int condition_CheckLogic;

	private List<int> passiveIDList;

	private List<int> passiveCheckStackList;

	private int checkCasterType;

	private int checkCasterSource;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		passiveIDList = initParam.ParamA;
		passiveCheckStackList = initParam.ParamB;
		checkCasterType = initParam.ParamB.GetByIndex(passiveIDList.Count);
		checkCasterSource = initParam.ParamB.GetByIndex(passiveIDList.Count + 1);
		_ = passiveIDList.Count;
		_ = passiveCheckStackList.Count;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		if (passiveIDList.Count != passiveCheckStackList.Count)
		{
			return false;
		}
		uint targetId2 = ConditionCheckBase.GetTargetId(world, checkCasterSource, context.SelfId, context.OpponentId, context.CasterId);
		Entity entity = world.GetEntity(targetId);
		if (entity == null)
		{
			return false;
		}
		PassiveSkillComponent component = entity.GetComponent<PassiveSkillComponent, Game>();
		if (component == null)
		{
			return false;
		}
		bool result = true;
		int num = condition_CheckLogic;
		for (int i = 0; i < passiveIDList.Count; i++)
		{
			int key = passiveIDList[i];
			int num2 = 0;
			uint num3 = 0u;
			if (component.PassiveSkillComp.AllSkillDic.TryGetValue(key, out PassiveSkillBase value))
			{
				num2 = value.GetStack();
				num3 = value.GetCasterId();
			}
			if (num == 0)
			{
				if (num2 != passiveCheckStackList[i])
				{
					result = false;
					break;
				}
			}
			else if (num == 1)
			{
				if (num2 >= passiveCheckStackList[i])
				{
					result = false;
					break;
				}
			}
			else if (num == 2 && num2 <= passiveCheckStackList[i])
			{
				result = false;
				break;
			}
			if (checkCasterType == 1)
			{
				if (num3 != targetId2)
				{
					result = false;
					break;
				}
			}
			else if (checkCasterType == 2 && num3 == targetId2)
			{
				result = false;
				break;
			}
		}
		return result;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		passiveIDList = null;
		passiveCheckStackList = null;
		checkCasterType = 0;
		checkCasterSource = 0;
	}
}
