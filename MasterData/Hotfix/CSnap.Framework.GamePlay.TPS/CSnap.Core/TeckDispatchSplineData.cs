using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;
using Dreamteck.Splines;

namespace CSnap.Core;

public class TeckDispatchSplineData : IDispatchSpline
{
	private void Awake()
	{
		Spline = GetComponent<SplineComputer>();
	}

	public override void GetPointList(List<float3> _receiveList)
	{
		SplineComputer splineComputer = Spline as SplineComputer;
		if (!(null == splineComputer))
		{
			for (int i = 0; i < splineComputer.GetPointCount(); i++)
			{
				_receiveList.Add(splineComputer.GetPointPosition(i).ToFloat3());
			}
		}
	}
}
