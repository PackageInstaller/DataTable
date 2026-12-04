using System;
using UnityEngine;

namespace BoBo.CharacterControllerFramework.Internal;

public static class GizmosUtility
{
	public static readonly Color defaultColliderColor = new Color(0.568f, 0.956f, 0.545f, 0.752f);

	public static void DrawCircle(Vector3 center, Vector3 normal, float radius, int resolution = 9)
	{
		Vector3 vector = Vector3.Slerp(normal, -normal, 0.5f);
		Vector3 vector2 = Vector3.Cross(normal, vector);
		vector *= radius;
		vector2 *= radius;
		float num = 0f;
		float num2 = MathF.PI / (2f * (float)resolution);
		float num3 = 1f;
		float num4 = 0f;
		Vector3 vector3 = center + num3 * vector + num4 * vector2;
		Vector3 vector4 = center - num3 * vector + num4 * vector2;
		Vector3 vector5 = center + num3 * vector - num4 * vector2;
		Vector3 vector6 = center - num3 * vector - num4 * vector2;
		for (int i = 0; i < resolution; i++)
		{
			num += num2;
			num3 = Mathf.Cos(num);
			num4 = Mathf.Sin(num);
			Vector3 vector7 = center + num3 * vector + num4 * vector2;
			Vector3 vector8 = center - num3 * vector + num4 * vector2;
			Vector3 vector9 = center + num3 * vector - num4 * vector2;
			Vector3 vector10 = center - num3 * vector - num4 * vector2;
			Gizmos.DrawLine(vector3, vector7);
			Gizmos.DrawLine(vector4, vector8);
			Gizmos.DrawLine(vector5, vector9);
			Gizmos.DrawLine(vector6, vector10);
			vector3 = vector7;
			vector4 = vector8;
			vector5 = vector9;
			vector6 = vector10;
		}
	}

	public static void DrawWireCapsule(Vector3 lowerCenter, Vector3 upperCenter, float radius, int resolution = 9)
	{
		int num = 4 * resolution;
		Vector3 vector = (upperCenter - lowerCenter).normalized;
		if (vector.magnitude == 0f)
		{
			vector = Vector3.up;
		}
		Quaternion quaternion = Quaternion.FromToRotation(Vector3.up, vector);
		Vector3 vector2 = radius * vector;
		Vector3 vector3 = radius * (quaternion * Vector3.right);
		Vector3 vector4 = radius * (quaternion * Vector3.forward);
		float num2 = 0f;
		float num3 = Mathf.Cos(num2);
		float num4 = Mathf.Sin(num2);
		float num5 = MathF.PI * 2f / (float)num;
		Vector3 vector5 = num3 * vector3 + num4 * vector4;
		Vector3 vector6 = num3 * vector3 + num4 * vector2;
		Vector3 vector7 = num3 * vector4 + num4 * vector2;
		for (int i = 0; i < num; i++)
		{
			if (4 * i % num == 0)
			{
				Gizmos.DrawLine(upperCenter + vector5, lowerCenter + vector5);
			}
			num2 += num5;
			num3 = Mathf.Cos(num2);
			num4 = Mathf.Sin(num2);
			Vector3 vector8 = num3 * vector3 + num4 * vector4;
			Vector3 vector9 = num3 * vector3 + num4 * vector2;
			Vector3 vector10 = num3 * vector4 + num4 * vector2;
			Gizmos.DrawLine(lowerCenter + vector5, lowerCenter + vector8);
			Gizmos.DrawLine(upperCenter + vector5, upperCenter + vector8);
			if (2 * i < num)
			{
				Gizmos.DrawLine(upperCenter + vector6, upperCenter + vector9);
				Gizmos.DrawLine(upperCenter + vector7, upperCenter + vector10);
			}
			else
			{
				Gizmos.DrawLine(lowerCenter + vector6, lowerCenter + vector9);
				Gizmos.DrawLine(lowerCenter + vector7, lowerCenter + vector10);
			}
			vector5 = vector8;
			vector6 = vector9;
			vector7 = vector10;
		}
	}

	public static void DrawGrid(Vector3 center, Vector3 sideA, Vector3 sideB, int subdivisions = 1)
	{
		Vector3 vector = center - 0.5f * (sideB + sideA);
		float num = 1f / (float)subdivisions;
		for (int i = 0; i < subdivisions + 1; i++)
		{
			Gizmos.DrawRay(vector + (float)i * num * sideB, sideA);
			Gizmos.DrawRay(vector + (float)i * num * sideA, sideB);
		}
	}
}
