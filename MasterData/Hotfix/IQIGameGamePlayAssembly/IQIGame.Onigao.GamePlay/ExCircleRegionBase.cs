using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public abstract class ExCircleRegionBase : ExRegionBase
{
	[SerializeField]
	private Vector2 _offset;

	[SerializeField]
	private float _radius;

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

	public Vector2 Offset
	{
		get
		{
			return _offset;
		}
		set
		{
			_offset = value;
		}
	}
}
