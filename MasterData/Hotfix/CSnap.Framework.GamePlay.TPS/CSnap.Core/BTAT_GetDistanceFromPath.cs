using CustomGamePlay;
using Dreamteck.Splines;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using UnityEngine;

namespace CSnap.Core;

[Name("获取兵线距离", 0)]
[Category("行为树/移动")]
public class BTAT_GetDistanceFromPath : BT_ActionTask
{
	public BBParameter<float> Distance;

	protected override void OnExecute()
	{
		base.OnExecute();
		int patrolSplineIndex = Context.OwnerEntity.GetComponent<AIDispatchComponent>().PatrolSplineIndex;
		SplineComputer splineComputer = AIDispatchUtility.GetSpline(Context.AttachedEntityWorld, patrolSplineIndex)?.Spline as SplineComputer;
		if (splineComputer == null)
		{
			EndAction(success: false);
			return;
		}
		Vector3 position = Context.EntityActor.transform.position;
		SplineSample splineSample = splineComputer.Project(position);
		if (Context.Agent.SamplePosition(splineSample.position.ToFloat3(), out var samplePosition))
		{
			Distance.value = (samplePosition.ToVector3() - position).magnitude;
			EndAction(success: true);
		}
		else
		{
			EndAction(success: false);
		}
	}
}
