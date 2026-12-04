using System;
using CSnap.Math;
using CustomGamePlay.Math;
using UnityEngine;

namespace CustomGamePlay;

public static class MathExtendUtils
{
	private const float SmallNumber = 1E-08f;

	private const float Epsilon = 0.0001f;

	public const float kNegligibleResidual = 0.01f;

	private const float kLogNegligibleResidual = -4.6051702f;

	public static float3 GetNormalizeEulerAngle(quaternion qua)
	{
		return NormalizeEulerAngles(qua.ToEular());
	}

	public static float3 NormalizeEulerAngles(float3 eulerAngles)
	{
		eulerAngles.x = NormalizeAngle(eulerAngles.x);
		eulerAngles.y = NormalizeAngle(eulerAngles.y);
		eulerAngles.z = NormalizeAngle(eulerAngles.z);
		return eulerAngles;
		static float NormalizeAngle(float angle)
		{
			angle = (angle + 180f) % 360f;
			if (angle < 0f)
			{
				angle += 360f;
			}
			return angle - 180f;
		}
	}

	public static float3 RandomUnitVectorInConeInDegrees(float3 coneDir, float coneHalfAngleInDegrees)
	{
		if (coneHalfAngleInDegrees < 0.01f)
		{
			return coneDir;
		}
		Vector2 insideUnitCircle = UnityEngine.Random.insideUnitCircle;
		if (Mathf.Abs(insideUnitCircle.x) < 0.01f && Mathf.Abs(insideUnitCircle.y) < 0.01f)
		{
			return coneDir;
		}
		float f = coneHalfAngleInDegrees * (MathF.PI / 180f);
		float z = 1f / Mathf.Tan(f);
		Vector3 vector = new Vector3(insideUnitCircle.x, insideUnitCircle.y, z);
		Quaternion quaternion2 = Quaternion.FromToRotation(Vector3.forward, vector.normalized);
		return (Quaternion.FromToRotation(Vector3.forward, coneDir.ToVector3()) * quaternion2 * Vector3.forward).ToFloat3();
	}

	public static float FInterpConstantTo(float current, float target, float deltaTime, float interpSpeed)
	{
		float x = target - current;
		if (math.abs(x) < 1E-08f)
		{
			return target;
		}
		float num = math.abs(interpSpeed) * deltaTime;
		return current + math.clamp(x, 0f - num, num);
	}

	public static float FInterpSmoothStepTo(float current, float target, float deltaTime, float interpSpeed)
	{
		if (math.abs(target - current) < 1E-08f)
		{
			return target;
		}
		float s = math.smoothstep(0f, 1f, deltaTime * interpSpeed);
		return math.lerp(current, target, s);
	}

	public static bool IsPointInCircle(float3 point, float3 center, float radius)
	{
		float num = point.x - center.x;
		float num2 = point.z - center.z;
		float num3 = radius * radius;
		return num * num + num2 * num2 <= num3;
	}

	public static float Damp(float initial, float dampTime, float deltaTime)
	{
		if (dampTime < 0.0001f || Mathf.Abs(initial) < 0.0001f)
		{
			return initial;
		}
		if (deltaTime < 0.0001f)
		{
			return 0f;
		}
		float num = 4.6051702f / dampTime;
		return initial * (1f - Mathf.Exp((0f - num) * deltaTime));
	}

	public static float3 SubtractRotation(quaternion q1, quaternion q2)
	{
		return math.degrees(math.mul(math.inverse(q2), q1).ToEular());
	}

	public static Quaternion SubtractRotation(Quaternion q1, Quaternion q2)
	{
		return Quaternion.Inverse(q2) * q1;
	}

	public static ushort Clamp(ushort x, ushort minA, ushort maxB)
	{
		return max(minA, min(maxB, x));
	}

	public static ushort min(ushort a, ushort b)
	{
		if (a < b)
		{
			return a;
		}
		return b;
	}

	public static ushort max(ushort a, ushort b)
	{
		if (a > b)
		{
			return a;
		}
		return b;
	}

	public static bool IsInCylindricalRange(float3 basePosition, float3 targetPosition, float radius, float heightLimit)
	{
		bool flag = math.distancesq(new float3(basePosition.x, 0f, basePosition.z), new float3(targetPosition.x, 0f, targetPosition.z)) <= radius * radius;
		float num = math.abs(targetPosition.y - basePosition.y);
		bool flag2 = num >= 0f && num <= heightLimit;
		return flag & flag2;
	}

	public static float DistanceFormPointToLine(float3 point, float3 linePos, float3 lineDir)
	{
		Vector3 vector = point.ToVector3() - linePos.ToVector3();
		Vector3 vector2 = Vector3.Project(vector, lineDir.ToVector3());
		return (vector - vector2).magnitude;
	}

	public static float DistanceFormPointToLine(Vector3 point, Vector3 linePos, Vector3 lineDir)
	{
		Vector3 vector = point - linePos;
		Vector3 vector2 = Vector3.Project(vector, lineDir);
		return (vector - vector2).magnitude;
	}

	public static bool IsPlayerLookingAtMe(float3 start, quaternion lookRotation, float3 end, float angleTolerance)
	{
		float3 y = math.normalize(end - start);
		return math.degrees(math.acos(math.dot(math.forward(lookRotation), y))) < angleTolerance;
	}

	public static bool DoesPathCrossCircle(Vector3 start, Vector3 end, Vector3 circleCenter, float radius)
	{
		Vector3 vector = end - start;
		Vector3 vector2 = start - circleCenter;
		float num = Vector3.Dot(vector, vector);
		float num2 = 2f * Vector3.Dot(vector2, vector);
		float num3 = Vector3.Dot(vector2, vector2) - radius * radius;
		float num4 = num2 * num2 - 4f * num * num3;
		if (num4 < 0f)
		{
			return false;
		}
		num4 = Mathf.Sqrt(num4);
		float num5 = (0f - num2 - num4) / (2f * num);
		float num6 = (0f - num2 + num4) / (2f * num);
		if (num5 >= 0f && num5 <= 1f)
		{
			return true;
		}
		if (num6 >= 0f && num6 <= 1f)
		{
			return true;
		}
		return false;
	}
}
