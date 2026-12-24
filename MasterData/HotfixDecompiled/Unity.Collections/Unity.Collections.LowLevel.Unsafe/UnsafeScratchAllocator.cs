namespace Unity.Collections.LowLevel.Unsafe
{
	[BurstCompatible]
	public unsafe struct UnsafeScratchAllocator(void* ptr, int capacityInBytes)
	{
		private unsafe void* m_Pointer = ptr;

		private int m_LengthInBytes = 0;

		private readonly int m_CapacityInBytes = capacityInBytes;

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		private void CheckAllocationDoesNotExceedCapacity(ulong requestedSize)
		{
			if (requestedSize > (ulong)m_CapacityInBytes)
			{
				throw new ArgumentException($"Cannot allocate more than provided size in UnsafeScratchAllocator. Requested: {requestedSize} Size: {m_LengthInBytes} Capacity: {m_CapacityInBytes}");
			}
		}

		public unsafe void* Allocate(int sizeInBytes, int alignmentInBytes)
		{
			if (sizeInBytes == 0)
			{
				return null;
			}
			ulong num = (ulong)(alignmentInBytes - 1);
			long num2 = ((long)(IntPtr)m_Pointer + m_LengthInBytes + (long)num) & (long)(~num);
			long num3 = (byte*)(void*)(IntPtr)num2 - (byte*)m_Pointer;
			num3 += sizeInBytes;
			m_LengthInBytes = (int)num3;
			return (void*)(IntPtr)num2;
		}

		[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
		public unsafe void* Allocate<T>(int count = 1) where T : struct
		{
			return Allocate(UnsafeUtility.SizeOf<T>() * count, UnsafeUtility.AlignOf<T>());
		}
	}
}
