using System;
using Unity.Collections;

namespace AzurEngine.Streaming.BRG.WP;

internal class CellLodResidency : IDisposable
{
	public const byte LodUnloaded = byte.MaxValue;

	public const byte StateNone = 0;

	public const byte StateRequested = 1;

	public NativeArray<byte> currentLod;

	public NativeArray<byte> targetLod;

	public NativeArray<byte> targetState;

	public void Init(int instObjCount)
	{
		currentLod = new NativeArray<byte>(instObjCount, Allocator.Persistent);
		targetLod = new NativeArray<byte>(instObjCount, Allocator.Persistent);
		targetState = new NativeArray<byte>(instObjCount, Allocator.Persistent);
		for (int i = 0; i < instObjCount; i++)
		{
			currentLod.set_Item(i, byte.MaxValue);
			targetLod.set_Item(i, byte.MaxValue);
			targetState.set_Item(i, (byte)0);
		}
	}

	public void Dispose()
	{
		UnityContainerUtils.SafeDispose(ref currentLod);
		UnityContainerUtils.SafeDispose(ref targetLod);
		UnityContainerUtils.SafeDispose(ref targetState);
	}
}
