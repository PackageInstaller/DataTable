using System.Collections.Generic;
using CSnap.Math;
using UnityEngine;

namespace CustomGamePlay;

public class IDispatchSpline : MonoBehaviour
{
	public int MinRole;

	public int MaxRole;

	public int Index;

	public virtual object? Spline { get; protected set; }

	public string GetSplineName()
	{
		return name;
	}

	public virtual void GetPointList(List<float3> _receiveList)
	{
	}
}
