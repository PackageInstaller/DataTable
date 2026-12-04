using UnityEngine;

namespace CSnap.Client;

public class Parabola3D
{
	private V3 start;

	private V3 end;

	private V3 direction;

	private float a;

	private float b;

	private float c;

	private float totalDistance;

	public Parabola3D(Vector3 p1, Vector3 p2, float height)
	{
		Init(new V3(p1.x, p1.y, p1.z), new V3(p2.x, p2.y, p2.z), height);
	}

	public Parabola3D(V3 p1, V3 p2, float height)
	{
		Init(p1, p2, height);
	}

	public void Init(V3 p1, V3 p2, float height)
	{
		start = p1;
		end = p2;
		V3 v = end - start;
		totalDistance = v.Length();
		direction = v.Normalize();
		if (totalDistance != 0f)
		{
			float num = totalDistance / 2f;
			float num2 = start.Y + height;
			a = (start.Y + end.Y - 2f * num2) / (num * num);
			b = -2f * a * num;
			c = start.Y;
		}
	}

	public V3 GetPoint(float x)
	{
		if (totalDistance == 0f)
		{
			return end;
		}
		if (x < 0f)
		{
			x = 0f;
		}
		if (x > totalDistance)
		{
			x = totalDistance;
		}
		float num = a * x * x + b * x + c;
		return start + direction * x + new V3(0f, num - start.Y, 0f);
	}
}
