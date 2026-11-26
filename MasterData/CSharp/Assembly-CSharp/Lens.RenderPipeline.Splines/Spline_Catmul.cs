using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline.Splines;

public class Spline_Catmul : ISpline
{
	public Vector3 GetPoint(Spline data, float f)
	{
		return data.GetBakePoint(f);
	}

	public Vector3 GetTanIn(Spline data, float f)
	{
		Vector3 bakePoint = data.GetBakePoint(f - 0.001f);
		Vector3 bakePoint2 = data.GetBakePoint(f);
		return (bakePoint - bakePoint2).normalized * 0.2f;
	}

	public Vector3 GetTanout(Spline data, float f)
	{
		Vector3 bakePoint = data.GetBakePoint(f + 0.001f);
		Vector3 bakePoint2 = data.GetBakePoint(f);
		return (bakePoint - bakePoint2).normalized * 0.2f;
	}

	public List<BakeNode> Bake(List<Node> nodes, int divCount, bool close)
	{
		int num = (close ? nodes.Count : (nodes.Count - 1));
		num *= divCount;
		List<BakeNode> list = new List<BakeNode>(num);
		float num2 = 0f;
		Vector3 point = nodes.get_Item(0).point;
		for (int i = 0; i <= num; i++)
		{
			float f = (float)i / (float)num;
			BakeNode item = new BakeNode
			{
				point = GetPosByFade(nodes, f, close),
				rotate = GetRotByFade(nodes, f, close),
				scale = GetScaleByFade(nodes, f, close)
			};
			num2 += Vector3.Distance(item.point, point);
			point = item.point;
			item.disFromStart = num2;
			list.Add(item);
		}
		return list;
	}

	public static Vector3 GetPosByFade(List<Node> nodes, float f, bool close)
	{
		int count = nodes.Count;
		float num = f * (float)(close ? count : (count - 1));
		int num2 = Mathf.FloorToInt(num);
		float t = num - (float)num2;
		int index = ClampListPos(count, num2 - 1, close);
		int index2 = ClampListPos(count, num2, close);
		int index3 = ClampListPos(count, num2 + 1, close);
		int index4 = ClampListPos(count, num2 + 2, close);
		Vector3 point = nodes.get_Item(index).point;
		Vector3 point2 = nodes.get_Item(index2).point;
		Vector3 point3 = nodes.get_Item(index3).point;
		Vector3 point4 = nodes.get_Item(index4).point;
		return GetCatmullRomPosition(t, point, point2, point3, point4);
	}

	public static Vector3 GetRotByFade(List<Node> nodes, float f, bool close)
	{
		int count = nodes.Count;
		float num = f * (float)(close ? count : (count - 1));
		int num2 = Mathf.FloorToInt(num);
		float t = num - (float)num2;
		int index = ClampListPos(count, num2 - 1, close);
		int index2 = ClampListPos(count, num2, close);
		int index3 = ClampListPos(count, num2 + 1, close);
		int index4 = ClampListPos(count, num2 + 2, close);
		nodes.get_Item(index);
		Vector3 rotate = nodes.get_Item(index2).rotate;
		Vector3 rotate2 = nodes.get_Item(index3).rotate;
		nodes.get_Item(index4);
		return Vector3.Slerp(rotate, rotate2, t);
	}

	public static float GetScaleByFade(List<Node> nodes, float f, bool close)
	{
		int count = nodes.Count;
		float num = f * (float)(close ? count : (count - 1));
		int num2 = Mathf.FloorToInt(num);
		float t = num - (float)num2;
		int index = ClampListPos(count, num2 - 1, close);
		int index2 = ClampListPos(count, num2, close);
		int index3 = ClampListPos(count, num2 + 1, close);
		int index4 = ClampListPos(count, num2 + 2, close);
		nodes.get_Item(index);
		float scale = nodes.get_Item(index2).scale;
		float scale2 = nodes.get_Item(index3).scale;
		nodes.get_Item(index4);
		return Mathf.Lerp(scale, scale2, t);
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
}
