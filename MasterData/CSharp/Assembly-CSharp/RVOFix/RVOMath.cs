using System.Runtime.InteropServices;
using Lens.Gameplay.Modules.BigWorld;

namespace RVOFix;

[StructLayout(LayoutKind.Sequential, Size = 1)]
public struct RVOMath
{
	public static MyFloat abs(Vector2 vector)
	{
		return sqrt(absSq(vector));
	}

	public static MyFloat absSq(Vector2 vector)
	{
		return vector * vector;
	}

	public static Vector2 normalize(Vector2 vector)
	{
		return vector / abs(vector);
	}

	internal static MyFloat det(Vector2 vector1, Vector2 vector2)
	{
		return vector1.x_ * vector2.y_ - vector1.y_ * vector2.x_;
	}

	internal static MyFloat distSqPointLineSegment(Vector2 vector1, Vector2 vector2, Vector2 vector3)
	{
		MyFloat myFloat = (vector3 - vector1) * (vector2 - vector1) / absSq(vector2 - vector1);
		if (myFloat < MyFloat.Zero)
		{
			return absSq(vector3 - vector1);
		}
		if (myFloat > MyFloat.One)
		{
			return absSq(vector3 - vector2);
		}
		return absSq(vector3 - (vector1 + myFloat * (vector2 - vector1)));
	}

	internal static MyFloat fabs(MyFloat scalar)
	{
		return MyMath.Abs(scalar);
	}

	internal static MyFloat leftOf(Vector2 a, Vector2 b, Vector2 c)
	{
		return det(a - c, b - a);
	}

	internal static MyFloat sqr(MyFloat scalar)
	{
		return scalar * scalar;
	}

	internal static MyFloat sqrt(MyFloat scalar)
	{
		return MyMath.Sqrt(scalar);
	}
}
