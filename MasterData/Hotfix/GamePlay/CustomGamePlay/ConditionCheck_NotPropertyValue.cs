using System.Collections.Generic;
using CSnap.Core;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckNotPropertyValue)]
public class ConditionCheck_NotPropertyValue : ConditionCheckBase
{
	private int condition_CheckLogic;

	private List<int> paramA;

	private List<int> paramB;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		paramA = initParam.ParamA;
		paramB = initParam.ParamB;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		bool result = false;
		if (world.GetEntity(targetId) == null)
		{
			return result;
		}
		if (paramA.Count != 1 && paramA.Count != 3)
		{
			return result;
		}
		float a = 0f;
		float finalNotPropertyValue = NotPropertyValueUtil.GetFinalNotPropertyValue(world, targetId, (ENotPropertyEnum)paramA[0], out var foundSuccess);
		if (!foundSuccess)
		{
			return result;
		}
		if (paramA.Count == 1)
		{
			a = finalNotPropertyValue;
		}
		else if (paramA.Count == 3)
		{
			float finalNotPropertyValue2 = NotPropertyValueUtil.GetFinalNotPropertyValue(world, targetId, (ENotPropertyEnum)paramA[1], out var foundSuccess2);
			if (!foundSuccess2)
			{
				return result;
			}
			if (paramA[2] == 0)
			{
				a = finalNotPropertyValue + finalNotPropertyValue2;
			}
			else if (paramA[2] == 1)
			{
				a = finalNotPropertyValue - finalNotPropertyValue2;
			}
			else if (paramA[2] == 2)
			{
				a = finalNotPropertyValue * finalNotPropertyValue2;
			}
			else
			{
				if (paramA[2] != 3)
				{
					return result;
				}
				if (finalNotPropertyValue2 == 0f)
				{
					return result;
				}
				a = finalNotPropertyValue / finalNotPropertyValue2;
			}
		}
		if (paramB.Count <= 0)
		{
			return result;
		}
		float b = (float)paramB[0] * 0.001f;
		if (condition_CheckLogic == 0)
		{
			return BDUtils.ApproximatelyEqual(a, b);
		}
		if (condition_CheckLogic == 1)
		{
			return BDUtils.ApproximatelyLess(a, b);
		}
		if (condition_CheckLogic == 2)
		{
			return BDUtils.ApproximatelyGreater(a, b);
		}
		if (condition_CheckLogic == 3)
		{
			return !BDUtils.ApproximatelyEqual(a, b);
		}
		return result;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		paramA = null;
		paramB = null;
	}
}
