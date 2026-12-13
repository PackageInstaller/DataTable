using UnityEngine;

namespace BlackJack.ProjectU.Common;

public class CatmullRom
{
	public static Vector3 _0024Hqb(Vector2[] _1, float _1)
	{
		Vector2[] array = new Vector2[_1.Length + 2];
		array[0] = _1[0];
		array[array.Length - 1] = _1[_1.Length - 1];
		for (int i = 0; i < _1.Length; i++)
		{
			array[i + 1] = _1[i];
		}
		return _0024Iqb(array, _1);
	}

	public static Vector3 _0024iqb(Vector3[] _1, float _1)
	{
		Vector3[] array = new Vector3[_1.Length + 2];
		array[0] = _1[0];
		array[array.Length - 1] = _1[_1.Length - 1];
		for (int i = 0; i < _1.Length; i++)
		{
			array[i + 1] = _1[i];
		}
		return _0024jqb(array, _1);
	}

	public static Vector3 _0024Iqb(Vector2[] _1, float _1)
	{
		int num = _1.Length - 3;
		int num2 = Mathf.Min(Mathf.FloorToInt(_1 * (float)num), num - 1);
		float num3 = _1 * (float)num - (float)num2;
		Vector2 vector = _1[num2];
		Vector2 vector2 = _1[num2 + 1];
		Vector2 vector3 = _1[num2 + 2];
		Vector2 vector4 = _1[num2 + 3];
		return 0.5f * ((-vector + 3f * vector2 - 3f * vector3 + vector4) * (num3 * num3 * num3) + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * (num3 * num3) + (-vector + vector3) * num3 + 2f * vector2);
	}

	public static Vector3 _0024jqb(Vector3[] _1, float _1)
	{
		int num = _1.Length - 3;
		int num2 = Mathf.Min(Mathf.FloorToInt(_1 * (float)num), num - 1);
		float num3 = _1 * (float)num - (float)num2;
		Vector3 vector = _1[num2];
		Vector3 vector2 = _1[num2 + 1];
		Vector3 vector3 = _1[num2 + 2];
		Vector3 vector4 = _1[num2 + 3];
		return 0.5f * ((-vector + 3f * vector2 - 3f * vector3 + vector4) * (num3 * num3 * num3) + (2f * vector - 5f * vector2 + 4f * vector3 - vector4) * (num3 * num3) + (-vector + vector3) * num3 + 2f * vector2);
	}
}
