namespace Dest.Math;

public static class Quaternionex
{
	public static Quaternion DeltaTo(this Quaternion _1, Quaternion _1)
	{
		return _1 * Quaternion.Inverse(_1);
	}

	public static string ToStringEx(this Quaternion _1)
	{
		return $"[{_1.x.ToString()}, {_1.y.ToString()}, {_1.z.ToString()}, {_1.w.ToString()}]";
	}

	public static double GetRotationDouble(uint _1)
	{
		return _1 * 360 / 65535;
	}

	public static ushort GetRotationUInt16(double _1)
	{
		return (ushort)(_1 * 65535.0 / 360.0);
	}
}
