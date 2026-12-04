using CSnap.Core;
using cfg.common;

namespace CustomGamePlay;

[ConditionCheck(EConditionCheckType.CheckHealth)]
public class ConditionCheck_Health : ConditionCheckBase
{
	private int condition_CheckLogic;

	private float healthRate;

	protected override void OnInit(World world, ConditionCheckInitParam initParam)
	{
		condition_CheckLogic = initParam.CheckLogic;
		healthRate = (float)initParam.ParamA.GetByIndex(0) * 0.001f;
	}

	protected override bool OnCheckCondition(World world, uint targetId, ConditionCheckContext context, int depth)
	{
		float a = GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.Health) / GamePlayStaticUtils.GetFinalPropertyValue(world, targetId, EPropertyEnum.MaxHealth);
		if (condition_CheckLogic == 0)
		{
			return BDUtils.ApproximatelyEqual(a, healthRate);
		}
		if (condition_CheckLogic == 1)
		{
			return BDUtils.ApproximatelyLess(a, healthRate);
		}
		if (condition_CheckLogic == 2)
		{
			return BDUtils.ApproximatelyGreater(a, healthRate);
		}
		return true;
	}

	protected override void OnReset()
	{
		condition_CheckLogic = 0;
		healthRate = 0f;
	}
}
