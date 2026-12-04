using CSnap.Core;
using CSnap.Math;
using Entitas;

namespace CustomGamePlay;

internal class PerformanceUtil
{
	public static float3 GetRotation(World world, Entity PawnEntity, float3 rotOrigin, float2 rot)
	{
		rot *= PawnUtil.GetSensitivityRatio(PawnEntity, world);
		return GetRotation(rotOrigin, rot);
	}

	public static float3 GetRotation(float3 rotOrigin, float2 rot)
	{
		float3 zero = float3.zero;
		zero.y = rot.x;
		zero.x = 0f - rot.y;
		return ClampRotation(ClampRotation180(rotOrigin + zero));
	}

	public static float3 ClampRotation180(float3 rotAngle)
	{
		rotAngle.z = 0f;
		return rotAngle;
	}

	public static float3 ClampRotation(float3 eulerAngle)
	{
		if (eulerAngle.x < -89f || eulerAngle.x > 89f)
		{
			eulerAngle.x = math.clamp(eulerAngle.x, -89f, 89f);
		}
		return eulerAngle;
	}
}
