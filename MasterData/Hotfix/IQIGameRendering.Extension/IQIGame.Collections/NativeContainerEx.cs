using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;
using Unity.Mathematics;
using UnityEngine;

namespace IQIGame.Collections;

public static class NativeContainerEx
{
	public unsafe static void Copy<T, T1>(NativeArray<T> src, int srcIndex, T1[] dst, int dstIndex, int length) where T : unmanaged where T1 : struct
	{
		if (dst == null)
		{
			throw new ArgumentNullException("dst");
		}
		if (!src.IsCreated)
		{
			throw new ArgumentNullException("src");
		}
		if (length < 0 || srcIndex < 0 || dstIndex < 0 || srcIndex + length > src.Length || dstIndex + length > dst.Length)
		{
			throw new ArgumentOutOfRangeException($"拷贝失败，容器长度不够 : src[{srcIndex}, {length}]/{src.Length}, dst[{dstIndex}, {length}]/{dst.Length}");
		}
		int num = UnsafeUtility.SizeOf<T>();
		int num2 = UnsafeUtility.SizeOf<T1>();
		if (num != num2)
		{
			throw new ArgumentException($"拷贝失败，源和目标元素大小不一致 : {num}, {num2}");
		}
		GCHandle gCHandle = GCHandle.Alloc(dst, GCHandleType.Pinned);
		try
		{
			UnsafeUtility.MemCpy((void*)((IntPtr)(void*)gCHandle.AddrOfPinnedObject() + dstIndex * num2), (void*)((IntPtr)src.GetUnsafeReadOnlyPtr() + srcIndex * num), length * num);
		}
		finally
		{
			gCHandle.Free();
		}
	}

	public unsafe static void CopyRangeFromUnsafeList<T>(UnsafeList<T> copy, int copyStart, int len, int destStart, ref NativeArray<T> dest) where T : unmanaged
	{
		if (dest.IsCreated && len > 0)
		{
			int num = copyStart + len - 1;
			if (copy.Length <= num)
			{
				throw new ArgumentNullException($"拷贝失败，目标List长度不够 : {copy.Length},  {num}");
			}
			int num2 = destStart + len - 1;
			if (dest.Length <= num2)
			{
				throw new ArgumentNullException($"拷贝失败，源数组长度不够 : {dest.Length},  {num2}");
			}
			IntPtr intPtr = (IntPtr)copy.Ptr + copyStart * UnsafeUtility.SizeOf<T>();
			IntPtr intPtr2 = (IntPtr)dest.GetUnsafePtr() + destStart * UnsafeUtility.SizeOf<T>();
			UnsafeUtility.MemCpy(size: len * UnsafeUtility.SizeOf<T>(), destination: (void*)intPtr2, source: (void*)intPtr);
		}
	}

	public unsafe static void CopyRangeFromArr<T>(NativeArray<T> copy, int copyStart, int len, int destStart, ref NativeArray<T> dest) where T : unmanaged
	{
		if (dest.IsCreated && len > 0)
		{
			int num = copyStart + len - 1;
			if (copy.Length <= num)
			{
				throw new ArgumentNullException($"拷贝失败，目标List长度不够 : {copy.Length},  {num}");
			}
			int num2 = destStart + len - 1;
			if (dest.Length <= num2)
			{
				throw new ArgumentNullException($"拷贝失败，源数组长度不够 : {dest.Length},  {num2}");
			}
			IntPtr intPtr = (IntPtr)copy.GetUnsafeReadOnlyPtr() + copyStart * UnsafeUtility.SizeOf<T>();
			IntPtr intPtr2 = (IntPtr)dest.GetUnsafePtr() + destStart * UnsafeUtility.SizeOf<T>();
			UnsafeUtility.MemCpy(size: len * UnsafeUtility.SizeOf<T>(), destination: (void*)intPtr2, source: (void*)intPtr);
		}
	}

	public unsafe static UnsafeList<T> Conver2UnsafeList<T>(NativeArray<T> src, Allocator allocator) where T : unmanaged
	{
		UnsafeList<T> result = new UnsafeList<T>(src.Length, allocator);
		if (src.Length == 0)
		{
			return result;
		}
		UnsafeUtility.MemCpy(result.Ptr, src.GetUnsafeReadOnlyPtr(), src.Length * UnsafeUtility.SizeOf<T>());
		result.Length = src.Length;
		result.Capacity = src.Length;
		return result;
	}

