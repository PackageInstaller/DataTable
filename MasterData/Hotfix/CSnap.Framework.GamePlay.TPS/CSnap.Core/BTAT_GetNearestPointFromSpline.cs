using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Dreamteck.Splines;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("获取巡逻线(兵线)最近点", 0)]
[Category("行为树/移动")]
public class BTAT_GetNearestPointFromSpline : BT_ActionTask
{
	[Name("最近点", 0)]
	public BBParameter<Vector3> Point;

	protected override void OnExecute()
	{
		base.OnExecute();
		int patrolSplineIndex = Context.OwnerEntity.GetComponent<AIDispatchComponent>().PatrolSplineIndex;
		SplineComputer splineComputer = AIDispatchUtility.GetSpline(Context.AttachedEntityWorld, patrolSplineIndex)?.Spline as SplineComputer;
		if (splineComputer == null)
		{
			Point.value = GetLogicPosition().ToVector3();
			EndAction(success: false);
			return;
		}
		Vector3 worldPoint = (Context.EntityActor as TPSBaseEntityActor).GetPosition().ToVector3();
		SplineSample splineSample = splineComputer.Project(worldPoint);
		if (Context.Agent.SamplePosition(splineSample.position.ToFloat3(), out var samplePosition))
		{
			Point.value = samplePosition.ToVector3();
			EndAction(success: true);
		}
		else
		{
			Point.value = GetLogicPosition().ToVector3();
			EndAction(success: false);
		}
	}

	private float3 GetLogicPosition()
	{
		return Context.OwnerEntity.GetComponent<TransformPositionComponent, Game>().LogicPosition;
	}
}
