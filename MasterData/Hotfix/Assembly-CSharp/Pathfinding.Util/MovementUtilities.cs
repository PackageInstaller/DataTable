using System;
using UnityEngine;

namespace Pathfinding.Util;

public static class MovementUtilities
{
	public static Vector2 ClampVelocity(Vector2 velocity, float maxSpeed, float slowdownFactor, bool slowWhenNotFacingTarget, Vector2 forward)
	{
		float num = maxSpeed * Mathf.Sqrt(Mathf.Min(1f, slowdownFactor));
		if (slowWhenNotFacingTarget && (forward.x != 0f || forward.y != 0f))
		{
			Vector2 lhs = VectorMath.Normalize(velocity, out var magnitude);
			float num2 = Vector2.Dot(lhs, forward);
			float num3 = Mathf.Clamp(num2 + 0.707f, 0.2f, 1f);
			num *= num3;
			magnitude = Mathf.Min(magnitude, num);
			float f = Mathf.Min(Mathf.Acos(Mathf.Clamp(num2, -1f, 1f)), (20f + 180f * Mathf.Clamp01(1f - slowdownFactor)) * (MathF.PI / 180f));
			float num4 = Mathf.Sin(f);
			float num5 = Mathf.Cos(f);
			num4 *= Mathf.Sign(lhs.x * forward.y - lhs.y * forward.x);
			return new Vector2(forward.x * num5 + forward.y * num4, forward.y * num5 - forward.x * num4) * magnitude;
		}
		return Vector2.ClampMagnitude(velocity, num);
	}

	public static Vector2 CalculateAccelerationToReachPoint(Vector2 deltaPosition, Vector2 targetVelocity, Vector2 currentVelocity, float acceleration, float maxSpeed)
	{
		if (targetVelocity == Vector2.zero)
		{
			float num = 0.01f;
			float num2 = 10f;
			float num3 = acceleration * acceleration;
			while (num2 - num > 0.01f)
			{
				float num4 = (num2 + num) * 0.5f;
				Vector2 vector = (6f * deltaPosition - 4f * num4 * currentVelocity) / (num4 * num4);
				Vector2 vector2 = 6f * (num4 * currentVelocity - 2f * deltaPosition) / (num4 * num4 * num4);
				if (vector.sqrMagnitude > num3 || (vector + vector2 * num4).sqrMagnitude > num3)
				{
					num = num4;
				}
				else
				{
					num2 = num4;
				}
			}
			Vector2 vector3 = (6f * deltaPosition - 4f * num2 * currentVelocity) / (num2 * num2);
			Vector2 vector4 = new Vector2(currentVelocity.y, 0f - currentVelocity.x);
			return Vector3.ClampMagnitude(vector3 + 1f * Vector3.Dot(vector3, vector4) / Mathf.Max(0.0001f, vector4.sqrMagnitude) * vector4, acceleration);
		}
		float magnitude = currentVelocity.magnitude;
		Vector2 vector5 = VectorMath.Normalize(targetVelocity, out var magnitude2);
		float magnitude3 = deltaPosition.magnitude;
		return Vector2.ClampMagnitude(((deltaPosition - vector5 * Math.Min(0.5f * magnitude3 * magnitude2 / (magnitude + magnitude2), maxSpeed * 1.5f)).normalized * maxSpeed - currentVelocity) * 10f, acceleration);
	}
}
