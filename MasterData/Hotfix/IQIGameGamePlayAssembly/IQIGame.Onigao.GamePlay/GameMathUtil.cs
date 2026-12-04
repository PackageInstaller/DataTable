using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public static class GameMathUtil
{
	public static Rect GetRectRangeV2(float centerx, float centerz, float halfSize)
	{
		float x = centerx - halfSize;
		float y = centerz - halfSize;
		float width = halfSize * 2f;
		float height = halfSize * 2f;
		return new Rect(x, y, width, height);
	}

	public static Rect GetRectRangeV2(Vector3 centerPos, float halfSize)
	{
		float x = centerPos.x - halfSize;
		float y = centerPos.z - halfSize;
		float width = halfSize * 2f;
		float height = halfSize * 2f;
		return new Rect(x, y, width, height);
	}

	public static Quaternion IntEuler2Quaternion(int intEuler)
	{
		int num = intEuler >> 18;
		int num2 = (intEuler >> 9) & 0x1FF;
		int num3 = intEuler & 0x1FF;
		return Quaternion.Euler(num, num2, num3);
	}

	public static Vector3 IntEulerToVector3(int intEuler)
	{
		Vector3 result = default;
		result.x = intEuler >> 18;
		result.y = (intEuler >> 9) & 0x1FF;
		result.z = intEuler & 0x1FF;
		return result;
	}

	public static Vector3 IntEulerToDirection(int intEuler)
	{
		int num = intEuler >> 18;
		int num2 = (intEuler >> 9) & 0x1FF;
		int num3 = intEuler & 0x1FF;
		return Quaternion.Euler(num, num2, num3) * Vector3.forward;
	}

	public static int Quaternion2Int(Quaternion q)
	{
		Vector3 eulerAngles = q.eulerAngles;
		int num = (int)eulerAngles.x % 360;
		int num2 = (int)eulerAngles.y % 360;
		int num3 = (int)eulerAngles.z % 360;
		return (num << 18) | (num2 << 9) | num3;
	}

	public static int Euler2Int(Vector3 euler)
	{
		return ((int)euler.x << 18) | ((int)euler.y << 9) | (int)euler.z;
	}

	public static int GetRotationYFromInt(int intEuler)
	{
		return (intEuler >> 9) & 0x1FF;
	}

	public static float LogicValue2Float(float x)
	{
		return x / 100f;
	}

	public static float Float2LogicValue(float x)
	{
		return x * 100f;
	}

	public static Vector3 LogicPos2UnityPosV2(float x, float z)
	{
		return new Vector3(x / 100f, z / 100f);
	}

	public static Vector3 LogicPos2UnityPos(float x, float y, float z)
	{
		return new Vector3(x / 100f, y / 100f, z / 100f);
	}

	public static Vector3 LogicPos2UnityPos(IQIGame.Onigao.Framework.Vector3Int logicPos)
	{
		return new Vector3((float)logicPos.x / 100f, (float)logicPos.y / 100f, (float)logicPos.z / 100f);
	}

	public static Vector3Logic UnityPos2LogicPos(Vector3 position)
	{
		return new Vector3Logic(position.x * 100f, position.y * 100f, position.z * 100f);
	}

	public static IQIGame.Onigao.Framework.Vector3Int UnityPos2LogicPosInt(Vector3 position)
	{
		return new IQIGame.Onigao.Framework.Vector3Int((int)Math.Round(position.x * 100f), (int)Math.Round(position.y * 100f), (int)Math.Round(position.z * 100f));
	}

	public static IQIGame.Onigao.Framework.Vector3Int UnityPos2LogicPosInt(float x, float y, float z)
	{
		return new IQIGame.Onigao.Framework.Vector3Int((int)Math.Round(x * 100f), (int)Math.Round(y * 100f), (int)Math.Round(z * 100f));
	}

	public static Vector3 Rect2OBBSize(IQIGame.Onigao.Game.RectInt rect, float height)
	{
		return new Vector3((float)rect.Width / 100f, height, (float)rect.Height / 100f);
	}

	public static Vector2 Rect2OBBSizeV2(IQIGame.Onigao.Game.RectInt rect)
	{
		return new Vector2((float)rect.Width / 100f, (float)rect.Height / 100f);
	}

	public static Vector3 GetRectOffset(IQIGame.Onigao.Game.RectInt rect)
	{
		return new Vector3((float)rect.X / 100f, 0f, (float)rect.Y / 100f);
	}

	public static Vector2 GetRectOffsetV2(IQIGame.Onigao.Game.RectInt rect)
	{
		return new Vector2((float)rect.X / 100f, (float)rect.Y / 100f);
	}

	public static bool IsAxisRotationInRange(float eulerAngle1, float eulerAngle2, float range)
	{
		return Mathf.Abs(Mathf.DeltaAngle(eulerAngle1, eulerAngle2)) < range;
	}

	public static float WrapAngle(float angle)
	{
		angle %= 360f;
		if (angle < 0f)
		{
			angle += 360f;
		}
		return angle;
	}

	public static float AngleDifference(float srcAngle, float targetAngle)
	{
		float num = (targetAngle - srcAngle + 180f) % 360f - 180f;
		if (!(num < -180f))
		{
			return num;
		}
		return num + 360f;
	}

	public static void LogicObstacleInfo2Meter()
	{
	}

	public static void ObstacleInfo2RecastBox(Vector3 entityPos, ObstacleInfo info, float[] center, float[] halfBounds, float rotationY)
	{
		Vector3 vector;
		if (info.x == 0 && info.y == 0)
		{
			vector = entityPos;
		}
		else
		{
			float x = LogicValue2Float(info.x);
			float z = LogicValue2Float(info.y);
			if (rotationY == 0f)
			{
				vector = entityPos + new Vector3(x, 0f, z);
			}
			else
			{
				Vector3 vector2 = RotateOffset(new Vector3(x, 0f, z), rotationY);
				vector = entityPos + vector2;
			}
		}
		center[0] = 0f - vector.x;
		center[1] = entityPos.y + (float)info.height / 2f;
		center[2] = vector.z;
		halfBounds[0] = (float)info.rectW / 2f;
		halfBounds[1] = (float)info.height / 2f;
		halfBounds[2] = (float)info.rectH / 2f;
	}

	public static Vector3 RotateOffset(Vector3 offset, float rotationY)
	{
		float num = rotationY * MathLogic.Deg2Rad;
		double num2 = Math.Cos(num);
		double num3 = Math.Sin(num);
		double num4 = (double)offset.x * num2 + (double)offset.z * num3;
		return new Vector3(z: (float)((double)(0f - offset.x) * num3 + (double)offset.z * num2), x: (float)num4, y: offset.y);
	}

	public static int GetIntDigitalNum(int intNum)
	{
		if (intNum != 0)
		{
			return (int)Math.Floor(Math.Log10(intNum) + 1.0);
		}
		return 1;
	}

	public static void IntToList(int number, List<int> numList)
	{
		if (number < 0)
		{
			LogGame.LogError("参数错误，该方法不支持负数。");
			return;
		}
		numList.Clear();
		if (number == 0)
		{
			numList.Add(0);
			return;
		}
		while (number > 0)
		{
			numList.Add(number % 10);
			number /= 10;
		}
		numList.Reverse();
	}
}
