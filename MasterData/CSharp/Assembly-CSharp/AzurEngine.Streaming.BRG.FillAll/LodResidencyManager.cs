using System;
using TaggedAlloc;
using Unity.Collections;

namespace AzurEngine.Streaming.BRG.FillAll;

public class LodResidencyManager : IDisposable
{
	public const byte LodUnloaded = byte.MaxValue;

	public const int OwnedLodMaskBitCount = 32;

	public const byte StateNone = 0;

	public const byte StateRequested = 1;

	public const byte StateNoValidLod = 3;

	public NativeArray<byte> currentLod;

	public NativeArray<byte> targetLod;

	public NativeArray<byte> targetState;

	public NativeArray<uint> ownedLodMask;

	private int _capacity;

	public int Capacity => _capacity;

	public void Init(int instObjCount)
	{
		_capacity = instObjCount;
		currentLod = NativeTagFactory.CreateArray<byte>(instObjCount, Allocator.Persistent, NativeTagId.LodResidencyManager_Init);
		targetLod = NativeTagFactory.CreateArray<byte>(instObjCount, Allocator.Persistent, NativeTagId.LodResidencyManager_Init);
		targetState = NativeTagFactory.CreateArray<byte>(instObjCount, Allocator.Persistent, NativeTagId.LodResidencyManager_Init);
		ownedLodMask = NativeTagFactory.CreateArray<uint>(instObjCount, Allocator.Persistent, NativeTagId.LodResidencyManager_Init);
		for (int i = 0; i < instObjCount; i++)
		{
			currentLod.set_Item(i, byte.MaxValue);
			targetLod.set_Item(i, byte.MaxValue);
			targetState.set_Item(i, (byte)0);
			ownedLodMask.set_Item(i, 0u);
		}
	}

	public void Dispose()
	{
		UnityContainerUtils.SafeDispose(ref currentLod);
		currentLod = default;
		UnityContainerUtils.SafeDispose(ref targetLod);
		targetLod = default;
		UnityContainerUtils.SafeDispose(ref targetState);
		targetState = default;
		UnityContainerUtils.SafeDispose(ref ownedLodMask);
		ownedLodMask = default;
		_capacity = 0;
	}
}
