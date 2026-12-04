using System.Collections.Generic;
using CSnap.Core;
using Entitas;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckMoveState)]
public class ConditionCheck_MoveState : ConditionCheckBase
{
	private int condition_CheckLogic;

	private List<int> moveStateList;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		moveStateList = initParam.ParamA;
		_ = moveStateList.Count;
		_ = 0;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		if (moveStateList.Count <= 0)
		{
			return false;
		}
		int num = condition_CheckLogic;
		Entity entity = world.GetEntity(targetId);
		if (entity == null)
		{
			return false;
		}
		bool result = false;
		byte? b = entity.GetComponent<MovementFSMComponent, Game>()?.CurrentState;
		for (int i = 0; i < moveStateList.Count; i++)
		{
			int num2 = moveStateList[0];
			switch (num)
			{
			case 0:
				if (num2 - 100 != b)
				{
					continue;
				}
				result = true;
				break;
			case 1:
				result = true;
				if (num2 - 100 != b)
				{
					continue;
				}
				result = false;
				break;
			default:
				continue;
			}
			break;
		}
		return result;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		moveStateList = null;
	}
}
