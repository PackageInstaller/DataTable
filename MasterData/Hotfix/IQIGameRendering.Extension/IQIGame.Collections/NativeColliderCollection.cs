using System;
using System.Collections.Generic;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Collections;

public class NativeColliderCollection : IDisposable
{
	private List<NativeColliderPack> colliderPackList;

	private NativeList<float4> nativeSphere;

	private NativeList<float4x4> nativeObbPlanes;

	public NativeList<float4> NativeShperes => nativeSphere;

	public int SphereCount => nativeSphere.Length;

	public NativeList<float4x4> NativeObbPlanes => nativeObbPlanes;

	public int ObbPlanesCount => nativeObbPlanes.Length;

	public int MaxDataCount
	{
		get
		{
			if (SphereCount <= ObbPlanesCount)
			{
				return ObbPlanesCount;
			}
			return SphereCount;
		}
	}

	public NativeColliderCollection()
	{
		colliderPackList = new List<NativeColliderPack>();
		nativeSphere = new NativeList<float4>(Allocator.Persistent);
		nativeObbPlanes = new NativeList<float4x4>(Allocator.Persistent);
	}

	public void AddRange(GameObject root)
	{
		NativeSphereCollider[] componentsInChildren = root.GetComponentsInChildren<NativeSphereCollider>();
		NativeObbCollider[] componentsInChildren2 = root.GetComponentsInChildren<NativeObbCollider>();
		NativeColliderPack nativeColliderPack = new NativeColliderPack(root, componentsInChildren, componentsInChildren2);
		colliderPackList.Add(nativeColliderPack);
		nativeSphere.AddRange(nativeColliderPack.SphereColliders);
		nativeObbPlanes.AddRange(nativeColliderPack.ObbPlanes);
	}

	public void RemoveRange(GameObject root)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < colliderPackList.Count; i++)
		{
			int sphereLength = colliderPackList.get_Item(i).SphereLength;
			int obbPlaneLength = colliderPackList.get_Item(i).ObbPlaneLength;
			if (colliderPackList.get_Item(i).parent == root)
			{
				nativeSphere.RemoveRange(num, sphereLength);
				nativeObbPlanes.RemoveRange(num2, obbPlaneLength);
				colliderPackList.get_Item(i).Dispose();
				colliderPackList.RemoveAt(i);
				break;
			}
			num += sphereLength;
			num2 += obbPlaneLength;
		}
	}

	public void UpdateAllColliders()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < colliderPackList.Count; i++)
		{
			int sphereLength = colliderPackList.get_Item(i).SphereLength;
			int obbPlaneLength = colliderPackList.get_Item(i).ObbPlaneLength;
			NativeContainerEx.CopyRangeFromArr(colliderPackList.get_Item(i).SphereColliders, 0, sphereLength, num, ref nativeSphere);
			NativeContainerEx.CopyRangeFromArr(colliderPackList.get_Item(i).ObbPlanes, 0, obbPlaneLength, num2, ref nativeObbPlanes);
			num += sphereLength;
			num2 += obbPlaneLength;
		}
	}

	public void Dispose()
	{
		for (int i = 0; i < colliderPackList.Count; i++)
		{
			colliderPackList.get_Item(i).Dispose();
		}
		if (nativeSphere.IsCreated)
		{
			nativeSphere.Dispose();
		}
		if (nativeObbPlanes.IsCreated)
		{
			nativeObbPlanes.Dispose();
		}
		colliderPackList.Clear();
	}
}
