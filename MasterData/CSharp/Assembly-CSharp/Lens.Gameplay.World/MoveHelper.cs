using System;
using Lens.Framework.Managers;
using UnityEngine;

namespace Lens.Gameplay.World;

public class MoveHelper
{
	public static Vector3 InputDirToVelocity(Vector2 dir, float speed, EMoveMode moveMode = EMoveMode.normal, Transform dirTran = null)
	{
		Vector3 result = Vector3.zero;
		if (dir != Vector2.zero)
		{
			result = ToDelta(dir, moveMode, dirTran) * speed;
		}
		return result;
	}

	public static Vector3 ToDelta(Vector2 dir, EMoveMode moveMode = EMoveMode.normal, Transform transform = null)
	{
		Transform transform2 = ((CameraManager.mainCamera == null) ? Camera.main.transform : CameraManager.mainCamera.transform);
		if ((bool)transform)
		{
			transform2 = transform;
		}
		if (!transform2)
		{
			return Vector3.zero;
		}
		Vector3 vector = transform2.right.normalized * dir.x;
		Vector3 vector2 = transform2.forward;
		if (vector2.normalized.z == 0f)
		{
			vector2 = transform2.up;
		}
		if (moveMode == EMoveMode.normal)
		{
			vector.y = 0f;
			vector2.y = 0f;
		}
		vector2 = vector2.normalized * dir.y;
		return (vector + vector2).normalized;
	}

	public static Quaternion VelocityToRotation(Vector3 velocity, EMoveMode moveMode = EMoveMode.normal)
	{
		if (moveMode == EMoveMode.normal)
		{
			velocity.y = 0f;
		}
		return Quaternion.LookRotation(velocity);
	}

	public static Vector3 DeltaLinnerRotate(Vector3 curForward, Vector3 targetForward, float angularSpeed, EMoveMode moveMode = EMoveMode.normal)
	{
		if (moveMode == EMoveMode.normal)
		{
			targetForward.y = 0f;
		}
		if (targetForward != Vector3.zero)
		{
			targetForward.Normalize();
			float maxRadiansDelta = Time.deltaTime * angularSpeed * (MathF.PI / 180f);
			Vector3 vector = Vector3.RotateTowards(curForward, targetForward, maxRadiansDelta, float.MaxValue);
			if (vector != Vector3.zero)
			{
				curForward = vector;
			}
		}
		return curForward;
	}

	public static Quaternion DeltaLinnerRotate(Quaternion curForward, Quaternion targetForward, float angularSpeed)
	{
		float maxDegreesDelta = Time.deltaTime * angularSpeed;
		curForward = Quaternion.RotateTowards(curForward, targetForward, maxDegreesDelta);
		return curForward;
	}

	public static float DampSpeedRateByRemainingDistance(float remainingSqrDistance, float approachDistance, float stoppingDistance)
	{
		if (approachDistance < stoppingDistance)
		{
			Debug.LogError(string.Format("ERROR: {0}({1}) should be less than {2}({3}).", "stoppingDistance", stoppingDistance, "approachDistance", approachDistance));
		}
		if (remainingSqrDistance <= stoppingDistance * stoppingDistance)
		{
			return 0f;
		}
		if (remainingSqrDistance > approachDistance * approachDistance)
		{
			return 1f;
		}
		float num = Mathf.Sqrt(remainingSqrDistance) / approachDistance;
		return Mathf.Min((num < 0.5f) ? (num * 2f - Mathf.Pow(2f, 3f) * Mathf.Pow(num, 4f)) : (num * 2f - (1f - Mathf.Pow(-2f * num + 2f, 4f) / 2f)), 1f);
	}

	public static float DampSpeedRateByDeflection(float originalSpeed, float deflectionAngle)
	{
		deflectionAngle = Mathf.Abs(deflectionAngle);
		float num = 1f - deflectionAngle / 180f;
		return originalSpeed * num;
	}
}
