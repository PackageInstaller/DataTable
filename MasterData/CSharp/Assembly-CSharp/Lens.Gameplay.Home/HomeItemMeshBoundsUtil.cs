using UnityEngine;

namespace Lens.Gameplay.Home;

public static class HomeItemMeshBoundsUtil
{
	public static Vector3 CalculateMeshSize(Transform rootTransform, GameObject modelGo, out Vector3 center)
	{
		if (rootTransform == null || modelGo == null)
		{
			center = Vector3.zero;
			return Vector3.one;
		}
		Bounds? bounds = null;
		MeshCollider[] componentsInChildren = modelGo.GetComponentsInChildren<MeshCollider>(includeInactive: true);
		foreach (MeshCollider meshCollider in componentsInChildren)
		{
			if (!IsIgnoredNode(meshCollider) && meshCollider.enabled && !(meshCollider.sharedMesh == null))
			{
				EncapsulateTransformedLocalBounds(ref bounds, meshCollider.transform, meshCollider.sharedMesh.bounds);
			}
		}
		if (!bounds.HasValue)
		{
			Collider[] componentsInChildren2 = modelGo.GetComponentsInChildren<Collider>(includeInactive: true);
			foreach (Collider collider in componentsInChildren2)
			{
				if (!IsIgnoredNode(collider) && collider.enabled && !(collider is MeshCollider))
				{
					EncapsulateWorldBounds(ref bounds, collider.bounds);
				}
			}
		}
		if (!bounds.HasValue)
		{
			LODGroup[] componentsInChildren3 = modelGo.GetComponentsInChildren<LODGroup>(includeInactive: true);
			foreach (LODGroup lODGroup in componentsInChildren3)
			{
				if (lODGroup == null || !lODGroup.enabled)
				{
					continue;
				}
				LOD[] lODs = lODGroup.GetLODs();
				for (int j = 0; j < lODs.Length; j++)
				{
					Renderer[] renderers = lODs[j].renderers;
					foreach (Renderer renderer in renderers)
					{
						if (!IsIgnoredNode(renderer) && renderer.enabled)
						{
							EncapsulateWorldBounds(ref bounds, renderer.bounds);
						}
					}
				}
			}
		}
		if (!bounds.HasValue)
		{
			center = Vector3.zero;
			return Vector3.one;
		}
		Bounds value = bounds.Value;
		center = value.center;
		return value.size;
		static void EncapsulateLocalPoint(ref Bounds? reference, Vector3 localPoint)
		{
			if (!reference.HasValue)
			{
				reference = new Bounds(localPoint, Vector3.zero);
			}
			else
			{
				Bounds value2 = reference.Value;
				value2.Encapsulate(localPoint);
				reference = value2;
			}
		}
		void EncapsulateTransformedLocalBounds(ref Bounds? bounds2, Transform targetTransform, Bounds localBounds)
		{
			Vector3 extents = localBounds.extents;
			Vector3 center2 = localBounds.center;
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center2 + new Vector3(0f - extents.x, 0f - extents.y, 0f - extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center2 + new Vector3(extents.x, 0f - extents.y, 0f - extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center2 + new Vector3(0f - extents.x, extents.y, 0f - extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center2 + new Vector3(extents.x, extents.y, 0f - extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center2 + new Vector3(0f - extents.x, 0f - extents.y, extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center2 + new Vector3(extents.x, 0f - extents.y, extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center2 + new Vector3(0f - extents.x, extents.y, extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center2 + new Vector3(extents.x, extents.y, extents.z)));
		}
		void EncapsulateWorldBounds(ref Bounds? bounds2, Bounds worldBounds)
		{
			if (!(worldBounds.size.sqrMagnitude < 0.0001f))
			{
				Vector3 min = worldBounds.min;
				Vector3 max = worldBounds.max;
				EncapsulateWorldPoint(ref bounds2, new Vector3(min.x, min.y, min.z));
				EncapsulateWorldPoint(ref bounds2, new Vector3(max.x, min.y, min.z));
				EncapsulateWorldPoint(ref bounds2, new Vector3(min.x, max.y, min.z));
				EncapsulateWorldPoint(ref bounds2, new Vector3(max.x, max.y, min.z));
				EncapsulateWorldPoint(ref bounds2, new Vector3(min.x, min.y, max.z));
				EncapsulateWorldPoint(ref bounds2, new Vector3(max.x, min.y, max.z));
				EncapsulateWorldPoint(ref bounds2, new Vector3(min.x, max.y, max.z));
				EncapsulateWorldPoint(ref bounds2, new Vector3(max.x, max.y, max.z));
			}
		}
		void EncapsulateWorldPoint(ref Bounds? bounds2, Vector3 worldPoint)
		{
			EncapsulateLocalPoint(ref bounds2, rootTransform.InverseTransformPoint(worldPoint));
		}
		static bool IsIgnoredNode(Component component)
		{
			if (!(component == null))
			{
				return component.gameObject.name.Equals("[home_placeArea]");
			}
			return true;
		}
	}
}
