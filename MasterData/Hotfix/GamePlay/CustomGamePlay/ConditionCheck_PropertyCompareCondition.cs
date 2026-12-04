using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckPropertyCompareCondition)]
public class ConditionCheck_PropertyCompareCondition : ConditionCheckBase
{
	private int condition_CheckLogic;

	private int conditionPropertyId;

	private int valueA;

	private int valueB;

	private int valueAType;

	private int valueBType;

	private int calculateType;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		conditionPropertyId = initParam.ParamA.GetByIndex(0);
		valueA = initParam.ParamA.GetByIndex(1);
		valueB = initParam.ParamA.GetByIndex(2);
		valueAType = initParam.ParamA.GetByIndex(3);
		valueBType = initParam.ParamA.GetByIndex(4);
		calculateType = initParam.ParamA.GetByIndex(5);
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		int num = condition_CheckLogic;
		float num2 = ((valueAType == 0) ? ((float)valueA / 1000f) : GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, (EPropertyEnum)valueA));
		float num3 = ((valueBType == 0) ? ((float)valueB / 1000f) : GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, (EPropertyEnum)valueB));
		float b = 0f;
		if (calculateType == 0)
		{
			b = num2 + num3;
		}
		else if (calculateType == 1)
		{
			b = num2 - num3;
		}
		else if (calculateType == 2)
		{
			b = num2 * num3;
		}
		else if (calculateType == 3)
		{
			b = num2 / num3;
		}
		float finalPropertyValue = GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, (EPropertyEnum)conditionPropertyId);
		return num switch
		{
			0 => BDUtils.ApproximatelyEqual(finalPropertyValue, b), 
			1 => BDUtils.ApproximatelyLess(finalPropertyValue, b), 
			2 => BDUtils.ApproximatelyGreater(finalPropertyValue, b), 
			_ => true, 
		};
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		conditionPropertyId = 0;
		valueA = 0;
		valueB = 0;
		valueAType = 0;
		valueBType = 0;
		calculateType = 0;
	}
}
