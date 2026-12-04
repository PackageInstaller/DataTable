using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

internal static class InstanceRaycastUtility
{
	private const float DirectionEpsilon = 1E-12f;

	private const float AxisEpsilon = 1E-12f;

	public static InstanceRaycastHit RaycastClosest(InstanceRayQuery query, NativeArray<InstancePose> poses, NativeArray<InstanceHandle> handles, NativeArray<int> definitionIndices, NativeArray<InstanceDefinitionData> definitions, NativeArray<InstanceObbColliderData> obbs, NativeArray<InstanceSphereColliderData> spheres)
	{
		InstanceRaycastHit result = InstanceRaycastHit.NoHit;
		float num = math.lengthsq(query.Direction);
		if (!math.all(math.isfinite(query.Origin)) || !math.all(math.isfinite(query.Direction)) || !math.isfinite(num) || num <= 1E-12f || !math.isfinite(query.MaxDistance) || query.MaxDistance < 0f)
		{
			return result;
		}
		float3 direction = query.Direction * math.rsqrt(num);
		float maxDistance = query.MaxDistance;
		for (int i = 0; i < poses.Length; i++)
		{
			int num2 = definitionIndices.get_Item(i);
			if ((uint)num2 >= (uint)definitions.Length)
			{
				continue;
			}
			InstancePose pose = poses.get_Item(i);
			InstanceDefinitionData instanceDefinitionData = definitions.get_Item(num2);
			InstanceHandle handle = handles.get_Item(i);
			InstanceDefinitionId definitionId = new InstanceDefinitionId(instanceDefinitionData.DefinitionId);
			int num3 = instanceDefinitionData.SphereStart + instanceDefinitionData.SphereCount;
			for (int j = instanceDefinitionData.SphereStart; j < num3; j++)
			{
				InstanceSphereColliderData sphere = spheres.get_Item(j);
				if (LayerMatches(query.LayerMask, sphere.Layer) && RaycastSphere(query.Origin, direction, maxDistance, pose, sphere, out var distance, out var normal))
				{
					maxDistance = distance;
					result = CreateHit(handle, definitionId, distance, query.Origin, direction, normal, sphere.ColliderIndex);
				}
			}
			int num4 = instanceDefinitionData.ObbStart + instanceDefinitionData.ObbCount;
			for (int k = instanceDefinitionData.ObbStart; k < num4; k++)
			{
				InstanceObbColliderData obb = obbs.get_Item(k);
				if (LayerMatches(query.LayerMask, obb.Layer) && RaycastObb(query.Origin, direction, maxDistance, pose, obb, out var distance2, out var normal2))
				{
					maxDistance = distance2;
					result = CreateHit(handle, definitionId, distance2, query.Origin, direction, normal2, obb.ColliderIndex);
				}
			}
		}
		return result;
	}

	private static InstanceRaycastHit CreateHit(InstanceHandle handle, InstanceDefinitionId definitionId, float distance, float3 origin, float3 direction, float3 normal, int colliderIndex)
	{
		return new InstanceRaycastHit
		{
			Handle = handle,
			DefinitionId = definitionId,
			Distance = distance,
			Point = ((distance == 0f) ? origin : (origin + direction * distance)),
			Normal = normal,
			ColliderIndex = colliderIndex
		};
	}

	private static bool LayerMatches(int layerMask, int layer)
	{
		if ((uint)layer < 32u)
		{
			return (layerMask & (1 << layer)) != 0;
		}
		return false;
	}

	private static bool RaycastSphere(float3 origin, float3 direction, float maxDistance, InstancePose pose, InstanceSphereColliderData sphere, out float distance, out float3 normal)
	{
		float3 float5 = TransformPoint(pose, ToFloat3(sphere.Center));
		float num = sphere.Radius * pose.UniformScale;
		float num2 = num * num;
		float3 x = origin - float5;
		if (!math.all(math.isfinite(float5)) || !(num > 0f) || !math.isfinite(num) || !math.isfinite(num2))
		{
			distance = 0f;
			normal = default;
			return false;
		}
		float num3 = math.lengthsq(x);
		if (!math.isfinite(num3))
		{
			distance = 0f;
			normal = default;
			return false;
		}
		if (num3 < num2)
		{
			distance = 0f;
			normal = -direction;
			return true;
		}
		if (num3 <= num2)
		{
			distance = 0f;
			normal = math.normalizesafe(x, -direction);
			return true;
		}
		float num4 = math.dot(x, direction);
		float num5 = num4 * num4 - (num3 - num2);
		if (num5 < 0f)
		{
			distance = 0f;
			normal = default;
			return false;
		}
		float num6 = 0f - num4 - math.sqrt(num5);
		if (num6 < 0f || num6 > maxDistance)
		{
			distance = 0f;
			normal = default;
			return false;
		}
		distance = num6;
		float3 float6 = origin + direction * num6;
		normal = math.normalize(float6 - float5);
		return true;
	}

