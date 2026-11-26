using System;
using AK.Wwise;
using Lens.Gameplay.Managers.WorldScene.Streaming;
using UnityEngine;

namespace Lens.Gameplay.RefLibs.Criware;

public class SoundAreaUtility
{
	public static Vector3 GetClosestPointOfLine(Vector3 point1, Vector3 point2, Vector3 pointTarget)
	{
		Vector3 lhs = point2 - point1;
		Vector3 rhs = pointTarget - point1;
		float magnitude = lhs.magnitude;
		float value = Vector3.Dot(lhs, rhs) / magnitude;
		value = Mathf.Clamp(value, 0f, magnitude);
		return lhs.normalized * value + point1;
	}

	public static Vector3 GetClosestPointOfBox(Vector3 size, Vector3 pointTarget)
	{
		pointTarget.x = Mathf.Clamp(pointTarget.x, (0f - size.x) / 2f, size.x / 2f);
		pointTarget.y = Mathf.Clamp(pointTarget.y, (0f - size.y) / 2f, size.y / 2f);
		pointTarget.z = Mathf.Clamp(pointTarget.z, (0f - size.z) / 2f, size.z / 2f);
		return pointTarget;
	}

	public static Vector3 GetClosestPointOfPlane(Vector3 size, Vector3 pointTarget)
	{
		pointTarget.x = Mathf.Clamp(pointTarget.x, (0f - size.x) / 2f, size.x / 2f);
		pointTarget.y = 0f;
		pointTarget.z = Mathf.Clamp(pointTarget.z, (0f - size.y) / 2f, size.y / 2f);
		return pointTarget;
	}

	public static Vector3 GetClosestPointOfPolygon(Vector3[] points, float height, Vector3 pointTarget)
	{
		if (points.Length == 0)
		{
			return Vector3.zero;
		}
		float num = 0f;
		Vector3 result = pointTarget;
		int num2 = points.Length;
		if (!IsPointIn2DPolygon(points, pointTarget))
		{
			for (int i = 0; i < num2; i++)
			{
				Vector3 point = points[i];
				Vector3 point2 = points[(i + 1) % num2];
				Vector3 closestPointOfLine = GetClosestPointOfLine(point, point2, pointTarget);
				float sqrMagnitude = (pointTarget - closestPointOfLine).sqrMagnitude;
				if (i == 0 || sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = closestPointOfLine;
				}
			}
		}
		result.y = Mathf.Clamp(pointTarget.y, 0f, height);
		return result;
	}

	public static Vector3 GetClosestPointOfPolygon(ReadOnlySpan<Vector3> points, float height, Vector3 pointTarget)
	{
		if (points.Length == 0)
		{
			return Vector3.zero;
		}
		float num = 0f;
		Vector3 result = pointTarget;
		int length = points.Length;
		if (!IsPointIn2DPolygon(points, pointTarget))
		{
			for (int i = 0; i < length; i++)
			{
				Vector3 point = points.get_Item(i);
				Vector3 point2 = points.get_Item((i + 1) % length);
				Vector3 closestPointOfLine = GetClosestPointOfLine(point, point2, pointTarget);
				float sqrMagnitude = (pointTarget - closestPointOfLine).sqrMagnitude;
				if (i == 0 || sqrMagnitude < num)
				{
					num = sqrMagnitude;
					result = closestPointOfLine;
				}
			}
		}
		result.y = Mathf.Clamp(pointTarget.y, 0f, height);
		return result;
	}

	public static bool IsPointIn3DPolygon(Vector3[] points, float height, Vector3 pointTarget)
	{
		if (pointTarget.y < 0f || pointTarget.x > height)
		{
			return false;
		}
		return IsPointIn2DPolygon(points, pointTarget);
	}

	public static bool IsPointIn2DPolygon(ReadOnlySpan<Vector3> points, Vector3 pointTarget)
	{
		int length = points.Length;
		int num = 0;
		for (int i = 0; i < length; i++)
		{
			Vector3 vector = points.get_Item(i);
			Vector3 vector2 = points.get_Item((i + 1) % length);
			if (!Mathf.Approximately(vector.z, vector2.z) && !(pointTarget.z < Mathf.Min(vector.z, vector2.z)) && !(pointTarget.z >= Mathf.Max(vector.z, vector2.z)) && (pointTarget.z - vector.z) * (vector2.x - vector.x) / (vector2.z - vector.z) + vector.x > pointTarget.x)
			{
				num++;
			}
		}
		return num % 2 == 1;
	}

	public static bool IsPointIn2DPolygon(Vector3[] points, Vector3 pointTarget)
	{
		int num = points.Length;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			Vector3 vector = points[i];
			Vector3 vector2 = points[(i + 1) % num];
			if (!Mathf.Approximately(vector.z, vector2.z) && !(pointTarget.z < Mathf.Min(vector.z, vector2.z)) && !(pointTarget.z >= Mathf.Max(vector.z, vector2.z)) && (pointTarget.z - vector.z) * (vector2.x - vector.x) / (vector2.z - vector.z) + vector.x > pointTarget.x)
			{
				num2++;
			}
		}
		return num2 % 2 == 1;
	}

	public static SoundAreaData GetSoundAreaData(SoundArea soundArea)
	{
		SoundAreaData soundAreaData = new SoundAreaData();
		soundAreaData.hashId = soundArea.GetHashCode();
		soundArea.RefreshChildSource();
		soundAreaData.position = soundArea.transform.position;
		soundAreaData.rotation = soundArea.transform.rotation;
		soundAreaData.areaType = soundArea.areaType;
		soundAreaData.point1V3 = soundArea.point1V3;
		soundAreaData.point2V3 = soundArea.point2V3;
		soundAreaData.sizeV3 = soundArea.sizeV3;
		soundAreaData.soundHashIds = new int[soundArea.sources.Length];
		for (int i = 0; i < soundAreaData.soundHashIds.Length; i++)
		{
			WwiseSource wwiseSource = soundArea.sources[i];
			soundAreaData.soundHashIds[i] = wwiseSource.GetHashCode();
		}
		soundAreaData.pointV3s = new Vector3[soundArea.pointV3s.Length];
		Array.Copy(soundArea.pointV3s, soundAreaData.pointV3s, soundArea.pointV3s.Length);
		soundAreaData.height = soundArea.height;
		return soundAreaData;
	}
}
