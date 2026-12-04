using UnityEngine;

namespace LogicTimeLineTools;

public static class MathTool
{
	public static Vector3 ChageDir(Vector3 dir, float angle)
	{
		if (angle == 0f)
		{
			return dir;
		}
		return Quaternion.AngleAxis(angle, Vector3.up) * dir;
	}

	public static void RotaToTarget_Com(this Transform transform, Component target, float lerp = 1f)
	{
		if (target != null)
		{
			transform.RotaToTarget(target.transform, lerp);
		}
	}

	public static void RotaToTarget(this Transform transform, Transform target, float lerp = 1f)
	{
		if (target != null)
		{
			transform.RotaToPos(target.position, lerp);
		}
	}

	public static bool RoateY_Slow(this Transform transform, Vector3 targetPos, float rotationSpeed, float minDetal = 1f)
	{
		Vector3 forward = targetPos - transform.position;
		forward.y = 0f;
		Quaternion quaternion = Quaternion.LookRotation(forward);
		transform.rotation = Quaternion.RotateTowards(transform.rotation, quaternion, rotationSpeed);
		if (Mathf.Abs(Quaternion.Angle(transform.rotation, quaternion)) <= minDetal)
		{
			return true;
		}
		return false;
	}

	public static void RotaToPos(this Transform transform, Vector3 wordlPos, float lerp = 1f)
	{
		wordlPos.y = transform.position.y;
		Quaternion b = Quaternion.LookRotation(wordlPos - transform.position);
		transform.rotation = Quaternion.Slerp(transform.rotation, b, lerp);
	}

	public static Vector3 GetBezierPoint2(Vector3 begin, Vector3 end, Vector3 handle, float t)
	{
		float num = Mathf.Pow(1f - t, 2f);
		float x = num * begin.x + 2f * t * (1f - t) * handle.x + t * t * end.x;
		float y = num * begin.y + 2f * t * (1f - t) * handle.y + t * t * end.y;
		float z = num * begin.z + 2f * t * (1f - t) * handle.z + t * t * end.z;
		return new Vector3(x, y, z);
	}

	public static Vector3 GetBezierPoint2_Speed(Vector3 begin, Vector3 end, Vector3 handle, float t)
	{
		float num = 2f * t - 2f;
		float x = num * begin.x + (2f - 4f * t) * handle.x + 2f * t * end.x;
		float y = num * begin.y + (2f - 4f * t) * handle.y + 2f * t * end.y;
		float z = num * begin.z + (2f - 4f * t) * handle.z + 2f * t * end.z;
		return new Vector3(x, y, z);
	}

	public static Vector3 GetBezierPoint3(float time, Vector3 startPosition, Vector3 endPosition, Vector3 startTangent, Vector3 endTangent)
	{
		float num = 1f - time;
		float num2 = time * time;
		float num3 = num * num;
		float num4 = num3 * num;
		float num5 = num2 * time;
		return num4 * startPosition + 3f * num3 * time * startTangent + 3f * num * num2 * endTangent + num5 * endPosition;
	}

	public static Vector3 LinearVec3(Vector3 start, Vector3 end, float t)
	{
		end -= start;
		return end * t + start;
	}
}
