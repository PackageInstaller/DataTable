using System.Collections.Generic;
using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckProperty)]
public class ConditionCheck_Property : ConditionCheckBase
{
	private int condition_CheckLogic;

	private List<int> propertyIDList;

	private float propertyNum;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		propertyIDList = initParam.ParamA;
		propertyNum = (float)initParam.ParamB.GetByIndex(0) * 0.001f;
		_ = propertyIDList.Count;
		_ = 0;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		bool result = false;
		int num = condition_CheckLogic;
		if (propertyIDList.Count <= 0)
		{
			return result;
		}
		if (world.GetEntity(targetId) == null)
		{
			return result;
		}
		float a = 0f;
		float num2 = 0f;
		float num3 = 0f;
		if (propertyIDList.Count == 1)
		{
			num2 = GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, (EPropertyEnum)propertyIDList[0]);
			a = num2;
		}
		else if (propertyIDList.Count == 2)
		{
			num2 = GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, (EPropertyEnum)propertyIDList[0]);
			num3 = GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, (EPropertyEnum)propertyIDList[1]);
			if (num3 == 0f)
			{
				return result;
			}
			a = num2 / num3;
		}
		switch (num)
		{
		case 0:
			if (BDUtils.ApproximatelyEqual(a, propertyNum))
			{
				result = true;
			}
			break;
		case 1:
			if (BDUtils.ApproximatelyLess(a, propertyNum))
			{
				result = true;
			}
			break;
		case 2:
			if (BDUtils.ApproximatelyGreater(a, propertyNum))
			{
				result = true;
			}
			break;
		}
		return result;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		propertyIDList = null;
		propertyNum = 0f;
	}
}
