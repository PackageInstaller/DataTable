using System;
using System.Collections.Generic;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.Logic;

public static class GeometryUtil
{
	public static RectLogic RotateAndFindBoundingRect(Vector2Logic rectMin, float rectW, float rectH, int rotation, Vector2Logic pivot)
	{
		if (rotation == 0)
		{
			return new RectLogic(rectMin.x, rectMin.y, rectW, rectH);
		}
		float num = float.MaxValue;
		float num2 = float.MinValue;
		float num3 = float.MaxValue;
		float num4 = float.MinValue;
		List<Vector2Logic> list = ListPool<Vector2Logic>.Get();
		list.Add(new Vector2Logic(rectMin.x, rectMin.y));
		list.Add(new Vector2Logic(rectMin.x + rectW, rectMin.y));
		list.Add(new Vector2Logic(rectMin.x + rectW, rectMin.y + rectH));
		list.Add(new Vector2Logic(rectMin.x, rectMin.y + rectH));
		float num5 = (float)rotation * MathLogic.Deg2Rad;
		float num6 = (float)Math.Cos(num5);
		float num7 = (float)Math.Sin(num5);
		for (int i = 0; i < list.Count; i++)
		{
			Vector2Logic vector2Logic = list.get_Item(i) - pivot;
			Vector2Logic vector2Logic2 = new Vector2Logic(vector2Logic.x * num6 - vector2Logic.y * num7, vector2Logic.x * num7 + vector2Logic.y * num6) + pivot;
			num = Math.Min(num, vector2Logic2.x);
			num2 = Math.Max(num2, vector2Logic2.x);
			num3 = Math.Min(num3, vector2Logic2.y);
			num4 = Math.Max(num4, vector2Logic2.y);
		}
		ListPool<Vector2Logic>.Put(list);
		return new RectLogic(num, num3, num2 - num, num4 - num3);
	}

	public static bool PredictFirstCircleIntersect(Vector2Logic movingCircleCenter, float movingCircleRadius, Vector2Logic endCenterPoint, Vector2Logic targetCircleCenter, float targetCircleRadius, out Vector2Logic stopPoint)
	{
		bool result = false;
		List<Vector2Logic> list = ListPool<Vector2Logic>.Get();
		IsLineSegmentIntersectCircle(movingCircleCenter, endCenterPoint, targetCircleCenter, movingCircleRadius + targetCircleRadius, list);
		stopPoint = default;
		if (list.Count > 0)
		{
			result = true;
			float num = float.MaxValue;
			for (int i = 0; i < list.Count; i++)
			{
				Vector2Logic vector2Logic = list.get_Item(i);
				float sqrMagnitude = (vector2Logic - movingCircleCenter).sqrMagnitude;
				if (sqrMagnitude < num)
				{
					num = sqrMagnitude;
					stopPoint = vector2Logic;
				}
			}
		}
		ListPool<Vector2Logic>.Put(list);
		return result;
	}

	public static void IsLineSegmentIntersectCircle(Vector2Logic start, Vector2Logic end, Vector2Logic circleCenter, float radius, List<Vector2Logic> intersections)
	{
		if (intersections == null || intersections.Count > 0)
		{
			LogicLog.LogError("参数intersections必须是非空且长度为0的list。");
			return;
		}
		Vector2Logic vector2Logic = end - start;
		Vector2Logic vector2Logic2 = start - circleCenter;
		float num = Vector2Logic.Dot(vector2Logic, vector2Logic);
		float num2 = 2f * Vector2Logic.Dot(vector2Logic2, vector2Logic);
		float num3 = Vector2Logic.Dot(vector2Logic2, vector2Logic2) - radius * radius;
		double num4 = num2 * num2 - 4f * num * num3;
		if (!(num4 < 0.0))
		{
			num4 = Math.Sqrt(num4);
			float num5 = (float)((double)(0f - num2) - num4) / (2f * num);
			float num6 = (float)((double)(0f - num2) + num4) / (2f * num);
			if (num5 >= 0f && num5 <= 1f)
			{
				intersections.Add(start + num5 * vector2Logic);
			}
			if (num6 >= 0f && num6 <= 1f)
			{
				intersections.Add(start + num6 * vector2Logic);
			}
		}
	}

