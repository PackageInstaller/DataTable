using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class ExArcRegionBase : ExRegionBase
{
	[SerializeField]
	[Range(0f, 360f)]
	private float _arc = 30f;

	[SerializeField]
	private float _angle;

	[SerializeField]
	private float _radius = 5f;

	public float Arc
	{
		get
		{
			return _arc;
		}
		set
		{
			_arc = value;
		}
	}

	public float Angle
	{
		get
		{
			return _angle;
		}
		set
		{
			_angle = value;
		}
	}

	public float Radius
	{
		get
		{
			return _radius;
		}
		set
		{
			_radius = value;
		}
	}

	public virtual float LeftAngle => _angle + transform.eulerAngles.y - _arc / 2f;

	public virtual float RightAngle => _angle + transform.eulerAngles.y + _arc / 2f;

	public Vector3 LeftEndPosition => new Vector3(Mathf.Sin(LeftAngle * ((float)Math.PI / 180f)), 0f, Mathf.Cos(LeftAngle * ((float)Math.PI / 180f))) * _radius;

	public Vector3 RightEndPosition => new Vector3(Mathf.Sin(RightAngle * ((float)Math.PI / 180f)), 0f, Mathf.Cos(RightAngle * ((float)Math.PI / 180f))) * _radius;
}
