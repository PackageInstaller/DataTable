using System.Globalization;
using Lens.Gameplay.Modules.BigWorld;

namespace RVOFix;

public struct Vector2(MyFloat x, MyFloat y)
{
	internal MyFloat x_ = x;

	internal MyFloat y_ = y;

	public override string ToString()
	{
		return "(" + x_.ToFloat().ToString(new CultureInfo("").NumberFormat) + "," + y_.ToFloat().ToString(new CultureInfo("").NumberFormat) + ")";
	}

	public MyFloat x()
	{
		return x_;
	}

	public MyFloat y()
	{
		return y_;
	}

	public static MyFloat operator *(Vector2 vector1, Vector2 vector2)
	{
		return vector1.x_ * vector2.x_ + vector1.y_ * vector2.y_;
	}

	public static Vector2 operator *(MyFloat scalar, Vector2 vector)
	{
		return vector * scalar;
	}

	public static Vector2 operator *(Vector2 vector, MyFloat scalar)
	{
		return new Vector2(vector.x_ * scalar, vector.y_ * scalar);
	}

	public static Vector2 operator /(Vector2 vector, MyFloat scalar)
	{
		return new Vector2(vector.x_ / scalar, vector.y_ / scalar);
	}

	public static Vector2 operator +(Vector2 vector1, Vector2 vector2)
	{
		return new Vector2(vector1.x_ + vector2.x_, vector1.y_ + vector2.y_);
	}

	public static Vector2 operator -(Vector2 vector1, Vector2 vector2)
	{
		return new Vector2(vector1.x_ - vector2.x_, vector1.y_ - vector2.y_);
	}

	public static Vector2 operator -(Vector2 vector)
	{
		return new Vector2(-vector.x_, -vector.y_);
	}
}
