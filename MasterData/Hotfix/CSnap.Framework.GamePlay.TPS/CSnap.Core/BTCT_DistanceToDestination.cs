using CSnap.Math;
using CustomGamePlay;
using Dreamteck.Splines;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("是否到达巡逻终点", 0)]
[Category("行为树/移动")]
public class BTCT_DistanceToDestination : BT_ConditionTask
{
	public BBParameter<float> Distance;

	protected override bool OnCheck()
	{
		int patrolSplineIndex = Context.OwnerEntity.GetComponent<AIDispatchComponent>().PatrolSplineIndex;
		IDispatchSpline spline = AIDispatchUtility.GetSpline(Context.AttachedEntityWorld, patrolSplineIndex);
		if (spline == null)
		{
			return false;
		}
		Vector3 v = (spline.Spline as SplineComputer).EvaluatePosition(1.0);
		if (Context.Agent.SamplePosition(v.ToFloat3(), out var samplePosition))
		{
			return math.distance((Context.EntityActor as ITransformView).GetAvatarPosition(), samplePosition) <= Distance.value;
		}
		return false;
	}
}
