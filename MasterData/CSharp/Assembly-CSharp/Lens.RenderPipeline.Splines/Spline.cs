using System;
using System.Collections.Generic;
using UnityEngine;

namespace Lens.RenderPipeline.Splines;

[Serializable]
public class Spline
{
	public SplineType type = SplineType.Linear;

	[NonReorderable]
	public List<Node> controlPoints = new List<Node>
	{
		new Node
		{
			point = Vector3.back,
			scale = 1f
		},
		new Node
		{
			point = Vector3.forward,
			scale = 1f
		}
	};

	[Range(1f, 256f)]
	public int divCount = 30;

	public bool close;

	public bool optimize;

	[NonReorderable]
	public List<BakeNode> bakePoints;

	private static Spline_Linear cLinear = new Spline_Linear();

	private static Spline_Catmul cCatmullRom = new Spline_Catmul();

	private static Spline_CatmullRom_Centripetal cCentripetalCatmullRom = new Spline_CatmullRom_Centripetal();

	private static Spline_Bezier cBezier = new Spline_Bezier();

	public int Count => controlPoints.Count;

	public bool Closed => close;

	public ISpline calculator => type switch
	{
		SplineType.Linear => (ISpline)cLinear, 
		SplineType.CatmullRom => cCatmullRom, 
		SplineType.CentripetalCatmullRom => cCentripetalCatmullRom, 
		SplineType.Bezier => cBezier, 
		_ => null, 
	};

	private float SafeClamp(float t)
	{
		if (close)
		{
			if (t < 0f)
			{
				t = (t % 1f + 1f) % 1f;
			}
			else if (t > 1f)
			{
				t %= 1f;
			}
		}
		else
		{
			t = Mathf.Clamp01(t);
		}
		return t;
	}

	public void Rebake()
	{
		if (calculator != null && controlPoints.Count >= 1)
		{
			int num = ((type == SplineType.Linear) ? 1 : divCount);
			bakePoints = calculator.Bake(controlPoints, num, close);
		}
	}

	public float GetBakeIndex(float t, out int left, out int right)
	{
		t = SafeClamp(t);
		int count = bakePoints.Count;
		float num = t * (float)(count - 1);
		int num2 = Mathf.FloorToInt(num);
		int num3 = Mathf.Clamp(num2 + 1, 0, count - 1);
		float result = num - (float)num2;
		left = num2;
		right = num3;
		return result;
	}

	public float GetBakeScale(float t)
	{
		float bakeIndex = GetBakeIndex(t, out var left, out var right);
		float scale = bakePoints.get_Item(left).scale;
		float scale2 = bakePoints.get_Item(right).scale;
		return Mathf.Lerp(scale, scale2, bakeIndex);
	}

	public Vector3 GetBakePoint(float t)
	{
		float bakeIndex = GetBakeIndex(t, out var left, out var right);
		Vector3 point = bakePoints.get_Item(left).point;
		Vector3 point2 = bakePoints.get_Item(right).point;
		return Vector3.Lerp(point, point2, bakeIndex);
	}

	public Vector3 GetBakeRot(float t)
	{
		float bakeIndex = GetBakeIndex(t, out var left, out var right);
		Vector3 rotate = bakePoints.get_Item(left).rotate;
		Vector3 rotate2 = bakePoints.get_Item(right).rotate;
		return Vector3.Slerp(rotate, rotate2, bakeIndex);
	}

	public Vector3 GetBakeForward(float t)
	{
		t = SafeClamp(t);
		float num = 0.0001f;
		Vector3 bakePoint = GetBakePoint(t - num);
		Vector3 bakePoint2 = GetBakePoint(t + num);
		Vector3 normalized = (bakePoint2 - bakePoint).normalized;
		Quaternion.LookRotation((bakePoint2 - bakePoint).normalized, Vector3.up);
		return normalized;
	}

