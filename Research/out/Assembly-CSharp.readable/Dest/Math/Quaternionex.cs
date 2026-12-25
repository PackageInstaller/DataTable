namespace Dest.Math;

public static class Quaternionex
{
	public static Quaternion DeltaTo(this Quaternion p1, Quaternion p2)
	{
		return p2 * Quaternion.Inverse(p1);
	}

	public static string ToStringEx(this Quaternion p1)
	{
		return $"[{p1.x.ToString()}, {p1.y.ToString()}, {p1.z.ToString()}, {p1.w.ToString()}]";
	}

	public static double GetRotationDouble(uint p1)
	{
		return p1 * 360 / 65535;
	}

	public static ushort GetRotationUInt16(double p1)
	{
		return (ushort)(p1 * 65535.0 / 360.0);
	}
}
