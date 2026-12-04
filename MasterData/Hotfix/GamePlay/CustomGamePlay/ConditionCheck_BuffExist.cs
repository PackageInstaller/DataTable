using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckBuffExist)]
public class ConditionCheck_BuffExist : ConditionCheckBase
{
	private int condition_CheckLogic;

	private List<int> BuffIDList;

	private int checkCasterType;

	private int checkCasterSource;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		BuffIDList = initParam.ParamA;
		checkCasterType = initParam.ParamB.GetByIndex(0);
		checkCasterSource = initParam.ParamB.GetByIndex(1);
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		uint targetId2 = ConditionCheckBase.GetTargetId(world, checkCasterSource, context.SelfId, context.OpponentId, context.CasterId);
		Dictionary<int, BuffBase> buffInstanceDict = world.GetEntity(targetId).GetComponent<BuffComponent, Game>().AppendBuffData.buffInstanceDict;
		bool flag = condition_CheckLogic == 0;
		bool flag2 = false;
		for (int i = 0; i < BuffIDList.Count; i++)
		{
			if (!buffInstanceDict.TryGetValue(BuffIDList[i], out var value))
			{
				continue;
			}
			if (checkCasterType == 1)
			{
				if (value.casterEntityID != targetId2)
				{
					continue;
				}
			}
			else if (checkCasterType == 2 && value.casterEntityID == targetId2)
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
		BuffIDList = null;
		checkCasterType = 0;
		checkCasterSource = 0;
	}
}
