using System;
using System.Collections.Generic;
using CSnap.Math;
using CustomGamePlay.Math;
using UnityEngine;

namespace CustomGamePlay;

public static class PointGenerationMathUtils
{
	public static void GenerateConeSurfacePoints(List<GeometryPoint> points, int numPoints, float radius, float height, float3 coneAxis)
	{
		if (points == null)
		{
			return;
		}
		float num = height / Mathf.Ceil(Mathf.Pow(numPoints, 1f / 3f));
		int num2 = 0;
		for (float num3 = 0f; num3 < height; num3 += num)
		{
			if (num2 >= numPoints)
			{
				break;
			}
			float num4 = num3 / height * radius;
			int num5 = Mathf.CeilToInt(MathF.PI * 2f * num4 / num);
			for (int i = 0; i < num5; i++)
			{
				if (num2 >= numPoints)
				{
					break;
				}
				float f = (float)i / (float)num5 * 2f * MathF.PI;
				float x = num4 * Mathf.Cos(f);
				float z = num4 * Mathf.Sin(f);
				Vector3 vector = new Vector3(x, num3, z);
				vector = Quaternion.FromToRotation(Vector3.forward, coneAxis.ToVector3()) * vector;
				points.Add(new GeometryPoint
				{
					RelativeLocation = vector.ToFloat3()
				});
				num2++;
			}
		}
	}

	public static void GenerateRectanglePoints(List<GeometryPoint> points, float3 normal, float3 forward, float width, float height, int numRows, int numCols)
	{
		if (points == null)
		{
			return;
		}
		float3 float5 = math.normalize(math.cross(normal, forward));
		if (float5.Equals(float3.zero))
		{
			float5 = math.normalize(math.cross(normal, float3.right));
		}
		float3 float6 = math.normalize(math.cross(normal, float5));
		float num = width / (float)(numCols - 1);
		float num2 = height / (float)(numRows - 1);
		for (int i = 0; i < numRows; i++)
		{
			for (int j = 0; j < numCols; j++)
			{
				float num3 = (0f - width) / 2f + (float)j * num;
				float num4 = (0f - height) / 2f + (float)i * num2;
				float3 relativeLocation = num3 * float5 + num4 * float6;
				points.Add(new GeometryPoint
				{
					RelativeLocation = relativeLocation,
					OptionalRow = i,
					OptionalColumn = j
				});
			}
		}
	}

	public static void GenerateSectorPoints(List<GeometryPoint> points, float3 normal, float3 forward, float radius, float angle, int numRows, int numCols)
	{
		if (points == null)
		{
			return;
		}
		float3 float5 = math.normalize(math.cross(normal, forward));
		if (float5.Equals(float3.zero))
		{
			float5 = math.normalize(math.cross(normal, float3.right));
		}
		float3 float6 = math.normalize(math.cross(normal, float5));
		for (int i = 1; i <= numRows; i++)
		{
			float num = (float)i / (float)numRows * radius;
			for (int j = 0; j < numCols; j++)
			{
				float f = math.radians((float)j / (float)(numCols - 1) * angle - angle / 2f);
				float3 relativeLocation = num * (Mathf.Cos(f) * float5 + Mathf.Sin(f) * float6);
				points.Add(new GeometryPoint
				{
					RelativeLocation = relativeLocation,
					OptionalRow = i,
					OptionalColumn = j
				});
			}
		}
	}

	public static void GenerateCirclePoints(List<GeometryPoint> points, float radius, float3 normal, int row, int column)
	{
		if (points == null)
		{
			return;
		}
		float3 float5 = math.normalize(math.cross(normal, float3.right));
		if (float5.Equals(float3.zero))
		{
			float5 = math.normalize(math.cross(normal, float3.up));
		}
		float3 float6 = math.normalize(math.cross(normal, float5));
		for (int i = 1; i <= row; i++)
		{
			float num = (float)i / (float)row * radius;
			for (int j = 0; j < column; j++)
			{
				float f = math.radians((float)j / (float)column * 360f);
				float3 relativeLocation = num * (Mathf.Cos(f) * float5 + Mathf.Sin(f) * float6);
				points.Add(new GeometryPoint
				{
					RelativeLocation = relativeLocation,
					OptionalRow = i,
					OptionalColumn = j
				});
			}
		}
	}

	public static void GenerateCirclePoints(List<GeometryPoint> points, int numPoints, float radius, float3 normalAxis)
	{
		if (points == null)
		{
			return;
		}
		if (numPoints <= 20)
		{
			quaternion q = quaternion.LookRotation(float3.forward, normalAxis);
			for (int i = 0; i < numPoints; i++)
			{
				float num = radius * math.sqrt(RandomUtil.worldRandomFloat(0f, 1f));
				float f = MathF.PI * 2f * RandomUtil.worldRandomFloat(0f, 1f);
				float x = num * Mathf.Cos(f);
				float z = num * Mathf.Sin(f);
				float3 v = new float3(x, 0f, z);
				v = math.mul(q, v);
				points.Add(new GeometryPoint
				{
					RelativeLocation = v
				});
			}
			return;
		}
		float3 forward = float3.forward;
		forward = ((!(math.dot(normalAxis, float3.up) > 0.999f)) ? math.cross(normalAxis, float3.up) : math.cross(normalAxis, float3.right));
		forward = math.normalize(forward);
		float3 float5 = math.normalize(math.cross(normalAxis, forward));
		float num2 = MathF.PI * (3f - Mathf.Sqrt(5f));
		for (int j = 0; j < numPoints; j++)
		{
			float num3 = Mathf.Sqrt((float)j / (float)numPoints) * radius;
			float x2 = (float)j * num2;
			float num4 = num3 * math.cos(x2);
			float num5 = num3 * math.sin(x2);
			float3 relativeLocation = num4 * forward + num5 * float5;
			points.Add(new GeometryPoint
			{
				RelativeLocation = relativeLocation
			});
		}
	}

	public static void GenerateRectanglePoints(List<GeometryPoint> points, int numPoints, float width, float height, float3 forwardAxis, float3 normalAxis)
	{
		if (points == null)
		{
			return;
		}
		float3 float5 = math.normalize(math.cross(normalAxis, forwardAxis));
		float3 float6 = math.normalize(math.cross(normalAxis, float5));
		int num = (int)math.floor(math.sqrt((float)numPoints * height / width));
		int num2 = (int)math.floor(numPoints / num);
		float num3 = width / (float)(num2 - 1);
		float num4 = height / (float)(num - 1);
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num2; j++)
			{
				float x = (float)j * num3 - width / 2f;
				float y = (float)i * num4 - height / 2f;
				float3 float7 = new float3(x, y, 0f);
				float3 relativeLocation = float7.x * float5 + float7.y * float6;
				points.Add(new GeometryPoint
				{
					RelativeLocation = relativeLocation,
					OptionalRow = i,
					OptionalColumn = j
				});
			}
		}
	}

	public static void GenerateSectorPoints(List<GeometryPoint> points, int numPoints, float radius, float degrees, float3 forwardAxis, float3 normalAxis)
	{
	}
}
