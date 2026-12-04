using UnityEngine;

namespace CSnap.Client;

public static class MathExtension
{
	public static Vector2 Clamp(this ref Vector2 self, ref Vector2 other, float smooth, bool constrainToZeroOne = false)
	{
		if (constrainToZeroOne)
		{
			smooth = Mathf.Clamp01(smooth);
		}
		self.x += (other.x - self.x) * smooth;
		self.y += (other.y - self.y) * smooth;
		return self;
	}

	public static Vector3 Lerp(this Vector3 self, ref Vector3 other, float t)
	{
		return new Vector3
		{
			x = Mathf.Lerp(self.x, other.x, t),
			y = Mathf.Lerp(self.y, other.y, t),
			z = Mathf.Lerp(self.z, other.z, t)
		};
	}

	public static Vector3 SafeNormal(this Vector3 self, float Tolerance = 1E-08f)
	{
		float num = self.x * self.x + self.y * self.y + self.z * self.z;
		if (num == 1f)
		{
			return self;
		}
		if (num < Tolerance)
		{
			return Vector3.zero;
		}
		float num2 = 1f / Mathf.Sqrt(num);
		return new Vector3(self.x * num2, self.y * num2, self.z * num2);
	}
}
