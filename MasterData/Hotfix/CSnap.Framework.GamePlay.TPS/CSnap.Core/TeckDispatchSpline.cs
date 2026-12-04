using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay;
using Dreamteck.Splines;
using UnityEngine;

namespace CSnap.Core;

public class TeckDispatchSpline : IDispatchSpline
{
	public SplineType _Type;

	[HideInInspector]
	public int _IntParam;

	[HideInInspector]
	public bool _BoolParam;

	[HideInInspector]
	public bool _BoolParam2;

	private World CacheWorld;

	private SplineComputer _spline;

	public override object Spline
	{
		get
		{
			if (_spline == null)
			{
				_spline = GetComponent<SplineComputer>();
			}
			return _spline;
		}
		protected set
		{
			_spline = (SplineComputer)value;
		}
	}

	public void Register(World world)
	{
		CacheWorld = world;
		if (Spline != null)
		{
			_spline.RebuildImmediate();
			AIDispatchUtility.RegisterSpline(world, this);
		}
	}

	public void Unregister(World world)
	{
		AIDispatchUtility.UnregisterSpline(world, this);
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
