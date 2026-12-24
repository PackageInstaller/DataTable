namespace Unity.Collections
{
	[StructLayout(LayoutKind.Sequential, Size = 1)]
	[BurstCompatible]
	internal struct Memory
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		[BurstCompatible]
		internal struct Unmanaged
		{
			[StructLayout(LayoutKind.Sequential, Size = 1)]
			[BurstCompatible]
			internal struct Array
			{
				private static bool IsCustom(AllocatorManager.AllocatorHandle allocator)
				{
					return allocator.Index >= 64;
				}

				private unsafe static void* CustomResize(void* oldPointer, long oldCount, long newCount, AllocatorManager.AllocatorHandle allocator, long size, int align)
				{
					AllocatorManager.Block block = new AllocatorManager.Block
					{
						Range = 
						{
							Allocator = allocator,
							Items = (int)newCount,
							Pointer = (IntPtr)oldPointer
						},
						BytesPerItem = (int)size,
						Alignment = align,
						AllocatedItems = (int)oldCount
					};
					AllocatorManager.Try(ref block);
					return (void*)block.Range.Pointer;
				}

				internal unsafe static void* Resize(void* oldPointer, long oldCount, long newCount, AllocatorManager.AllocatorHandle allocator, long size, int align)
				{
					int num = math.max(64, align);
					if (IsCustom(allocator))
					{
						return CustomResize(oldPointer, oldCount, newCount, allocator, size, num);
					}
					void* ptr = default;
					if (newCount > 0)
					{
						ptr = UnsafeUtility.Malloc(newCount * size, num, allocator.ToAllocator);
						if (oldCount > 0)
						{
							long size2 = math.min(oldCount, newCount) * size;
							UnsafeUtility.MemCpy(ptr, oldPointer, size2);
						}
					}
					if (oldCount > 0)
					{
						UnsafeUtility.Free(oldPointer, allocator.ToAllocator);
					}
					return ptr;
				}

				[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
				internal unsafe static T* Resize<T>(T* oldPointer, long oldCount, long newCount, AllocatorManager.AllocatorHandle allocator) where T : unmanaged
				{
					return (T*)Resize(oldPointer, oldCount, newCount, allocator, UnsafeUtility.SizeOf<T>(), UnsafeUtility.AlignOf<T>());
				}

				[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
				internal unsafe static T* Allocate<T>(long count, AllocatorManager.AllocatorHandle allocator) where T : unmanaged
				{
					return Resize<T>(null, 0L, count, allocator);
				}

				[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
				internal unsafe static void Free<T>(T* pointer, long count, AllocatorManager.AllocatorHandle allocator) where T : unmanaged
				{
					if (pointer != null)
					{
						Resize(pointer, count, 0L, allocator);
					}
				}
			}

			internal unsafe static void* Allocate(long size, int align, AllocatorManager.AllocatorHandle allocator)
			{
				return Array.Resize(null, 0L, 1L, allocator, size, align);
			}

			internal unsafe static void Free(void* pointer, AllocatorManager.AllocatorHandle allocator)
			{
				if (pointer != null)
				{
					Array.Resize(pointer, 1L, 0L, allocator, 1L, 1);
				}
			}

			[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
			internal unsafe static T* Allocate<T>(AllocatorManager.AllocatorHandle allocator) where T : unmanaged
			{
				return Array.Resize<T>(null, 0L, 1L, allocator);
			}

			[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
			internal unsafe static void Free<T>(T* pointer, AllocatorManager.AllocatorHandle allocator) where T : unmanaged
			{
				if (pointer != null)
				{
					Array.Resize(pointer, 1L, 0L, allocator);
				}
			}
		}

		[StructLayout(LayoutKind.Sequential, Size = 1)]
		[BurstCompatible]
		internal struct Array
		{
			[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
			internal unsafe static void Set<T>(T* pointer, long count, T t = default(T)) where T : unmanaged
			{
				UnsafeUtility.SizeOf<T>();
				for (int i = 0; i < count; i++)
				{
					pointer[i] = t;
				}
			}

			[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
			internal unsafe static void Clear<T>(T* pointer, long count) where T : unmanaged
			{
				long size = count * UnsafeUtility.SizeOf<T>();
				UnsafeUtility.MemClear(pointer, size);
			}

			[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
			internal unsafe static void Copy<T>(T* dest, T* src, long count) where T : unmanaged
			{
				long size = count * UnsafeUtility.SizeOf<T>();
				UnsafeUtility.MemCpy(dest, src, size);
			}
		}

		internal const long k_MaximumRamSizeInBytes = 1099511627776L;

		[Conditional("ENABLE_UNITY_COLLECTIONS_CHECKS")]
		internal static void CheckByteCountIsReasonable(long size)
		{
			if (size < 0)
			{
				throw new InvalidOperationException("Attempted to operate on {size} bytes of memory: nonsensical");
			}
			if (size > 1099511627776L)
			{
				throw new InvalidOperationException("Attempted to operate on {size} bytes of memory: too big");
			}
		}
	}
}
