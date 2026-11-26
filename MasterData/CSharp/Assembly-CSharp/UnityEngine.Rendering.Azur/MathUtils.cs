namespace UnityEngine.Rendering.Azur;

public static class MathUtils
{
	public static Vector3 RotateVector(Vector3 vec, Vector3 rot)
	{
		rot.x *= -1f;
		rot.y *= -1f;
		return Quaternion.Euler(rot) * vec;
	}

	public static Vector3 RotateAroundAxis(Vector3 vector, float angleDeg, Vector3 axis)
	{
		return Quaternion.AngleAxis(angleDeg, axis) * vector;
	}

	public static float MapRangeClamped(float v, float inMin, float inMax, float outMin, float outMax)
	{
		v = Mathf.Clamp(v, inMin, inMax);
		v = Mathf.InverseLerp(inMin, inMax, v);
		return Mathf.Lerp(outMin, outMax, v);
	}

	public static float MapRangeNoClamp(float v, float inMin, float inMax, float outMin, float outMax)
	{
		v = Mathf.InverseLerp(inMin, inMax, v);
		return Mathf.Lerp(outMin, outMax, v);
	}

	public static float Fraction(float v)
	{
		return v - (float)Mathf.FloorToInt(v);
	}

	public static Vector3 RoatetFromXVector(Vector3 vec)
	{
		float y = Mathf.Atan2(vec.x, vec.z) * 57.29578f;
		float num = Mathf.Atan2(vec.y, Mathf.Sqrt(vec.z * vec.z + vec.x * vec.x)) * 57.29578f;
		int num2 = 0;
		return new Vector3(0f - num, y, -num2);
	}

	public static uint HashSeed(uint seed)
	{
		seed = seed ^ 0x3D ^ (seed >> 16);
		seed *= 9;
		seed ^= seed >> 4;
		seed *= 668265261;
		seed ^= seed >> 15;
		return seed;
	}

	public static float HashByPos(Vector3 pos)
	{
		pos *= 0.1f;
		pos += new Vector3(0.2f, 0.1f, 0.3f);
		pos *= 1000f;
		pos.x %= 1000f;
		pos.y %= 1000f;
		pos.z %= 1000f;
		return (float)HashSeed((uint)Mathf.Abs(pos.x + pos.z)) / 4.2949673E+09f;
	}
}
