using System;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class DebugDrawUtility
{
	public static void DrawBox(MyVector2[] points, float maxHeight, float miniHegiht, float time, Color color = default(Color))
	{
		if (color == default(Color))
		{
			color = Color.red;
		}
		Vector3 vector = new Vector3(points[0].x, miniHegiht, points[0].y);
		Vector3 vector2 = new Vector3(points[1].x, miniHegiht, points[1].y);
		Vector3 vector3 = new Vector3(points[2].x, miniHegiht, points[2].y);
		Vector3 vector4 = new Vector3(points[3].x, miniHegiht, points[3].y);
		Vector3 vector5 = new Vector3(points[0].x, maxHeight, points[0].y);
		Vector3 vector6 = new Vector3(points[1].x, maxHeight, points[1].y);
		Vector3 vector7 = new Vector3(points[2].x, maxHeight, points[2].y);
		Vector3 vector8 = new Vector3(points[3].x, maxHeight, points[3].y);
		Debug.DrawLine(vector, vector2, color, time);
		Debug.DrawLine(vector2, vector3, color, time);
		Debug.DrawLine(vector3, vector4, color, time);
		Debug.DrawLine(vector4, vector, color, time);
		Debug.DrawLine(vector5, vector6, color, time);
		Debug.DrawLine(vector6, vector7, color, time);
		Debug.DrawLine(vector7, vector8, color, time);
		Debug.DrawLine(vector8, vector5, color, time);
		Debug.DrawLine(vector, vector5, color, time);
		Debug.DrawLine(vector2, vector6, color, time);
		Debug.DrawLine(vector3, vector7, color, time);
		Debug.DrawLine(vector4, vector8, color, time);
	}

	public static void DrawBox(Vector3 min, Vector3 max, float time, Color color = default(Color))
	{
		if (color == default(Color))
		{
			color = Color.red;
		}
		Vector3 vector = min;
		Vector3 vector2 = new Vector3(min.x, min.y, max.z);
		Vector3 vector3 = new Vector3(min.x, max.y, min.z);
		Vector3 vector4 = new Vector3(min.x, max.y, max.z);
		Vector3 vector5 = new Vector3(max.x, min.y, min.z);
		Vector3 vector6 = new Vector3(max.x, min.y, max.z);
		Vector3 vector7 = new Vector3(max.x, max.y, min.z);
		Vector3 vector8 = max;
		Debug.DrawLine(vector, vector3, color, time);
		Debug.DrawLine(vector3, vector4, color, time);
		Debug.DrawLine(vector4, vector2, color, time);
		Debug.DrawLine(vector2, vector, color, time);
		Debug.DrawLine(vector5, vector7, color, time);
		Debug.DrawLine(vector7, vector8, color, time);
		Debug.DrawLine(vector8, vector6, color, time);
		Debug.DrawLine(vector6, vector5, color, time);
		Debug.DrawLine(vector, vector5, color, time);
		Debug.DrawLine(vector2, vector6, color, time);
		Debug.DrawLine(vector3, vector7, color, time);
		Debug.DrawLine(vector4, vector8, color, time);
	}

	public static void DrawPointWithStar(Vector3 point, float time, float length = 1f, Color color = default(Color))
	{
		if (color == default(Color))
		{
			color = Color.red;
		}
		Debug.DrawRay(point, Vector3.back * length, color, time);
		Debug.DrawRay(point, Vector3.forward * length, color, time);
		Debug.DrawRay(point, Vector3.up * length, color, time);
		Debug.DrawRay(point, Vector3.down * length, color, time);
		Debug.DrawRay(point, Vector3.left * length, color, time);
		Debug.DrawRay(point, Vector3.right * length, color, time);
	}

	public static void DrawCircle(Vector3 position, float radius, Color color = default(Color))
	{
		int num = 24;
		Vector3[] array = new Vector3[num];
		for (int i = 0; i < num; i++)
		{
			float f = MathF.PI / 180f * (360f / (float)num * (float)i);
			array[i] = new Vector3(Mathf.Sin(f) * radius, 0f, Mathf.Cos(f) * radius);
			if (i > 0)
			{
				Debug.DrawLine(array[i - 1] + position, array[i] + position, color);
			}
			if (i == array.Length - 1)
			{
				Debug.DrawLine(array[0] + position, array[i] + position, color);
			}
		}
	}

	public static void DrawArrow(Vector3 position, Vector3 dir, Color color = default(Color), float arrowSize = 0.3f)
	{
		if (color == default(Color))
		{
			color = Color.red;
		}
		Vector3 vector = position + dir;
		Vector3 end = vector + Quaternion.AngleAxis(150f, Vector3.up) * dir.normalized * arrowSize;
		Vector3 end2 = vector + Quaternion.AngleAxis(-150f, Vector3.up) * dir.normalized * arrowSize;
		Debug.DrawLine(position, vector, color);
		Debug.DrawLine(vector, end, color);
		Debug.DrawLine(vector, end2, color);
	}
}
