using System;
using System.Collections.Generic;
using UnityEngine;

namespace IQIGame.Rendering.InstancedObjects;

internal static class InstancePrefabDefinitionBuilder
{
	private struct BoundsAccumulator
	{
		public bool HasValue;

		public Bounds Value;

		public void Encapsulate(Bounds value)
		{
			if (!HasValue)
			{
				Value = value;
				HasValue = true;
			}
			else
			{
				Value.Encapsulate(value.min);
				Value.Encapsulate(value.max);
			}
		}
	}

	private const float BasisEpsilon = 1E-20f;

	private const float OrthogonalityTolerance = 0.0001f;

	private const float UniformScaleTolerance = 0.0001f;

	private const string ShaderCompatibilityTagName = "IQIInstancedObject";

	internal static InstanceDefinitionDesc Build(GameObject prefab)
	{
		if (prefab == null)
		{
			throw new ArgumentNullException("prefab");
		}
		RejectUnsupportedComponents(prefab);
		List<InstanceRenderPartData> list = new List<InstanceRenderPartData>();
		List<InstanceObbColliderData> list2 = new List<InstanceObbColliderData>();
		List<InstanceSphereColliderData> list3 = new List<InstanceSphereColliderData>();
		BoundsAccumulator bounds = default;
		ExtractRenderParts(prefab, list, ref bounds);
		ExtractColliders(prefab, list2, list3);
		return new InstanceDefinitionDesc(bounds.HasValue ? bounds.Value : new Bounds(Vector3.zero, Vector3.zero), list.ToArray(), list2.ToArray(), list3.ToArray());
	}

	private static void RejectUnsupportedComponents(GameObject prefab)
	{
		if (prefab.GetComponentsInChildren<LODGroup>(includeInactive: true).Length != 0)
		{
			throw new NotSupportedException("Prefab '" + prefab.name + "' contains LODGroup, which is not supported.");
		}
		if (prefab.GetComponentsInChildren<Animator>(includeInactive: true).Length != 0)
		{
			throw new NotSupportedException("Prefab '" + prefab.name + "' contains Animator, which is reserved for a later animation backend.");
		}
		if (prefab.GetComponentsInChildren<SkinnedMeshRenderer>(includeInactive: true).Length != 0)
		{
			throw new NotSupportedException("Prefab '" + prefab.name + "' contains SkinnedMeshRenderer, which is not supported.");
		}
	}

