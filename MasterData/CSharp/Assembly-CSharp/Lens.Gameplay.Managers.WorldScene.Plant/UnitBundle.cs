using System;
using System.Collections.Generic;
using System.IO;
using Lens.Gameplay.Managers.WorldScene.Utils;
using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

[Serializable]
public struct UnitBundle
{
	public Bounds bounds;

	public List<UnitSturct> units;

	public MobileUnit[] mobileUnits;

	public NativeArray<float> unitArray;

	private const string CTag = "UnitBundle";

	public void Dispose()
	{
		if (unitArray.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref unitArray);
		}
	}

	public void GenUnitArray()
	{
		if (!unitArray.IsCreated)
		{
			if (units != null && units.Count > 0)
			{
				UnitToNative();
			}
			else if (mobileUnits != null && mobileUnits.Length != 0)
			{
				MobileUnitToNative();
			}
		}
	}

	private unsafe void UnitToNative()
	{
		int count = units.Count;
		unitArray = NativeTagFactory.CreateArray<float>(count * 16, Allocator.Persistent, "PlantNativeUnits");
		NativeArray<UnitSturct> arr = NativeTagFactory.CreateArray(units.ToArray(), Allocator.TempJob, NativeTagId.PlantCell);
		IJobParallelForExtensions.Schedule(new FillMatrixs
		{
			inputUnits = arr,
			inputOffsetMatrix = Matrix4x4.identity,
			outputPtr = (float*)unitArray.GetUnsafePtr(),
			stride = 16
		}, arr.Length, 64).Complete();
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
	}

	private unsafe void MobileUnitToNative()
	{
		int num = mobileUnits.Length;
		unitArray = NativeTagFactory.CreateArray<float>(num * 5, Allocator.Persistent, "PlantNativeUnits");
		NativeArray<MobileUnit> arr = NativeTagFactory.CreateArray(mobileUnits, Allocator.TempJob, NativeTagId.PlantCell);
		float* unsafePtr = (float*)arr.GetUnsafePtr();
		int inputStride = UnsafeUtility.SizeOf<MobileUnit>() / 4;
		IJobParallelForExtensions.Schedule(new FillToSimple
		{
			inputPtr = unsafePtr,
			inputStride = inputStride,
			inputOffsetMatrix = Matrix4x4.identity,
			outputPtr = (float*)unitArray.GetUnsafePtr(),
			stride = 5
		}, num, 64).Complete();
		NativeTaggedDisposeExtensions.DisposeWithStat(ref arr);
	}

	public void ToBinary(BinaryWriter bw)
	{
		GenUnitArray();
		Vector3 center = bounds.center;
		Vector3 size = bounds.size;
		bw.Write(center.x);
		bw.Write(center.y);
		bw.Write(center.z);
		bw.Write(size.x);
		bw.Write(size.y);
		bw.Write(size.z);
		SerializeUtils.SerializeNativeArray(bw, unitArray);
	}

	public static UnitBundle FromBinary(BinaryReader br)
	{
		UnitBundle result = default;
		Vector3 center = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
		Vector3 size = new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
		result.bounds = new Bounds(center, size);
		result.unitArray = SerializeUtils.DeserializeNativeArray<float>(br, Allocator.Persistent, "UnitBundle");
		return result;
	}

	public void CopyFrom(UnitBundle other)
	{
		bounds = other.bounds;
		if (other.units == null)
		{
			units = null;
			return;
		}
		int count = other.units.Count;
		units = new List<UnitSturct>(count);
		units.AddRange(other.units);
	}
}
