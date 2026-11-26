using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class TaskCameraGazeProtectRing
{
	private const float DIR_EPSILON = 1E-08f;

	private const float PROTECT_DIR_ROTATE_SPEED = 10f;

	private const float PROTECT_EPSILON = 0.0001f;

	private const float PROTECT_EXIT_RADIUS_SCALE = 1.1f;

	private const float PROTECT_WEIGHT_IN_SPEED = 8f;

	private const float PROTECT_WEIGHT_OUT_SPEED = 4f;

	public static Vector3 Solve(ref TaskCameraGazeProtectState state, Vector3 desiredCameraPos, Vector3 lookAtWorld, float protectRadius, Vector3 referenceCameraPos, Vector3 fallbackOutwardDir, float dt)
	{
		if (protectRadius <= 0f)
		{
			state.active = false;
			state.weight = 0f;
			return desiredCameraPos;
		}
		Vector3 vector = desiredCameraPos - lookAtWorld;
		vector.y = 0f;
		float magnitude = vector.magnitude;
		Vector3 vector2 = referenceCameraPos - lookAtWorld;
		vector2.y = 0f;
		float magnitude2 = vector2.magnitude;
		float num = protectRadius * 1.1f;
		if (!state.active)
		{
			if (magnitude < protectRadius)
			{
				state.active = true;
			}
		}
		else if (magnitude > num)
		{
			state.active = false;
		}
		float num2 = (state.active ? 1f : 0f);
		if (dt > 0f)
		{
			float num3 = (state.active ? 8f : 4f);
			state.weight = Mathf.MoveTowards(state.weight, num2, num3 * dt);
		}
		else
		{
			state.weight = num2;
		}
		Vector3 targetDir = ((magnitude2 > 0.0001f) ? (vector2 / magnitude2) : fallbackOutwardDir.normalized);
		UpdateOutwardDir(ref state, targetDir, fallbackOutwardDir, dt);
		Vector3 b = lookAtWorld + state.outwardDir * protectRadius;
		b.y = desiredCameraPos.y;
		float t = Mathf.Clamp01((protectRadius - magnitude) / Mathf.Max(protectRadius, 0.0001f));
		float t2 = Mathf.SmoothStep(0f, 1f, t) * state.weight;
		return Vector3.Lerp(desiredCameraPos, b, t2);
	}

	private static void UpdateOutwardDir(ref TaskCameraGazeProtectState state, Vector3 targetDir, Vector3 fallbackDir, float dt)
	{
		Vector3 vector = fallbackDir;
		vector.y = 0f;
		if (vector.sqrMagnitude <= 1E-08f)
		{
			vector = Vector3.back;
		}
		if (!state.hasOutwardDir)
		{
			state.outwardDir = targetDir;
			state.hasOutwardDir = true;
		}
		else if (dt > 0f)
		{
			state.outwardDir = Vector3.RotateTowards(state.outwardDir, targetDir, 10f * dt, 0f);
		}
		else
		{
			state.outwardDir = targetDir;
		}
		if (state.outwardDir.sqrMagnitude <= 1E-08f)
		{
			state.outwardDir = vector.normalized;
		}
		else
		{
			state.outwardDir.Normalize();
		}
	}
}
