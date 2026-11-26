using System;
using AzurEngine.Streamix.Utils;

namespace AzurEngine.Streamix.Render;

public class PropertyArray<T> : PoolClassBase<PropertyArray<T>>
{
	private static readonly IStreamixLogger sLog = StreamixLogger.Register($"PropertyArray<{typeof(T)}>");

	public const int kMaxInstanceCount = 511;

	public T[] Arr;

	protected override void OnNew()
	{
		Arr = new T[511];
	}

	protected override void OnRelease()
	{
		Array.Clear(Arr, 0, 511);
	}

	protected override void OnDestroy()
	{
		Arr = null;
	}
}
