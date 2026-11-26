using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class OfflineTag_AABBExport : MonoBehaviour, IOfflineTag
{
	[Tooltip("关闭后本次编辑将不导出AABB数据")]
	public new bool enabled = true;

	public OfflineTag_AABBExportData mergedAABB = new OfflineTag_AABBExportData();

	public void RefreshPreview()
	{
		Bounds? bounds = null;
		MeshCollider[] componentsInChildren = GetComponentsInChildren<MeshCollider>(includeInactive: true);
		foreach (MeshCollider meshCollider in componentsInChildren)
		{
			if (!(meshCollider == null) && meshCollider.enabled && !(meshCollider.sharedMesh == null))
			{
				EncapsulateTransformedLocalBounds(ref bounds, meshCollider.transform, meshCollider.sharedMesh.bounds);
			}
		}
		if (!bounds.HasValue)
		{
			Collider[] componentsInChildren2 = GetComponentsInChildren<Collider>(includeInactive: true);
			foreach (Collider collider in componentsInChildren2)
			{
				if (!(collider == null) && collider.enabled && !(collider is MeshCollider))
				{
					EncapsulateWorldBounds(ref bounds, collider.bounds);
				}
			}
		}
		if (!bounds.HasValue)
		{
			LODGroup[] componentsInChildren3 = GetComponentsInChildren<LODGroup>(includeInactive: true);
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
						if (!(renderer == null) && renderer.enabled)
						{
							EncapsulateWorldBounds(ref bounds, renderer.bounds);
						}
					}
				}
			}
		}
		if (!bounds.HasValue)
		{
			mergedAABB.min = Vector3.zero;
			mergedAABB.max = Vector3.zero;
		}
		else
		{
			Bounds value = bounds.Value;
			mergedAABB.min = value.min;
			mergedAABB.max = value.max;
		}
		static void EncapsulateTransformedLocalBounds(ref Bounds? bounds2, Transform targetTransform, Bounds localBounds)
		{
			Vector3 extents = localBounds.extents;
			Vector3 center = localBounds.center;
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center + new Vector3(0f - extents.x, 0f - extents.y, 0f - extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center + new Vector3(extents.x, 0f - extents.y, 0f - extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center + new Vector3(0f - extents.x, extents.y, 0f - extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center + new Vector3(extents.x, extents.y, 0f - extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center + new Vector3(0f - extents.x, 0f - extents.y, extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center + new Vector3(extents.x, 0f - extents.y, extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center + new Vector3(0f - extents.x, extents.y, extents.z)));
			EncapsulateWorldPoint(ref bounds2, targetTransform.TransformPoint(center + new Vector3(extents.x, extents.y, extents.z)));
		}
		static void EncapsulateWorldBounds(ref Bounds? reference, Bounds worldBounds)
		{
			if (!(worldBounds.size.sqrMagnitude < 0.0001f))
			{
				if (!reference.HasValue)
				{
					reference = worldBounds;
				}
				else
				{
					Bounds value2 = reference.Value;
					value2.Encapsulate(worldBounds.min);
					value2.Encapsulate(worldBounds.max);
					reference = value2;
				}
			}
		}
		static void EncapsulateWorldPoint(ref Bounds? reference, Vector3 point)
		{
			if (!reference.HasValue)
			{
				reference = new Bounds(point, Vector3.zero);
			}
			else
			{
				Bounds value2 = reference.Value;
				value2.Encapsulate(point);
				reference = value2;
			}
		}
	}

	private void OnDrawGizmosSelected()
	{
		if (mergedAABB != null)
		{
			Vector3 min = mergedAABB.min;
			Vector3 max = mergedAABB.max;
			if (!((max - min).sqrMagnitude < 0.0001f))
			{
				Gizmos.color = Color.red;
				Vector3 vector = new Vector3(min.x, min.y, min.z);
				Vector3 vector2 = new Vector3(max.x, min.y, min.z);
				Vector3 vector3 = new Vector3(min.x, max.y, min.z);
				Vector3 vector4 = new Vector3(max.x, max.y, min.z);
				Vector3 vector5 = new Vector3(min.x, min.y, max.z);
				Vector3 vector6 = new Vector3(max.x, min.y, max.z);
				Vector3 vector7 = new Vector3(min.x, max.y, max.z);
				Vector3 vector8 = new Vector3(max.x, max.y, max.z);
				Gizmos.DrawLine(vector, vector2);
				Gizmos.DrawLine(vector2, vector4);
				Gizmos.DrawLine(vector4, vector3);
				Gizmos.DrawLine(vector3, vector);
				Gizmos.DrawLine(vector5, vector6);
				Gizmos.DrawLine(vector6, vector8);
				Gizmos.DrawLine(vector8, vector7);
				Gizmos.DrawLine(vector7, vector5);
				Gizmos.DrawLine(vector, vector5);
				Gizmos.DrawLine(vector2, vector6);
				Gizmos.DrawLine(vector3, vector7);
				Gizmos.DrawLine(vector4, vector8);
			}
		}
	}
}
