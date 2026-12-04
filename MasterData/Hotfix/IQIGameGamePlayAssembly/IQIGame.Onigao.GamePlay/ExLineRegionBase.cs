using System;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class ExLineRegionBase : ExRegionBase
{
	[SerializeField]
	[Range(0f, 360f)]
	private float _angle;

	[SerializeField]
	[Range(0f, 5f)]
	private float _length;

	[SerializeField]
	[Range(0f, 1f)]
	private float _width;

	[SerializeField]
	[Range(0f, 1f)]
	private float _fillProgress;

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

	public float Length
	{
		get
		{
			return _length;
		}
		set
		{
			_length = value;
		}
	}

	public float Width
	{
		get
		{
			return _width;
		}
		set
		{
			_width = value;
		}
	}

	public float FillProgress
	{
		get
		{
			return _fillProgress;
		}
		set
		{
			_fillProgress = Mathf.Clamp01(value);
		}
	}

	public Vector3 EndPosition
	{
		get
		{
			Vector3 position = transform.position;
			float f = (360f - (_angle - 90f)) % 360f / 360f * (float)Math.PI * 2f + (0f - transform.eulerAngles.y) * ((float)Math.PI / 180f);
			return position + new Vector3(Mathf.Cos(f) * _length, 0f, Mathf.Sin(f) * _length);
		}
	}

	public Vector3 WidthOffset => Vector3.Cross(EndPosition - transform.position, Vector3.up).normalized * _width * 0.5f;

	public Vector3 LeftHandSideStart => transform.position + WidthOffset;

	public Vector3 RightHandSideStart => transform.position - WidthOffset;

	public Vector3 LeftHandSideEnd => EndPosition + WidthOffset;

	public Vector3 RightHandSideEnd => EndPosition - WidthOffset;

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawLine(LeftHandSideStart, LeftHandSideEnd);
		Gizmos.DrawLine(RightHandSideStart, RightHandSideEnd);
	}
}