	public static void AddRange<T>(NativeArray<T> src, ref NativeArray<T> dest) where T : unmanaged
	{
		if (!src.IsCreated || !dest.IsCreated)
		{
			throw new ArgumentNullException($"拷贝失败，容器未创建 : {src.IsCreated},  {dest.IsCreated}");
		}
		NativeArray<T> nativeArray = new NativeArray<T>(dest.Length + src.Length, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		NativeArray<T>.Copy(dest, 0, nativeArray, 0, dest.Length);
		NativeArray<T>.Copy(src, 0, nativeArray, dest.Length, src.Length);
		dest.Dispose();
		dest = nativeArray;
	}

	public unsafe static void MemCpy<T>(object value, NativeArray<T> container, int start, int len, int size) where T : unmanaged
	{
		GCHandle gCHandle = GCHandle.Alloc(value, GCHandleType.Pinned);
		IntPtr intPtr = gCHandle.AddrOfPinnedObject();
		UnsafeUtility.MemCpy(source: (void*)((IntPtr)container.GetUnsafeReadOnlyPtr() + start * size), destination: (void*)intPtr, size: len * size);
		gCHandle.Free();
	}

	public unsafe static void MemCpy<T>(NativeList<T> container, object value, int start, int len, int size) where T : unmanaged
	{
		GCHandle gCHandle = GCHandle.Alloc(value, GCHandleType.Pinned);
		IntPtr intPtr = gCHandle.AddrOfPinnedObject();
		IntPtr intPtr2 = (IntPtr)container.GetUnsafePtr() + start * size;
		IntPtr intPtr3 = intPtr;
		UnsafeUtility.MemCpy((void*)intPtr2, (void*)intPtr3, len * size);
		gCHandle.Free();
	}

	public unsafe static void CopyRangeFromArr<T>(NativeArray<T> copy, int copyStart, int len, int destStart, ref NativeList<T> dest) where T : unmanaged
	{
		if (dest.IsCreated && len > 0)
		{
			int num = copyStart + len - 1;
			if (copy.Length <= num)
			{
				throw new ArgumentNullException($"拷贝失败，目标List长度不够 : {copy.Length},  {num}");
			}
			int num2 = destStart + len - 1;
			if (dest.Length <= num2)
			{
				throw new ArgumentNullException($"拷贝失败，源数组长度不够 : {dest.Length},  {num2}");
			}
			IntPtr intPtr = (IntPtr)copy.GetUnsafeReadOnlyPtr() + copyStart * UnsafeUtility.SizeOf<T>();
			IntPtr intPtr2 = (IntPtr)dest.GetUnsafePtr() + destStart * UnsafeUtility.SizeOf<T>();
			UnsafeUtility.MemCpy(size: len * UnsafeUtility.SizeOf<T>(), destination: (void*)intPtr2, source: (void*)intPtr);
		}
	}

	public static void Float3x3ToUnityMatrix(NativeList<float3x3> srcList, int srcIndex, Matrix4x4[] dest, int length)
	{
		if (!srcList.IsCreated)
		{
			throw new ArgumentNullException("转换失败，源容器未创建");
		}
		if (dest == null || dest.Length < length || srcIndex < 0 || length < 0 || srcIndex + length > srcList.Length)
		{
			throw new ArgumentNullException($"转换失败，容器长度不够 :  srcLength : {srcList.Length} | dest length : {dest?.Length ?? 0} | convertLength : {length}");
		}
		NativeArray<float4x4> nativeArray = new NativeArray<float4x4>(length, Allocator.TempJob);
		new ConvertToMatrix4x4Job
		{
			inputArray = srcList,
			srcStartIndex = srcIndex,
			outputArray = nativeArray
		}.Schedule(length, 64).Complete();
		MemCpy(dest, nativeArray, 0, length, UnsafeUtility.SizeOf<float4x4>());
		nativeArray.Dispose();
	}

	public static void Float3x3ToVector4(NativeList<float3x3> srcList, int srcIndex, Vector4[] dest1, Vector4[] dest2, Vector4[] dest3, int length)
	{
		if (!srcList.IsCreated)
		{
			throw new ArgumentNullException("转换失败，源容器未创建");
		}
		if (dest1 == null || dest1.Length < length || srcIndex < 0 || length < 0 || srcIndex + length > srcList.Length)
		{
			throw new ArgumentNullException($"转换失败，容器长度不够 :  srcLength : {srcList.Length} | dest length : {dest1?.Length ?? 0} | convertLength : {length}");
		}
		int num = dest1?.Length ?? 0;
		int num2 = dest2?.Length ?? 0;
		int num3 = dest3?.Length ?? 0;
		if (num != num2 || num != num3 || num2 != num3)
		{
			throw new ArgumentNullException($"转换失败，目标容器长度不匹配 : {num},  {num2},  {num3}");
		}
		NativeArray<float4> nativeArray = new NativeArray<float4>(length, Allocator.TempJob);
		NativeArray<float4> nativeArray2 = new NativeArray<float4>(length, Allocator.TempJob);
		NativeArray<float4> nativeArray3 = new NativeArray<float4>(length, Allocator.TempJob);
		new ConvertToVector4Job
		{
			inputArray = srcList,
			srcStartIndex = srcIndex,
			outputArray1 = nativeArray,
			outputArray2 = nativeArray2,
			outputArray3 = nativeArray3
		}.Schedule(length, 64).Complete();
		int size = UnsafeUtility.SizeOf<float4>();
		MemCpy(dest1, nativeArray, 0, length, size);
		MemCpy(dest2, nativeArray2, 0, length, size);
		MemCpy(dest3, nativeArray3, 0, length, size);
		nativeArray.Dispose();
		nativeArray2.Dispose();
		nativeArray3.Dispose();
	}

	public unsafe static void CopyFromUnsafeList<T>(UnsafeList<T> src, ref NativeList<T> nativeList) where T : unmanaged
	{
		if (src.IsCreated)
		{
			nativeList.Resize(src.Length, NativeArrayOptions.ClearMemory);
			UnsafeUtility.MemCpy(nativeList.GetUnsafePtr(), src.Ptr, nativeList.Length * UnsafeUtility.SizeOf<T>());
		}
	}

	public unsafe static void AddRangeFormUnsafeList<T>(UnsafeList<T> add, ref NativeList<T> nativeList) where T : unmanaged
	{
		if (nativeList.IsCreated && add.IsCreated)
		{
			int length = nativeList.Length;
			nativeList.Resize(length + add.Length, NativeArrayOptions.UninitializedMemory);
			void* ptr = add.Ptr;
			void* destination = (byte*)nativeList.GetUnsafePtr() + length * UnsafeUtility.SizeOf<T>();
			int num = add.Length * UnsafeUtility.SizeOf<T>();
			UnsafeUtility.MemCpy(destination, ptr, num);
		}
	}

	public static void AddRange<T>(T[] arr, ref NativeList<T> nativeList) where T : unmanaged
	{
		if (nativeList.IsCreated && arr != null)
		{
			int length = nativeList.Length;
			nativeList.Resize(length + arr.Length, NativeArrayOptions.UninitializedMemory);
			MemCpy(nativeList, arr, length, arr.Length, UnsafeUtility.SizeOf<T>());
		}
	}

	public unsafe static void CopyFromList<T>(List<T> src, ref UnsafeList<T> unsafeList) where T : unmanaged
	{
		if (src != null && src.Count >= 1)
		{
			unsafeList.Resize(src.Count);
			fixed (T* source = src.ToArray())
			{
				UnsafeUtility.MemCpy(unsafeList.Ptr, source, src.Count * UnsafeUtility.SizeOf<T>());
			}
		}
	}

	public unsafe static void AddRangeList<T>(UnsafeList<T> add, ref UnsafeList<T> destination) where T : unmanaged
	{
		int length = destination.Length;
		destination.Resize(length + add.Length);
		void* ptr = add.Ptr;
		void* destination2 = (byte*)destination.Ptr + length * UnsafeUtility.SizeOf<T>();
		int num = add.Length * UnsafeUtility.SizeOf<T>();
		UnsafeUtility.MemCpy(destination2, ptr, num);
	}

	public unsafe static UnsafeList<T> Array2UnsafeList<T>(T[] array, Allocator allocator) where T : unmanaged
	{
		if (array == null)
		{
			throw new ArgumentNullException("array");
		}
		UnsafeList<T> result = new UnsafeList<T>(array.Length, allocator);
		if (array.Length == 0)
		{
			return result;
		}
		result.Length = array.Length;
		fixed (T* source = array)
		{
			UnsafeUtility.MemCpy(result.Ptr, source, array.Length * UnsafeUtility.SizeOf<T>());
		}
		return result;
	}
}
