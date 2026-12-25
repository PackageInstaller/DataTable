using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class CatmullRom
{
	public static Vector3 _0024SQb(Vector2[] p1, float p2)
	{
		Vector2[] array = new Vector2[p1.Length + 2];
		array[0] = p1[0];
		array[array.Length - 1] = p1[p1.Length - 1];
		for (int i = 0; i < p1.Length; i++)
		{
			array[i + 1] = p1[i];
		}
		return _0024TQb(array, p2);
	}

	public static Vector3 _0024tQb(Vector3[] p1, float p2)
	{
		Vector3[] array = new Vector3[p1.Length + 2];
		array[0] = p1[0];
		array[array.Length - 1] = p1[p1.Length - 1];
		for (int i = 0; i < p1.Length; i++)
		{
			array[i + 1] = p1[i];
		}
		return _0024uQb(array, p2);
	}

	public static Vector3 _0024TQb(Vector2[] p1, float p2)
	{
		int num = p1.Length - 3;
		int num2 = Mathf.Min(Mathf.FloorToInt(p2 * (float)num), num - 1);
		float num3 = p2 * (float)num - (float)num2;
		Vector2 vector = p1[num2];
		Vector2 vector2 = p1[num2 + 1];
		Vector2 vector3 = p1[num2 + 2];
		Vector2 vector4 = p1[num2 + 3];
		return 0.5f * ((-vector + 3f * vector2 - 3f * vector3 + vector4) * (num3 * num3 * num3) + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * (num3 * num3) + (-vector + vector3) * num3 + 2f * vector2);
	}

	public static Vector3 _0024uQb(Vector3[] p1, float p2)
	{
		int num = p1.Length - 3;
		int num2 = Mathf.Min(Mathf.FloorToInt(p2 * (float)num), num - 1);
		float num3 = p2 * (float)num - (float)num2;
		Vector3 vector = p1[num2];
		Vector3 vector2 = p1[num2 + 1];
		Vector3 vector3 = p1[num2 + 2];
		Vector3 vector4 = p1[num2 + 3];
		return 0.5f * ((-vector + 3f * vector2 - 3f * vector3 + vector4) * (num3 * num3 * num3) + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * (num3 * num3) + (-vector + vector3) * num3 + 2f * vector2);
	}
}