	private static bool RaycastObb(float3 origin, float3 direction, float maxDistance, InstancePose pose, InstanceObbColliderData obb, out float distance, out float3 normal)
	{
		float3 float5 = TransformPoint(pose, ToFloat3(obb.Center));
		float3 float6 = TransformVector(pose, ToFloat3(obb.HalfAxisX));
		float3 float7 = TransformVector(pose, ToFloat3(obb.HalfAxisY));
		float3 float8 = TransformVector(pose, ToFloat3(obb.HalfAxisZ));
		float num = math.length(float6);
		float num2 = math.length(float7);
		float num3 = math.length(float8);
		if (!math.all(math.isfinite(float5)) || !math.isfinite(num) || !math.isfinite(num2) || !math.isfinite(num3) || num <= 1E-12f || num2 <= 1E-12f || num3 <= 1E-12f)
		{
			distance = 0f;
			normal = default;
			return false;
		}
		float6 /= num;
		float7 /= num2;
		float8 /= num3;
		float3 x = origin - float5;
		float num4 = math.dot(x, float6);
		float num5 = math.dot(x, float7);
		float num6 = math.dot(x, float8);
		float num7 = math.abs(num4);
		float num8 = math.abs(num5);
		float num9 = math.abs(num6);
		if (num7 <= num && num8 <= num2 && num9 <= num3)
		{
			distance = 0f;
			bool flag = num7 < num && num8 < num2 && num9 < num3;
			normal = (flag ? (-direction) : GetObbSurfaceNormal(num4, num5, num6, num, num2, num3, float6, float7, float8));
			return true;
		}
		float enter = 0f;
		float exit = maxDistance;
		float3 enterNormal = default;
		if (!IntersectSlab(num4, math.dot(direction, float6), num, float6, ref enter, ref exit, ref enterNormal) || !IntersectSlab(num5, math.dot(direction, float7), num2, float7, ref enter, ref exit, ref enterNormal) || !IntersectSlab(num6, math.dot(direction, float8), num3, float8, ref enter, ref exit, ref enterNormal))
		{
			distance = 0f;
			normal = default;
			return false;
		}
		distance = enter;
		normal = enterNormal;
		return enter <= maxDistance;
	}

	private static bool IntersectSlab(float origin, float direction, float extent, float3 axis, ref float enter, ref float exit, ref float3 enterNormal)
	{
		if (math.abs(direction) <= 1E-12f)
		{
			return math.abs(origin) <= extent;
		}
		float num = 1f / direction;
		float num2 = (0f - extent - origin) * num;
		float num3 = (extent - origin) * num;
		float3 float5 = -axis;
		if (num2 > num3)
		{
			float num4 = num2;
			num2 = num3;
			num3 = num4;
			float5 = axis;
		}
		if (num2 > enter)
		{
			enter = num2;
			enterNormal = float5;
		}
		exit = math.min(exit, num3);
		if (enter <= exit)
		{
			return exit >= 0f;
		}
		return false;
	}

	private static float3 GetObbSurfaceNormal(float originX, float originY, float originZ, float extentX, float extentY, float extentZ, float3 axisX, float3 axisY, float3 axisZ)
	{
		float num = math.abs(extentX - math.abs(originX));
		float num2 = math.abs(extentY - math.abs(originY));
		float num3 = math.abs(extentZ - math.abs(originZ));
		if (num <= num2 && num <= num3)
		{
			if (!(originX >= 0f))
			{
				return -axisX;
			}
			return axisX;
		}
		if (num2 <= num3)
		{
			if (!(originY >= 0f))
			{
				return -axisY;
			}
			return axisY;
		}
		if (!(originZ >= 0f))
		{
			return -axisZ;
		}
		return axisZ;
	}

	private static float3 TransformPoint(InstancePose pose, float3 localPoint)
	{
		return pose.Position + math.rotate(pose.Rotation, localPoint * pose.UniformScale);
	}

	private static float3 TransformVector(InstancePose pose, float3 localVector)
	{
		return math.rotate(pose.Rotation, localVector * pose.UniformScale);
	}

	private static float3 ToFloat3(Vector3 value)
	{
		return new float3(value.x, value.y, value.z);
	}
}