	private static void ExtractRenderParts(GameObject prefab, List<InstanceRenderPartData> renderParts, ref BoundsAccumulator bounds)
	{
		Transform transform = prefab.transform;
		MeshRenderer[] componentsInChildren = prefab.GetComponentsInChildren<MeshRenderer>(includeInactive: true);
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			if (!meshRenderer.enabled || !IsActiveBelowRoot(transform, meshRenderer.transform))
			{
				continue;
			}
			MeshFilter component = meshRenderer.GetComponent<MeshFilter>();
			Mesh mesh = ((component != null) ? component.sharedMesh : null);
			string objectPath = GetObjectPath(transform, meshRenderer.transform);
			if (mesh == null)
			{
				throw new ArgumentException("MeshRenderer '" + objectPath + "' has no MeshFilter/sharedMesh.", "prefab");
			}
			if (!IsFinite(mesh.bounds.center) || !IsFinite(mesh.bounds.extents))
			{
				throw new ArgumentException("Mesh '" + mesh.name + "' on '" + objectPath + "' has non-finite bounds.", "prefab");
			}
			Material[] sharedMaterials = meshRenderer.sharedMaterials;
			int subMeshCount = mesh.subMeshCount;
			if (subMeshCount <= 0 || sharedMaterials == null || sharedMaterials.Length == 0)
			{
				throw new ArgumentException("MeshRenderer '" + objectPath + "' has no renderable material/submesh pair.", "prefab");
			}
			Matrix4x4 matrix4x = transform.worldToLocalMatrix * meshRenderer.transform.localToWorldMatrix;
			for (int j = 0; j < sharedMaterials.Length; j++)
			{
				Material material = sharedMaterials[j];
				if (material == null)
				{
					throw new ArgumentException($"Material slot {j} on '{objectPath}' is null.", "prefab");
				}
				ValidateMaterialContract(prefab, meshRenderer, material, j, objectPath);
				renderParts.Add(new InstanceRenderPartData
				{
					Mesh = mesh,
					Material = material,
					SubMeshIndex = Math.Min(j, subMeshCount - 1),
					Layer = meshRenderer.gameObject.layer,
					LocalToRoot = matrix4x,
					ShadowCastingMode = meshRenderer.shadowCastingMode,
					ReceiveShadows = meshRenderer.receiveShadows
				});
			}
			bounds.Encapsulate(TransformBounds(mesh.bounds, matrix4x));
		}
	}

	private static void ValidateMaterialContract(GameObject prefab, MeshRenderer renderer, Material material, int materialIndex, string path)
	{
		Shader shader = material.shader;
		string text = $"Prefab '{prefab.name}' 的 MeshRenderer '{path}' 材质槽 {materialIndex} " + "（材质 '" + material.name + "'）";
		if (shader == null)
		{
			throw new ArgumentException(text + " 没有有效 Shader，无法注册为 InstancedObject。", "prefab");
		}
		if (!string.Equals(material.GetTag("IQIInstancedObject", searchFallbacks: false, string.Empty), "True", StringComparison.OrdinalIgnoreCase))
		{
			throw new ArgumentException(text + " 使用的 Shader '" + shader.name + "' 不兼容 InstancedObject：必须声明 SubShader Tag \"IQIInstancedObject\" = \"True\"。", "prefab");
		}
		if (!material.HasProperty("_IQIReceiveShadows") || !material.HasProperty("_IQIShadowCull"))
		{
			throw new ArgumentException(text + " 使用的 Shader '" + shader.name + "' 缺少 InstancedObject 阴影状态属性：_IQIReceiveShadows、_IQIShadowCull。", "prefab");
		}
		List<string> list = new List<string>(4);
		if (material.FindPass("ForwardLit") < 0)
		{
			list.Add("ForwardLit");
		}
		if (material.FindPass("ShadowCaster") < 0)
		{
			list.Add("ShadowCaster");
		}
		if (material.FindPass("SelectionMask") < 0)
		{
			list.Add("SelectionMask");
		}
		if (material.FindPass("SelectionComposite") < 0)
		{
			list.Add("SelectionComposite");
		}
		if (list.Count > 0)
		{
			throw new ArgumentException(text + " 使用的 Shader '" + shader.name + "' 缺少 InstancedObject 必需 Pass：" + string.Join(", ", list) + "。", "prefab");
		}
	}

	private static void ExtractColliders(GameObject prefab, List<InstanceObbColliderData> obbs, List<InstanceSphereColliderData> spheres)
	{
		Transform transform = prefab.transform;
		Collider[] componentsInChildren = prefab.GetComponentsInChildren<Collider>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Collider collider = componentsInChildren[i];
			if (!collider.enabled || !IsActiveBelowRoot(transform, collider.transform))
			{
				continue;
			}
			Matrix4x4 matrix = transform.worldToLocalMatrix * collider.transform.localToWorldMatrix;
			string objectPath = GetObjectPath(transform, collider.transform);
			if (!IsFinite(matrix))
			{
				throw new ArgumentException("Collider '" + objectPath + "' has a non-finite LocalToRoot matrix.", "prefab");
			}
			BoxCollider boxCollider = collider as BoxCollider;
			if (boxCollider != null)
			{
				Vector3 vector = boxCollider.size * 0.5f;
				if (!IsFinite(boxCollider.center) || !IsPositiveFinite(vector.x) || !IsPositiveFinite(vector.y) || !IsPositiveFinite(vector.z))
				{
					throw new ArgumentException("BoxCollider '" + objectPath + "' must have a finite center and positive size.", "prefab");
				}
				obbs.Add(new InstanceObbColliderData
				{
					Center = matrix.MultiplyPoint3x4(boxCollider.center),
					HalfAxisX = matrix.MultiplyVector(Vector3.right * vector.x),
					HalfAxisY = matrix.MultiplyVector(Vector3.up * vector.y),
					HalfAxisZ = matrix.MultiplyVector(Vector3.forward * vector.z),
					Layer = boxCollider.gameObject.layer,
					ColliderIndex = i
				});
				continue;
			}
			SphereCollider sphereCollider = collider as SphereCollider;
			if (sphereCollider != null)
			{
				if (!TryGetUniformScale(matrix, out var uniformScale))
				{
					throw new ArgumentException("SphereCollider '" + objectPath + "' transform must be rotation plus uniform scale.", "prefab");
				}
				if (!IsFinite(sphereCollider.center) || !IsPositiveFinite(sphereCollider.radius))
				{
					throw new ArgumentException("SphereCollider '" + objectPath + "' must have a finite center and positive radius.", "prefab");
				}
				spheres.Add(new InstanceSphereColliderData
				{
					Center = matrix.MultiplyPoint3x4(sphereCollider.center),
					Radius = Mathf.Abs(sphereCollider.radius * uniformScale),
					Layer = sphereCollider.gameObject.layer,
					ColliderIndex = i
				});
			}
			else
			{
				Debug.LogWarning("Collider '" + objectPath + "' uses unsupported type " + collider.GetType().Name + " and was skipped.", prefab);
			}
		}
	}

	private static bool TryGetUniformScale(Matrix4x4 matrix, out float uniformScale)
	{
		uniformScale = 0f;
		Vector3 lhs = new Vector3(matrix.m00, matrix.m10, matrix.m20);
		Vector3 vector = new Vector3(matrix.m01, matrix.m11, matrix.m21);
		Vector3 rhs = new Vector3(matrix.m02, matrix.m12, matrix.m22);
		if (lhs.sqrMagnitude <= 1E-20f || vector.sqrMagnitude <= 1E-20f || rhs.sqrMagnitude <= 1E-20f)
		{
			return false;
		}
		float num = 0.0001f * lhs.magnitude * vector.magnitude;
		float num2 = 0.0001f * lhs.magnitude * rhs.magnitude;
		float num3 = 0.0001f * vector.magnitude * rhs.magnitude;
		if (Mathf.Abs(Vector3.Dot(lhs, vector)) > num || Mathf.Abs(Vector3.Dot(lhs, rhs)) > num2 || Mathf.Abs(Vector3.Dot(vector, rhs)) > num3)
		{
			return false;
		}
		float magnitude = lhs.magnitude;
		float magnitude2 = vector.magnitude;
		float magnitude3 = rhs.magnitude;
		float num4 = Mathf.Max(magnitude, Mathf.Max(magnitude2, magnitude3)) * 0.0001f;
		if (Mathf.Abs(magnitude - magnitude2) > num4 || Mathf.Abs(magnitude - magnitude3) > num4)
		{
			return false;
		}
		uniformScale = (magnitude + magnitude2 + magnitude3) / 3f;
		return IsPositiveFinite(uniformScale);
	}

	private static Bounds TransformBounds(Bounds localBounds, Matrix4x4 matrix)
	{
		Vector3 extents = localBounds.extents;
		return new Bounds(size: new Vector3(Mathf.Abs(matrix.m00) * extents.x + Mathf.Abs(matrix.m01) * extents.y + Mathf.Abs(matrix.m02) * extents.z, Mathf.Abs(matrix.m10) * extents.x + Mathf.Abs(matrix.m11) * extents.y + Mathf.Abs(matrix.m12) * extents.z, Mathf.Abs(matrix.m20) * extents.x + Mathf.Abs(matrix.m21) * extents.y + Mathf.Abs(matrix.m22) * extents.z) * 2f, center: matrix.MultiplyPoint3x4(localBounds.center));
	}

	private static bool IsActiveBelowRoot(Transform root, Transform current)
	{
		Transform transform = current;
		while (transform != null && transform != root)
		{
			if (!transform.gameObject.activeSelf)
			{
				return false;
			}
			transform = transform.parent;
		}
		return transform == root;
	}

	private static string GetObjectPath(Transform root, Transform current)
	{
		if (current == root)
		{
			return root.name;
		}
		string text = current.name;
		Transform parent = current.parent;
		while (parent != null && parent != root)
		{
			text = parent.name + "/" + text;
			parent = parent.parent;
		}
		if (!(parent == root))
		{
			return text;
		}
		return root.name + "/" + text;
	}

	private static bool IsPositiveFinite(float value)
	{
		if (value > 0f && !float.IsNaN(value))
		{
			return !float.IsInfinity(value);
		}
		return false;
	}

	private static bool IsFinite(Vector3 value)
	{
		if (!float.IsNaN(value.x) && !float.IsInfinity(value.x) && !float.IsNaN(value.y) && !float.IsInfinity(value.y) && !float.IsNaN(value.z))
		{
			return !float.IsInfinity(value.z);
		}
		return false;
	}

	private static bool IsFinite(Matrix4x4 matrix)
	{
		for (int i = 0; i < 4; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				float f = matrix.get_Item(i, j);
				if (float.IsNaN(f) || float.IsInfinity(f))
				{
					return false;
				}
			}
		}
		return true;
	}
}
