using System;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

internal static class InstanceDefinitionValidator
{
	private const float AxisLengthSqEpsilon = 1E-12f;

	private const float AxisOrthogonalityTolerance = 0.0001f;

	private const float AffineTolerance = 1E-05f;

	private const double NormalizedDeterminantEpsilon = 1E-08;

	internal static void ValidateRuntimeData(InstanceDefinitionData[] definitions, InstanceRenderPartData[] renderParts, InstanceObbColliderData[] obbs, InstanceSphereColliderData[] spheres)
	{
		ValidateData(definitions ?? Array.Empty<InstanceDefinitionData>(), renderParts ?? Array.Empty<InstanceRenderPartData>(), obbs ?? Array.Empty<InstanceObbColliderData>(), spheres ?? Array.Empty<InstanceSphereColliderData>());
	}

	private static void ValidateData(InstanceDefinitionData[] definitions, InstanceRenderPartData[] renderParts, InstanceObbColliderData[] obbs, InstanceSphereColliderData[] spheres)
	{
		ValidateDefinitions(definitions, renderParts.Length, obbs.Length, spheres.Length);
		ValidateRenderParts(renderParts);
		ValidateObbs(obbs);
		ValidateSpheres(spheres);
	}

	private static void ValidateDefinitions(InstanceDefinitionData[] definitions, int renderPartCount, int obbCount, int sphereCount)
	{
		for (int i = 0; i < definitions.Length; i++)
		{
			InstanceDefinitionData instanceDefinitionData = definitions[i];
			if (!IsFinite(instanceDefinitionData.LocalBoundsCenter) || !IsFinite(instanceDefinitionData.LocalBoundsExtents))
			{
				throw new ArgumentException($"Definition at index {i} has non-finite local bounds.", "definitions");
			}
			if (instanceDefinitionData.LocalBoundsExtents.x < 0f || instanceDefinitionData.LocalBoundsExtents.y < 0f || instanceDefinitionData.LocalBoundsExtents.z < 0f)
			{
				throw new ArgumentOutOfRangeException("definitions", $"Definition at index {i} has negative local bounds extents.");
			}
			for (int j = 0; j < i; j++)
			{
				if (definitions[j].DefinitionId == instanceDefinitionData.DefinitionId)
				{
					throw new ArgumentException($"Duplicate InstanceDefinitionId {instanceDefinitionData.DefinitionId} at indices {j} and {i}.", "definitions");
				}
			}
			ValidateRange(instanceDefinitionData.RenderPartStart, instanceDefinitionData.RenderPartCount, renderPartCount, "render part", i);
			ValidateRange(instanceDefinitionData.ObbStart, instanceDefinitionData.ObbCount, obbCount, "OBB", i);
			ValidateRange(instanceDefinitionData.SphereStart, instanceDefinitionData.SphereCount, sphereCount, "sphere", i);
		}
	}

	private static void ValidateRenderParts(InstanceRenderPartData[] renderParts)
	{
		for (int i = 0; i < renderParts.Length; i++)
		{
			InstanceRenderPartData instanceRenderPartData = renderParts[i];
			if (instanceRenderPartData.Mesh == null)
			{
				throw new ArgumentException($"Render part at index {i} must reference a Mesh.", "renderParts");
			}
			if (instanceRenderPartData.Material == null)
			{
				throw new ArgumentException($"Render part at index {i} must reference a Material.", "renderParts");
			}
			ValidateLayer(instanceRenderPartData.Layer, "render part", i, "renderParts");
			if (!IsFinite(instanceRenderPartData.LocalToRoot))
			{
				throw new ArgumentException($"Render part at index {i} has a non-finite LocalToRoot matrix.", "renderParts");
			}
			if (!HasSupportedRenderTransform(instanceRenderPartData.LocalToRoot))
			{
				throw new ArgumentException($"Render part at index {i} must use a finite affine LocalToRoot matrix with a positive, non-singular determinant.", "renderParts");
			}
			if (instanceRenderPartData.SubMeshIndex < 0 || instanceRenderPartData.SubMeshIndex >= instanceRenderPartData.Mesh.subMeshCount)
			{
				throw new ArgumentOutOfRangeException("renderParts", $"Render part at index {i} has invalid submesh index {instanceRenderPartData.SubMeshIndex}.");
			}
		}
	}

