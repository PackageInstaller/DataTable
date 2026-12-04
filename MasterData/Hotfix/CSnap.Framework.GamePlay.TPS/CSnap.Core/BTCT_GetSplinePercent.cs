using CustomGamePlay;
using Dreamteck.Splines;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("Bot 分线百分比", 0)]
[Description("当前AI分线行走部分是否超过参数百分比")]
[Category("行为树/Bot")]
public class BTCT_GetSplinePercent : BT_ConditionTask
{
	public BBParameter<int> SplineIndex;

	[Header("取值范围0到1")]
	public BBParameter<float> Percent;

	protected override bool OnCheck()
	{
		SplineComputer splineComputer = AIDispatchUtility.GetSpline(Context.AttachedEntityWorld, SplineIndex.value)?.Spline as SplineComputer;
		if (splineComputer == null)
		{
			return false;
		}
		TransformPositionComponent component = Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>();
		if (component == null)
		{
			return false;
		}
		return splineComputer.Project(component.LogicPosition.ToVector3()).percent >= (double)Percent.value;
	}
}
