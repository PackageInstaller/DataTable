using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline.Splines;

public class Spline_CatmullRom_Centripetal : ISpline
{
	private const float kAlpha = 1f;

	private const float kEpsilon = 1E-05f;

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
		int num = (close ? nodes.Count : (nodes.Count - 1)) * divCount;
		List<BakeNode> list = new List<BakeNode>(num + 1);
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
		GetSegment(nodes.Count, f, close, out var segmentIndex, out var t);
		GetControlPoints(nodes, segmentIndex, close, out var p, out var p2, out var p3, out var p4);
		return CentripetalCatmullRom(p, p2, p3, p4, t);
	}

	public static Vector3 GetRotByFade(List<Node> nodes, float f, bool close)
	{
		GetSegment(nodes.Count, f, close, out var segmentIndex, out var t);
		int index = segmentIndex;
		int index2 = (close ? ((segmentIndex + 1) % nodes.Count) : Mathf.Min(segmentIndex + 1, nodes.Count - 1));
		return Vector3.Slerp(nodes.get_Item(index).rotate, nodes.get_Item(index2).rotate, t);
	}

	public static float GetScaleByFade(List<Node> nodes, float f, bool close)
	{
		GetSegment(nodes.Count, f, close, out var segmentIndex, out var t);
		int index = segmentIndex;
		int index2 = (close ? ((segmentIndex + 1) % nodes.Count) : Mathf.Min(segmentIndex + 1, nodes.Count - 1));
		return Mathf.Lerp(nodes.get_Item(index).scale, nodes.get_Item(index2).scale, t);
	}

	private static void GetSegment(int n, float f, bool close, out int segmentIndex, out float t)
	{
		int num = (close ? n : (n - 1));
		if (f >= 0.999f)
		{
			segmentIndex = num - 1;
			t = 1f;
		}
		else if (f <= 0f)
		{
			segmentIndex = 0;
			t = 0f;
		}
		else
		{
			float num2 = f * (float)num;
			segmentIndex = Mathf.FloorToInt(num2);
			t = num2 - (float)segmentIndex;
		}
	}

	private static void GetControlPoints(List<Node> nodes, int segmentIndex, bool close, out Vector3 p0, out Vector3 p1, out Vector3 p2, out Vector3 p3)
	{
		int count = nodes.Count;
		if (close)
		{
			p0 = nodes.get_Item((segmentIndex - 1 + count) % count).point;
			p1 = nodes.get_Item(segmentIndex % count).point;
			p2 = nodes.get_Item((segmentIndex + 1) % count).point;
			p3 = nodes.get_Item((segmentIndex + 2) % count).point;
		}
		else if (segmentIndex == 0)
		{
			p1 = nodes.get_Item(0).point;
			p2 = nodes.get_Item(1).point;
			p3 = ((count > 2) ? nodes.get_Item(2).point : p2);
			p0 = p1 - (p2 - p1);
		}
		else if (segmentIndex == count - 2)
		{
			p0 = ((count > 2) ? nodes.get_Item(count - 3).point : nodes.get_Item(count - 2).point);
			p1 = nodes.get_Item(count - 2).point;
			p2 = nodes.get_Item(count - 1).point;
			p3 = p2 + (p2 - p1);
		}
		else
		{
			p0 = nodes.get_Item(segmentIndex - 1).point;
			p1 = nodes.get_Item(segmentIndex).point;
			p2 = nodes.get_Item(segmentIndex + 1).point;
			p3 = nodes.get_Item(segmentIndex + 2).point;
		}
	}

	private static Vector3 CentripetalCatmullRom(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, float t)
	{
		float num = 0f;
		float num2 = GetKnot(num, p0, p1);
		float num3 = GetKnot(num2, p1, p2);
		float num4 = GetKnot(num3, p2, p3);
		if (num2 - num < 1E-05f)
		{
			num2 = num + 1E-05f;
		}
		if (num3 - num2 < 1E-05f)
		{
			num3 = num2 + 1E-05f;
		}
		if (num4 - num3 < 1E-05f)
		{
			num4 = num3 + 1E-05f;
		}
		float num5 = Mathf.Lerp(num2, num3, t);
		Vector3 vector = (num2 - num5) / (num2 - num) * p0 + (num5 - num) / (num2 - num) * p1;
		Vector3 vector2 = (num3 - num5) / (num3 - num2) * p1 + (num5 - num2) / (num3 - num2) * p2;
		Vector3 vector3 = (num4 - num5) / (num4 - num3) * p2 + (num5 - num3) / (num4 - num3) * p3;
		Vector3 vector4 = (num3 - num5) / (num3 - num) * vector + (num5 - num) / (num3 - num) * vector2;
		Vector3 vector5 = (num4 - num5) / (num4 - num2) * vector2 + (num5 - num2) / (num4 - num2) * vector3;
		return (num3 - num5) / (num3 - num2) * vector4 + (num5 - num2) / (num3 - num2) * vector5;
	}

	private static float GetKnot(float t, Vector3 a, Vector3 b)
	{
		return Mathf.Pow((b - a).sqrMagnitude, 0.5f) + t;
	}
}
