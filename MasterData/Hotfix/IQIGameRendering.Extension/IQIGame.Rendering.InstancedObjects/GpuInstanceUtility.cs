using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

internal static class GpuInstanceUtility
{
	public static GpuInstanceData Create(in InstancePose pose, in float4x4 localToRoot, float selectionIntensity, float invalidIntensity)
	{
		float4x4 m = math.mul(InstanceGridUtility.ToMatrix(in pose), localToRoot);
		float4x4 float4x5 = math.inverse(m);
		return new GpuInstanceData
		{
			ObjectToWorldC0 = m.c0,
			ObjectToWorldC1 = m.c1,
			ObjectToWorldC2 = m.c2,
			ObjectToWorldC3 = m.c3,
			WorldToObjectC0 = float4x5.c0,
			WorldToObjectC1 = float4x5.c1,
			WorldToObjectC2 = float4x5.c2,
			WorldToObjectC3 = float4x5.c3,
			SelectionIntensity = selectionIntensity,
			InvalidIntensity = invalidIntensity
		};
	}

	public static Matrix4x4 ToUnityObjectToWorld(in float4x4 objectToWorld)
	{
		Matrix4x4 result = default;
		result.SetColumn(0, ToVector4(objectToWorld.c0));
		result.SetColumn(1, ToVector4(objectToWorld.c1));
		result.SetColumn(2, ToVector4(objectToWorld.c2));
		result.SetColumn(3, ToVector4(objectToWorld.c3));
		return result;
	}

	public static float4x4 ToFloat4x4(in Matrix4x4 matrix)
	{
		return new float4x4(ToFloat4(matrix.GetColumn(0)), ToFloat4(matrix.GetColumn(1)), ToFloat4(matrix.GetColumn(2)), ToFloat4(matrix.GetColumn(3)));
	}

	private static Vector4 ToVector4(float4 value)
	{
		return new Vector4(value.x, value.y, value.z, value.w);
	}

	private static float4 ToFloat4(Vector4 value)
	{
		return new float4(value.x, value.y, value.z, value.w);
	}
}
