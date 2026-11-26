using System.Collections.Generic;
using Lens.Framework.Utility;
using UnityEngine;

public class SplineObjectsDrawerUtility
{
	public static void Bake(List<Vector3> nodes, ref List<Vector3> outList, int divCount, bool close)
	{
		int num = (close ? nodes.Count : (nodes.Count - 1));
		num *= divCount;
		outList.Clear();
		outList.Capacity = num + 1;
		NoAllocHelpersUtility.ResizeList(outList, num + 1);
		nodes.get_Item(0);
		for (int i = 0; i <= num; i++)
		{
			float f = (float)i / (float)num;
			outList.set_Item(i, GetPosByFade(nodes, f, close));
		}
	}

	public static Vector3 GetPosByFade(List<Vector3> nodes, float f, bool close)
	{
		int count = nodes.Count;
		float num = f * (float)(close ? count : (count - 1));
		int num2 = Mathf.FloorToInt(num);
		float t = num - (float)num2;
		int index = ClampListPos(count, num2 - 1, close);
		int index2 = ClampListPos(count, num2, close);
		int index3 = ClampListPos(count, num2 + 1, close);
		int index4 = ClampListPos(count, num2 + 2, close);
		Vector3 p = nodes.get_Item(index);
		Vector3 p2 = nodes.get_Item(index2);
		Vector3 p3 = nodes.get_Item(index3);
		Vector3 p4 = nodes.get_Item(index4);
		return GetCatmullRomPosition(t, p, p2, p3, p4);
	}

	private static int ClampListPos(int count, int pos, bool close)
	{
		if (close)
		{
			if (pos < 0)
			{
				pos = count - 1;
			}
			else if (pos > count)
			{
				pos = 1;
			}
			else if (pos > count - 1)
			{
				pos = 0;
			}
		}
		else
		{
			pos = Mathf.Clamp(pos, 0, count - 1);
		}
		return pos;
	}

	private static Vector3 GetCatmullRomPosition(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
	{
		Vector3 vector = 2f * p1;
		Vector3 vector2 = p2 - p0;
		Vector3 vector3 = 2f * p0 - 5f * p1 + 4f * p2 - p3;
		Vector3 vector4 = -p0 + 3f * p1 - 3f * p2 + p3;
		return 0.5f * (vector + vector2 * t + vector3 * t * t + vector4 * t * t * t);
	}

	public static Vector3 EncodeVec3(Vector3 value, float width)
	{
		return (value + Vector3.one * width) / (2f * width);
	}
}
