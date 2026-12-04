using CSnap.Math;

namespace CustomGamePlay;

public struct Seliz_float2
{
	public float x;

	public float z;

	public float2 ToFloat2()
	{
		return new float2(x, z);
	}

	public Seliz_float2(float _x, float _z)
	{
		x = _x;
		z = _z;
	}

	public Seliz_float2()
	{
		this = default;
	}
}
