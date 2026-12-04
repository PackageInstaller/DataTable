using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

internal static class InstanceGridUtility
{
	public const float GridCellSize = 4f;

	public static int3 PositionToCell(float3 position)
	{
		return (int3)math.floor(position / 4f);
	}

	public static float4x4 ToMatrix(in InstancePose pose)
	{
		return float4x4.TRS(pose.Position, pose.Rotation, new float3(pose.UniformScale));
	}

	public static InstanceAabb TransformBounds(in InstanceDefinitionData definition, in InstancePose pose)
	{
		float3 float5 = ToFloat3(definition.LocalBoundsCenter);
		float3 float6 = math.abs(ToFloat3(definition.LocalBoundsExtents));
		float3 v = float5 * pose.UniformScale;
		float3 b = float6 * pose.UniformScale;
		float3 center = pose.Position + math.rotate(pose.Rotation, v);
		float3x3 float3x5 = new float3x3(pose.Rotation);
		float3 extents = math.mul(new float3x3(math.abs(float3x5.c0), math.abs(float3x5.c1), math.abs(float3x5.c2)), b);
		return InstanceAabb.FromCenterExtents(center, extents);
	}

	private static float3 ToFloat3(Vector3 value)
	{
		return new float3(value.x, value.y, value.z);
	}
}
