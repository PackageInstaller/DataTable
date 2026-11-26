using System;
using System.Collections.Generic;
using Runtime.Geometry;
using Unity.Mathematics;
using UnityEngine;

namespace Rendering.Debugging;

public class RuntimeMeshVisualizeTarget
{
	public List<Renderer> renderers;

	public List<ColliderEntry> colliderEntries;

	public int Count => (renderers?.Count ?? 0) + (colliderEntries?.Count ?? 0);

	public void Filter(Func<Component, bool> _filter)
	{
		for (int num = renderers.Count - 1; num >= 0; num--)
		{
			if (!_filter(renderers.get_Item(num)))
			{
				renderers.RemoveAt(num);
			}
		}
		for (int num2 = colliderEntries.Count - 1; num2 >= 0; num2--)
		{
			if (!_filter(colliderEntries.get_Item(num2).source))
			{
				colliderEntries.RemoveAt(num2);
			}
		}
	}

	public void Dispose()
	{
		renderers?.Clear();
		colliderEntries?.Clear();
	}

	public bool AddColliderEntry(Collider _collider, RuntimeMeshVisualizeData _query)
	{
		GBox? gBox = ComputeColliderWorldBounds(_collider);
		if (!gBox.HasValue)
		{
			return false;
		}
		if (!_query.InRange(gBox.Value))
		{
			return false;
		}
		Mesh colliderMesh = GetColliderMesh(_collider);
		if (colliderMesh == null)
		{
			return false;
		}
		colliderEntries.Add(new ColliderEntry
		{
			mesh = colliderMesh,
			subMeshCount = colliderMesh.subMeshCount,
			source = _collider
		});
		return true;
	}

	private static Mesh GetColliderMesh(Collider _c)
	{
		if (!(_c is BoxCollider))
		{
			if (!(_c is SphereCollider))
			{
				if (!(_c is CapsuleCollider))
				{
					if (!(_c is MeshCollider { sharedMesh: var sharedMesh }))
					{
						return null;
					}
					return sharedMesh;
				}
				return Resources.GetBuiltinResource<Mesh>("Capsule.fbx");
			}
			return Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
		}
		return Resources.GetBuiltinResource<Mesh>("Cube.fbx");
	}

	private static GBox? ComputeColliderWorldBounds(Collider _c)
	{
		if (!(_c is BoxCollider boxCollider))
		{
			if (!(_c is SphereCollider sphereCollider))
			{
				if (!(_c is CapsuleCollider cc))
				{
					if (_c is MeshCollider meshCollider && meshCollider.sharedMesh != null)
					{
						return (float4x4)_c.transform.localToWorldMatrix * (GBox)meshCollider.sharedMesh.bounds;
					}
					return null;
				}
				return _c.transform.localToWorldMatrix * LocalCapsuleBounds(cc);
			}
			return _c.transform.localToWorldMatrix * new GBox(Vector3.zero, Vector3.one * sphereCollider.radius);
		}
		return _c.transform.localToWorldMatrix * new GBox(Vector3.zero, boxCollider.size / 2f);
	}

	private static GBox LocalCapsuleBounds(CapsuleCollider _cc)
	{
		float radius = _cc.radius;
		float num = _cc.height / 2f;
		return _cc.direction switch
		{
			0 => new GBox(Vector3.zero, new Vector3(num, radius, radius)), 
			1 => new GBox(Vector3.zero, new Vector3(radius, num, radius)), 
			2 => new GBox(Vector3.zero, new Vector3(radius, radius, num)), 
			_ => default, 
		};
	}
}