	public float GetBakeDis(float t)
	{
		float bakeIndex = GetBakeIndex(t, out var left, out var right);
		float disFromStart = bakePoints.get_Item(left).disFromStart;
		float disFromStart2 = bakePoints.get_Item(right).disFromStart;
		return Mathf.Lerp(disFromStart, disFromStart2, bakeIndex);
	}

	public float GetProgress(float dis)
	{
		if (bakePoints == null || bakePoints.Count < 2)
		{
			return 0f;
		}
		int num = 0;
		int num2 = bakePoints.Count - 1;
		float disFromStart = bakePoints.get_Item(num2).disFromStart;
		if (close && disFromStart > 0.0001f)
		{
			dis = (dis % disFromStart + disFromStart) % disFromStart;
		}
		else
		{
			if (dis <= bakePoints.get_Item(num).disFromStart)
			{
				return 0f;
			}
			if (dis >= disFromStart)
			{
				return 1f;
			}
		}
		while (num + 1 < num2)
		{
			int num3 = num + (num2 - num) / 2;
			if (bakePoints.get_Item(num3).disFromStart <= dis)
			{
				num = num3;
			}
			else
			{
				num2 = num3;
			}
		}
		float num4 = bakePoints.get_Item(num2).disFromStart - bakePoints.get_Item(num).disFromStart;
		if (num4 <= 0.0001f)
		{
			return (float)num / (float)(bakePoints.Count - 1);
		}
		float num5 = (dis - bakePoints.get_Item(num).disFromStart) / num4;
		return ((float)num + num5) / (float)(bakePoints.Count - 1);
	}

	public BakeNode GetBakeNode(int index)
	{
		index = GetIndex(index, bakePoints.Count);
		return bakePoints.get_Item(index);
	}

	public float PathLength()
	{
		if (bakePoints == null || bakePoints.Count < 1)
		{
			return 0f;
		}
		int count = bakePoints.Count;
		return bakePoints.get_Item(count - 1).disFromStart;
	}

	public int InsertControlPoint(Vector3 point, Vector3 normal, float scale, float t)
	{
		bool flag = t >= 1f;
		if (flag && close)
		{
			return -1;
		}
		Rebake();
		Node item = new Node
		{
			point = point,
			scale = scale
		};
		int num = 0;
		if (flag)
		{
			Vector3 point2 = calculator.GetPoint(this, 1f);
			item.tanIn = (point2 - item.point).normalized * 0.2f;
			item.tanOut = -item.tanIn;
			item.tanType = 1;
			controlPoints.Add(item);
			num = controlPoints.Count - 1;
		}
		else
		{
			num = GetControlIndex(ref t);
			if (calculator is Spline_Bezier)
			{
				int index = GetIndex(num - 1, Count);
				int index2 = GetIndex(num, Count);
				Node a = controlPoints.get_Item(index);
				Node b = controlPoints.get_Item(index2);
				item.tanIn = -Spline_Bezier.EvaluateTangent(a, b, t).normalized * 0.2f;
				item.tanOut = -item.tanIn;
			}
			else
			{
				item.tanIn = calculator.GetTanIn(this, t);
				item.tanOut = calculator.GetTanout(this, t);
			}
			item.tanType = 3;
			controlPoints.Insert(num, item);
		}
		Rebake();
		return num;
	}

	public int GetControlIndex(ref float t)
	{
		GetBakeIndex(t, out var _, out var right);
		return Mathf.CeilToInt(right / divCount) + 1;
	}

	public Node GetControlNode(int index)
	{
		index = GetIndex(index, controlPoints.Count);
		return controlPoints.get_Item(index);
	}

	public Vector3 GetLastControlPoint()
	{
		return controlPoints.get_Item(Count - 1).point;
	}

	private int GetIndex(int index, int count)
	{
		index = ((!close) ? Mathf.Clamp(index, 0, count - 1) : ((index >= 0) ? (index % count) : (count - 1)));
		return index;
	}

	public void SetControlNode(int index, Node node)
	{
		index = GetIndex(index, controlPoints.Count);
		controlPoints.set_Item(index, node);
	}
}