	public static bool PredictMovingBoxCenterOnCollision(TransableVertexOBBRect movingRect, TransableVertexOBBRect targetRect, float moveDistance, out Vector2Logic endCenterPoint)
	{
		float num = float.MaxValue;
		Vector2Logic[] vertices = targetRect.vertices;
		Vector2Logic vector2Logic = default;
		float num2 = (movingRect.maxY - movingRect.minY) / 2f;
		float num3 = moveDistance + num2;
		for (int i = 0; i < vertices.Length; i++)
		{
			Vector2Logic vector2Logic2 = vertices[i];
			if (vector2Logic2.y > movingRect.minY && vector2Logic2.y < num3 && vector2Logic2.y < num)
			{
				num = vector2Logic2.y;
				vector2Logic = vector2Logic2;
			}
		}
		if (num == float.MaxValue)
		{
			endCenterPoint = default;
			return false;
		}
		Vector2Logic v;
		if (vector2Logic.x >= movingRect.minX && vector2Logic.x <= movingRect.maxX)
		{
			v = new Vector2Logic(0f, vector2Logic.y - num2);
			endCenterPoint = movingRect.RevertVectorToOrigin(v);
			return true;
		}
		Vector2Logic line1Start = new Vector2Logic(movingRect.minX, movingRect.minY);
		Vector2Logic line1End = new Vector2Logic(movingRect.minX, movingRect.maxY + moveDistance);
		Vector2Logic line1Start2 = new Vector2Logic(movingRect.maxX, movingRect.minY);
		Vector2Logic line1End2 = new Vector2Logic(movingRect.maxX, movingRect.maxY + moveDistance);
		int num4 = vertices.Length;
		num = float.MaxValue;
		Vector2Logic vector2Logic3 = default;
		for (int j = 0; j < vertices.Length; j++)
		{
			Vector2Logic line2Start = vertices[j];
			Vector2Logic line2End = vertices[(j + 1) % num4];
			if ((!(line2Start.y < movingRect.minY) || !(line2End.y < movingRect.minY)) && (!(line2Start.y > num3) || !(line2End.y > num3)) && (!(line2Start.x < movingRect.minX) || !(line2End.x < movingRect.minX)) && (!(line2Start.x > movingRect.maxX) || !(line2End.x > movingRect.maxX)) && (!(line2Start.y > movingRect.minY) || !(line2Start.y < num3) || !(line2Start.x > movingRect.minX) || !(line2Start.x < movingRect.maxX) || !(line2End.y > movingRect.minY) || !(line2End.y < num3) || !(line2End.x > movingRect.minX) || !(line2End.x < movingRect.maxX)))
			{
				if (GetLinesIntersection(line1Start, line1End, line2Start, line2End, out var intersection) && intersection.y < num)
				{
					vector2Logic3 = intersection;
					num = intersection.y;
				}
				if (GetLinesIntersection(line1Start2, line1End2, line2Start, line2End, out intersection) && intersection.y < num)
				{
					vector2Logic3 = intersection;
					num = intersection.y;
				}
			}
		}
		if (num == float.MaxValue)
		{
			endCenterPoint = default;
			return false;
		}
		v = new Vector2Logic(0f, vector2Logic3.y - num2);
		endCenterPoint = movingRect.RevertVectorToOrigin(v);
		return true;
	}

	public static bool GetLinesIntersection(Vector2Logic line1Start, Vector2Logic line1End, Vector2Logic line2Start, Vector2Logic line2End, out Vector2Logic intersection)
	{
		Vector2Logic vector2Logic = line1End - line1Start;
		Vector2Logic vector2Logic2 = line2End - line2Start;
		float num = vector2Logic.x * vector2Logic2.y - vector2Logic.y * vector2Logic2.x;
		if (Math.Abs(num) <= float.Epsilon)
		{
			intersection = default;
			return false;
		}
		Vector2Logic vector2Logic3 = line1Start - line2Start;
		float num2 = (vector2Logic3.x * vector2Logic2.y - vector2Logic3.y * vector2Logic2.x) / (0f - num);
		float num3 = (vector2Logic3.x * vector2Logic.y - vector2Logic3.y * vector2Logic.x) / (0f - num);
		if (num2 >= 0f && num2 <= 1f && num3 >= 0f && num3 <= 1f)
		{
			intersection = line1Start + num2 * vector2Logic;
			return true;
		}
		intersection = default;
		return false;
	}
}
