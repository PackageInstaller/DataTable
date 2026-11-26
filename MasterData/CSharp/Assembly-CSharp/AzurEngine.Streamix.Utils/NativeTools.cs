using TaggedAlloc;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace AzurEngine.Streamix.Utils;

public static class NativeTools
{
	public static NativeList<T> CreateList<T>(int capacity, NativeTagId tag) where T : unmanaged
	{
		NativeList<T> result = NativeTagFactory.CreateList<T>(capacity, Allocator.Persistent, tag);
		result.Resize(capacity, NativeArrayOptions.ClearMemory);
		return result;
	}

	public unsafe static void Clear<T>(NativeArray<T> arr, int sizeOfType) where T : struct
	{
		if (arr.IsCreated)
		{
			UnsafeUtility.MemSet(arr.GetUnsafePtr(), 0, arr.Length * sizeOfType);
		}
	}

	public unsafe static void FillWithMinusOne(NativeArray<int> arr)
	{
		if (arr.IsCreated)
		{
			int* unsafePtr = (int*)arr.GetUnsafePtr();
			UnsafeUtility.MemSet(unsafePtr, byte.MaxValue, arr.Length * 4);
		}
	}
}
