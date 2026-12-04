using System;
using Unity.Collections;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Collections;

internal class NativeColliderPack : IDisposable
{
	public GameObject parent;

	private NativeSphereCollider[] sphere;

	private NativeObbCollider[] obb;

	private NativeArray<float4> sphereDatas;

	private NativeArray<NativeObb> obbColliders;

	private NativeArray<float4x4> obbPlanes;

	public int SphereLength => sphere?.Length ?? 0;

	public int ObbLength => obb?.Length ?? 0;

	public int ObbPlaneLength => ObbLength * 6;

	public NativeAABB Bound { get; private set; }

	public NativeArray<float4> SphereColliders
	{
		get
		{
			if (SphereLength > 0)
			{
				for (int i = 0; i < sphere.Length; i++)
				{
					NativeSphere nativeSphere = sphere[i].Collider;
					sphereDatas.set_Item(i, nativeSphere.value);
				}
			}
			return sphereDatas;
		}
	}

	public NativeArray<float4x4> ObbPlanes
	{
		get
		{
			if (ObbLength > 0)
			{
				for (int i = 0; i < obb.Length; i++)
				{
					if (!(obb[i] == null))
					{
						NativeObb value = obb[i].Collider;
						obbColliders.set_Item(i, value);
					}
				}
				new NativeColliderUtility.ObbPlanesJob
				{
					obb = obbColliders,
					result = obbPlanes
				}.Schedule(ObbLength, 32).Complete();
			}
			return obbPlanes;
		}
	}

	public NativeColliderPack(GameObject root, NativeSphereCollider[] s, NativeObbCollider[] o)
	{
		parent = root;
		sphere = s;
		obb = o;
		sphereDatas = new NativeArray<float4>(SphereLength, Allocator.Persistent);
		obbColliders = new NativeArray<NativeObb>(ObbLength, Allocator.Persistent);
		obbPlanes = new NativeArray<float4x4>(ObbLength * 6, Allocator.Persistent);
	}

	private void UpdateBound()
	{
		int num = ((SphereLength > ObbLength) ? SphereLength : ObbLength);
		NativeArray<float3x2> nativeArray = new NativeArray<float3x2>(num, Allocator.TempJob);
		new NativeColliderUtility.MinMaxFilterJob
		{
			sphere = sphereDatas,
			obb = obbColliders,
			result = nativeArray
		}.Schedule(num, 16).Complete();
		NativeArray<float3x2> boundResult = new NativeArray<float3x2>(1, Allocator.TempJob);
		new NativeColliderUtility.BoundCollectJob
		{
			minmax = nativeArray,
			boundResult = boundResult
		}.Schedule().Complete();
		Bound = new NativeAABB
		{
			min = boundResult.get_Item(0).c0,
			max = boundResult.get_Item(0).c1
		};
		nativeArray.Dispose();
		boundResult.Dispose();
	}

	public void Dispose()
	{
		if (sphereDatas.IsCreated)
		{
			sphereDatas.Dispose();
		}
		if (obbColliders.IsCreated)
		{
			obbColliders.Dispose();
		}
		if (obbPlanes.IsCreated)
		{
			obbPlanes.Dispose();
		}
	}
}
