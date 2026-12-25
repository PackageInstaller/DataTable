using System.Collections.Generic;

namespace UnityEngine.UI.Extensions;

public class BezierPath
{
	public int SegmentsPerCurve = 10;

	public float MINIMUM_SQR_DISTANCE = 0.01f;

	public float DIVISION_THRESHOLD = -0.99f;

	private List<Vector2> controlPoints;

	private int curveCount;

	public BezierPath()
	{
		controlPoints = new List<Vector2>();
	}

	public void SetControlPoints(List<Vector2> p1)
	{
		controlPoints.Clear();
		controlPoints.AddRange(p1);
		curveCount = (controlPoints.Count - 1) / 3;
	}

	public void SetControlPoints(Vector2[] p1)
	{
		controlPoints.Clear();
		controlPoints.AddRange(p1);
		curveCount = (controlPoints.Count - 1) / 3;
	}

	public List<Vector2> GetControlPoints()
	{
		return controlPoints;
	}

	public void Interpolate(List<Vector2> p1, float p2)
	{
		controlPoints.Clear();
		if (p1.Count < 2)
		{
			return;
		}
		for (int i = 0; i < p1.Count; i++)
		{
			if (i == 0)
			{
				Vector2 vector = p1.get_Item(i);
				Vector2 vector2 = p1.get_Item(i + 1) - vector;
				Vector2 item = vector + p2 * vector2;
				controlPoints.Add(vector);
				controlPoints.Add(item);
			}
			else if (i == p1.Count - 1)
			{
				Vector2 vector3 = p1.get_Item(i - 1);
				Vector2 vector4 = p1.get_Item(i);
				Vector2 vector5 = vector4 - vector3;
				Vector2 item2 = vector4 - p2 * vector5;
				controlPoints.Add(item2);
				controlPoints.Add(vector4);
			}
			else
			{
				Vector2 vector6 = p1.get_Item(i - 1);
				Vector2 vector7 = p1.get_Item(i);
				Vector2 vector8 = p1.get_Item(i + 1);
				Vector2 normalized = (vector8 - vector6).normalized;
				Vector2 item3 = vector7 - p2 * normalized * (vector7 - vector6).magnitude;
				Vector2 item4 = vector7 + p2 * normalized * (vector8 - vector7).magnitude;
				controlPoints.Add(item3);
				controlPoints.Add(vector7);
				controlPoints.Add(item4);
			}
		}
		curveCount = (controlPoints.Count - 1) / 3;
	}

	public void SamplePoints(List<Vector2> p1, float p2, float p3, float p4)
	{
		if (p1.Count < 2)
		{
			return;
		}
		Stack<Vector2> stack = new Stack<Vector2>();
		stack.Push(p1.get_Item(0));
		Vector2 vector = p1.get_Item(1);
		int num = 2;
		for (num = 2; num < p1.Count; num++)
		{
			if ((vector - p1.get_Item(num)).sqrMagnitude > p2 && (stack.Peek() - p1.get_Item(num)).sqrMagnitude > p3)
			{
				stack.Push(vector);
			}
			vector = p1.get_Item(num);
		}
		Vector2 vector2 = stack.Pop();
		Vector2 vector3 = stack.Peek();
		Vector2 normalized = (vector3 - vector).normalized;
		float magnitude = (vector - vector2).magnitude;
		float magnitude2 = (vector2 - vector3).magnitude;
		vector2 += normalized * ((magnitude2 - magnitude) / 2f);
		stack.Push(vector2);
		stack.Push(vector);
		Interpolate(new List<Vector2>(stack), p4);
	}

	public Vector2 CalculateBezierPoint(int p1, float p2)
	{
		int num = p1 * 3;
		Vector2 p3 = controlPoints.get_Item(num);
		Vector2 p4 = controlPoints.get_Item(num + 1);
		Vector2 p5 = controlPoints.get_Item(num + 2);
		Vector2 p6 = controlPoints.get_Item(num + 3);
		return CalculateBezierPoint(p2, p3, p4, p5, p6);
	}

	public List<Vector2> GetDrawingPoints0()
	{
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < curveCount; i++)
		{
			if (i == 0)
			{
				list.Add(CalculateBezierPoint(i, 0f));
			}
			for (int j = 1; j <= SegmentsPerCurve; j++)
			{
				float p = (float)j / (float)SegmentsPerCurve;
				list.Add(CalculateBezierPoint(i, p));
			}
		}
		return list;
	}

	public List<Vector2> GetDrawingPoints1()
	{
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < controlPoints.Count - 3; i += 3)
		{
			Vector2 p = controlPoints.get_Item(i);
			Vector2 p2 = controlPoints.get_Item(i + 1);
			Vector2 p3 = controlPoints.get_Item(i + 2);
			Vector2 p4 = controlPoints.get_Item(i + 3);
			if (i == 0)
			{
				list.Add(CalculateBezierPoint(0f, p, p2, p3, p4));
			}
			for (int j = 1; j <= SegmentsPerCurve; j++)
			{
				float p5 = (float)j / (float)SegmentsPerCurve;
				list.Add(CalculateBezierPoint(p5, p, p2, p3, p4));
			}
		}
		return list;
	}

	public List<Vector2> GetDrawingPoints2()
	{
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < curveCount; i++)
		{
			List<Vector2> list2 = FindDrawingPoints(i);
			if (i != 0)
			{
				list2.RemoveAt(0);
			}
			list.AddRange(list2);
		}
		return list;
	}

	private List<Vector2> FindDrawingPoints(int p1)
	{
		List<Vector2> list = new List<Vector2>();
		Vector2 item = CalculateBezierPoint(p1, 0f);
		Vector2 item2 = CalculateBezierPoint(p1, 1f);
		list.Add(item);
		list.Add(item2);
		FindDrawingPoints(p1, 0f, 1f, list, 1);
		return list;
	}

	private int FindDrawingPoints(int p1, float p2, float p3, List<Vector2> p4, int p5)
	{
		Vector2 vector = CalculateBezierPoint(p1, p2);
		Vector2 vector2 = CalculateBezierPoint(p1, p3);
		if ((vector - vector2).sqrMagnitude < MINIMUM_SQR_DISTANCE)
		{
			return 0;
		}
		float num = (p2 + p3) / 2f;
		Vector2 vector3 = CalculateBezierPoint(p1, num);
		Vector2 normalized = (vector - vector3).normalized;
		Vector2 normalized2 = (vector2 - vector3).normalized;
		if (Vector2.Dot(normalized, normalized2) > DIVISION_THRESHOLD || Mathf.Abs(num - 0.5f) < 0.0001f)
		{
			int num2 = 0;
			num2 += FindDrawingPoints(p1, p2, num, p4, p5);
			p4.Insert(p5 + num2, vector3);
			num2++;
			return num2 + FindDrawingPoints(p1, num, p3, p4, p5 + num2);
		}
		return 0;
	}

	private Vector2 CalculateBezierPoint(float p1, Vector2 p2, Vector2 p3, Vector2 p4, Vector2 p5)
	{
		float num = 1f - p1;
		float num2 = p1 * p1;
		float num3 = num * num;
		float num4 = num3 * num;
		float num5 = num2 * p1;
		return num4 * p2 + 3f * num3 * p1 * p3 + 3f * num * num2 * p4 + num5 * p5;
	}
}
