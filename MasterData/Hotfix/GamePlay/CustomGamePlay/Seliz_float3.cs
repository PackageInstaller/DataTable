using CSnap.Math;

namespace CustomGamePlay;

public struct Seliz_float3
{
	public float x;

	public float y;

	public float z;

	public float3 ToFloat3()
	{
		return new float3(x, y, z);
	}

	public Seliz_float3(float _x, float _y, float _z)
	{
		x = _x;
		y = _y;
		z = _z;
	}

	public Seliz_float3()
	{
		this = default;
	}
}