	private static void ValidateObbs(InstanceObbColliderData[] obbs)
	{
		for (int i = 0; i < obbs.Length; i++)
		{
			InstanceObbColliderData instanceObbColliderData = obbs[i];
			if (!IsFinite(instanceObbColliderData.Center) || !IsFinite(instanceObbColliderData.HalfAxisX) || !IsFinite(instanceObbColliderData.HalfAxisY) || !IsFinite(instanceObbColliderData.HalfAxisZ))
			{
				throw new ArgumentException($"OBB at index {i} contains non-finite values.", "obbs");
			}
			float sqrMagnitude = instanceObbColliderData.HalfAxisX.sqrMagnitude;
			float sqrMagnitude2 = instanceObbColliderData.HalfAxisY.sqrMagnitude;
			float sqrMagnitude3 = instanceObbColliderData.HalfAxisZ.sqrMagnitude;
			if (!IsFinite(sqrMagnitude) || !IsFinite(sqrMagnitude2) || !IsFinite(sqrMagnitude3) || sqrMagnitude <= 1E-12f || sqrMagnitude2 <= 1E-12f || sqrMagnitude3 <= 1E-12f)
			{
				throw new ArgumentOutOfRangeException("obbs", $"OBB at index {i} must have three finite, non-zero half axes.");
			}
			if (!AreOrthogonal(instanceObbColliderData.HalfAxisX, instanceObbColliderData.HalfAxisY, sqrMagnitude, sqrMagnitude2) || !AreOrthogonal(instanceObbColliderData.HalfAxisX, instanceObbColliderData.HalfAxisZ, sqrMagnitude, sqrMagnitude3) || !AreOrthogonal(instanceObbColliderData.HalfAxisY, instanceObbColliderData.HalfAxisZ, sqrMagnitude2, sqrMagnitude3))
			{
				throw new ArgumentException($"OBB at index {i} must have mutually orthogonal half axes.", "obbs");
			}
			ValidateLayer(instanceObbColliderData.Layer, "OBB", i, "obbs");
			if (instanceObbColliderData.ColliderIndex < 0)
			{
				throw new ArgumentOutOfRangeException("obbs", $"OBB at index {i} has invalid collider index {instanceObbColliderData.ColliderIndex}.");
			}
		}
	}

	private static void ValidateSpheres(InstanceSphereColliderData[] spheres)
	{
		for (int i = 0; i < spheres.Length; i++)
		{
			InstanceSphereColliderData instanceSphereColliderData = spheres[i];
			if (!IsFinite(instanceSphereColliderData.Center))
			{
				throw new ArgumentException($"Sphere at index {i} has a non-finite center.", "spheres");
			}
			if (!(instanceSphereColliderData.Radius > 0f) || !IsFinite(instanceSphereColliderData.Radius))
			{
				throw new ArgumentOutOfRangeException("spheres", $"Sphere at index {i} must have a finite radius greater than zero.");
			}
			ValidateLayer(instanceSphereColliderData.Layer, "sphere", i, "spheres");
			if (instanceSphereColliderData.ColliderIndex < 0)
			{
				throw new ArgumentOutOfRangeException("spheres", $"Sphere at index {i} has invalid collider index {instanceSphereColliderData.ColliderIndex}.");
			}
		}
	}

	private static bool AreOrthogonal(Vector3 left, Vector3 right, float leftLengthSq, float rightLengthSq)
	{
		float num = Mathf.Sqrt(leftLengthSq * rightLengthSq);
		if (IsFinite(num))
		{
			return Mathf.Abs(Vector3.Dot(left, right)) <= 0.0001f * num;
		}
		return false;
	}

	private static void ValidateLayer(int layer, string valueName, int index, string paramName)
	{
		if ((uint)layer >= 32u)
		{
			throw new ArgumentOutOfRangeException(paramName, $"{valueName} at index {index} has invalid layer {layer}. Expected 0 through 31.");
		}
	}

	private static bool IsFinite(float value)
	{
		if (!float.IsNaN(value))
		{
			return !float.IsInfinity(value);
		}
		return false;
	}

	private static bool IsFinite(Vector3 value)
	{
		if (IsFinite(value.x) && IsFinite(value.y))
		{
			return IsFinite(value.z);
		}
		return false;
	}

	private static bool IsFinite(Matrix4x4 value)
	{
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				if (!IsFinite(value.get_Item(i, j)))
				{
					return false;
				}
			}
		}
		return true;
	}

	private static bool HasSupportedRenderTransform(Matrix4x4 matrix)
	{
		if (Mathf.Abs(matrix.m30) > 1E-05f || Mathf.Abs(matrix.m31) > 1E-05f || Mathf.Abs(matrix.m32) > 1E-05f || Mathf.Abs(matrix.m33 - 1f) > 1E-05f)
		{
			return false;
		}
		double num = matrix.m00;
		double num2 = matrix.m10;
		double num3 = matrix.m20;
		double num4 = matrix.m01;
		double num5 = matrix.m11;
		double num6 = matrix.m21;
		double num7 = matrix.m02;
		double num8 = matrix.m12;
		double num9 = matrix.m22;
		double num10 = Math.Sqrt(num * num + num2 * num2 + num3 * num3);
		double num11 = Math.Sqrt(num4 * num4 + num5 * num5 + num6 * num6);
		double num12 = Math.Sqrt(num7 * num7 + num8 * num8 + num9 * num9);
		double num13 = num10 * num11 * num12;
		if (!(num13 > 0.0) || double.IsInfinity(num13))
		{
			return false;
		}
		double num14 = (num * (num5 * num9 - num6 * num8) - num4 * (num2 * num9 - num3 * num8) + num7 * (num2 * num6 - num3 * num5)) / num13;
		if (!double.IsNaN(num14) && !double.IsInfinity(num14))
		{
			return num14 > 1E-08;
		}
		return false;
	}

	private static void ValidateRange(int start, int count, int totalCount, string rangeName, int definitionIndex)
	{
		if (start < 0 || count < 0 || start > totalCount - count)
		{
			throw new ArgumentOutOfRangeException(rangeName, $"Definition at index {definitionIndex} has an invalid {rangeName} range ({start}, {count}) for {totalCount} entries.");
		}
	}
}
