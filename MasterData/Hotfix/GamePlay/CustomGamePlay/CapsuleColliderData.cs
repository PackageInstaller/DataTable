namespace CustomGamePlay;

public class CapsuleColliderData
{
	public bool IsTrigger;

	public Seliz_float3 Center;

	public float Radius;

	public float Height;

	public int Direction;

	public CapsuleColliderData()
	{
	}

	public CapsuleColliderData(bool _isTrigger, Seliz_float3 _center, float _radius, float _height, int _direction)
	{
		IsTrigger = _isTrigger;
		Center = _center;
		Radius = _radius;
		Height = _height;
		Direction = _direction;
	}
}
