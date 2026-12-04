using CSnap.Math;
using CustomGamePlay;
using Dreamteck.Splines;
using Entitas;
using NodeCanvas.Framework;
using ParadoxNotion.Design;

namespace CSnap.Core;

[Name("获取目标到兵线的距离", 0)]
[Category("行为树/条件")]
[Description("检测目标与兵线的距离是否小于设定值")]
public class BTCT_GetDistanceFromLine : BT_ConditionTask
{
	public BBParameter<int> TargetId;

	public BBParameter<float> Distance;

	protected override bool OnCheck()
	{
		int patrolSplineIndex = Context.OwnerEntity.GetComponent<AIDispatchComponent>().PatrolSplineIndex;
		SplineComputer splineComputer = AIDispatchUtility.GetSpline(Context.AttachedEntityWorld, patrolSplineIndex)?.Spline as SplineComputer;
		if (splineComputer == null)
		{
			return false;
		}
		Entity entity = Context.AttachedEntityWorld.GetEntity((uint)TargetId.value);
		if (entity == null)
		{
			return false;
		}
		float3 logicPos = PawnUtil.GetCombatActor(entity).GetLogicPos();
		SplineSample splineSample = splineComputer.Project(logicPos.ToVector3());
		float num = float.MaxValue;
		if (Context.Agent.SamplePosition(splineSample.position.ToFloat3(), out var samplePosition))
		{
			num = math.distance(logicPos, samplePosition);
		}
		return num <= Distance.value;
	}
}
