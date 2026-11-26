using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline.Splines;

public class Spline_Bezier : ISpline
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
			float t = (float)i / (float)num;
			BakeNode item = new BakeNode
			{
				point = GetPosByFade(nodes, t, close),
				rotate = GetRotByFade(nodes, t, close),
				scale = GetScaleByFade(nodes, t, close)
			};
			num2 += Vector3.Distance(item.point, point);
			point = item.point;
			item.disFromStart = num2;
			list.Add(item);
		}
		return list;
	}

	public static Vector3 GetRotByFade(List<Node> nodes, float t, bool close)
	{
		if (t < 0f || t > 1f)
		{
			throw new Exception("t must in range [0,1]");
		}
		int count = nodes.Count;
		float num = t * (float)(close ? count : (count - 1));
		int num2 = Mathf.FloorToInt(num);
		num -= (float)num2;
		int index = num2 % count;
		int index2 = (num2 + 1) % count;
		Vector3 rotate = nodes.get_Item(index).rotate;
		Vector3 rotate2 = nodes.get_Item(index2).rotate;
		return Vector3.SlerpUnclamped(rotate, rotate2, num);
	}

	public static Vector3 GetPosByFade(List<Node> nodes, float t, bool close)
	{
		if (t < 0f || t > 1f)
		{
			throw new Exception("t must in range [0,1]");
		}
		int count = nodes.Count;
		float num = t * (float)(close ? count : (count - 1));
		int num2 = Mathf.FloorToInt(num);
		num -= (float)num2;
		int index = num2 % count;
		int index2 = (num2 + 1) % count;
		Node a = nodes.get_Item(index);
		Node b = nodes.get_Item(index2);
		return EvaluatePosition(a, b, num);
	}

	public static float GetScaleByFade(List<Node> nodes, float t, bool close)
	{
		if (t < 0f || t > 1f)
		{
			throw new Exception("t must in range [0,1]");
		}
		int count = nodes.Count;
		int num = Mathf.FloorToInt(t * (float)(close ? count : (count - 1)));
		int index = num % count;
		int index2 = (num + 1) % count;
		Node node = nodes.get_Item(index);
		Node node2 = nodes.get_Item(index2);
		return Mathf.Lerp(node.scale, node2.scale, t);
	}

	public static Vector3 EvaluatePosition(Node a, Node b, float t)
	{
		Vector3 point = a.point;
		Vector3 vector = a.point + Rotate(a.rotate, a.tanOut * a.TanMul);
		Vector3 vector2 = b.point + Rotate(b.rotate, b.tanIn * b.TanMul);
		Vector3 point2 = b.point;
		t = Mathf.Clamp(t, 0f, 1f);
		float num = t * t;
		float num2 = num * t;
		return point * (-1f * num2 + 3f * num - 3f * t + 1f) + vector * (3f * num2 - 6f * num + 3f * t) + vector2 * (-3f * num2 + 3f * num) + point2 * num2;
	}

	public static Vector3 EvaluateTangent(Node a, Node b, float t)
	{
		Vector3 point = a.point;
		Vector3 vector = a.point + Rotate(a.rotate, a.tanOut * a.TanMul);
		Vector3 vector2 = b.point + Rotate(b.rotate, b.tanIn * b.TanMul);
		Vector3 point2 = b.point;
		t = Mathf.Clamp(t, 0f, 1f);
		float num = t * t;
		return point * (-3f * num + 6f * t - 3f) + vector * (9f * num - 12f * t + 3f) + vector2 * (-9f * num + 6f * t) + point2 * (3f * num);
	}

	public static Vector3 EvaluateAcceleration(Node a, Node b, float t)
	{
		Vector3 point = a.point;
		Vector3 vector = a.point + Rotate(a.rotate, a.tanOut * a.TanMul);
		Vector3 vector2 = b.point + Rotate(b.rotate, b.tanIn * b.TanMul);
		Vector3 point2 = b.point;
		t = Mathf.Clamp(t, 0f, 1f);
		return point * (-6f * t + 6f) + vector * (18f * t - 12f) + vector2 * (-18f * t + 6f) + point2 * (6f * t);
	}

	public static Vector3 Rotate(Vector3 eular, Vector3 tan)
	{
		Quaternion quaternion = Quaternion.Euler(eular);
		Vector3 lhs = new Vector3(quaternion.x, quaternion.y, quaternion.z);
		Vector3 vector = 2f * Vector3.Cross(lhs, tan);
		return tan + quaternion.w * vector + Vector3.Cross(lhs, vector);
	}
}
