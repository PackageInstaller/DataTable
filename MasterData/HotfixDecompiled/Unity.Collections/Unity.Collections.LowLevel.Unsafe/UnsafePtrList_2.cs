namespace Unity.Collections.LowLevel.Unsafe
{
	[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
	[DebuggerTypeProxy(typeof(UnsafePtrListTDebugView<>))]
	[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}, IsEmpty = {IsEmpty}")]
	public struct UnsafePtrList<T> : INativeDisposable, IDisposable, IEnumerable<IntPtr>, IEnumerable where T : unmanaged
	{
		[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
		public struct ParallelReader
		{
			[NativeDisableUnsafePtrRestriction]
			public unsafe readonly T** Ptr;

			public readonly int Length;

			internal unsafe ParallelReader(T** ptr, int length)
			{
				Ptr = ptr;
				Length = length;
			}

			public unsafe int IndexOf(void* ptr)
			{
				for (int i = 0; i < Length; i++)
				{
					if (Ptr[i] == ptr)
					{
						return i;
					}
				}
				return -1;
			}

			public unsafe bool Contains(void* ptr)
			{
				return IndexOf(ptr) != -1;
			}
		}

		[BurstCompatible(GenericTypeArguments = new Type[] { typeof(int) })]
		public struct ParallelWriter
		{
			[NativeDisableUnsafePtrRestriction]
			public unsafe readonly T** Ptr;

			[NativeDisableUnsafePtrRestriction]
			public unsafe UnsafeList<IntPtr>* ListData;

			internal unsafe ParallelWriter(T** ptr, UnsafeList<IntPtr>* listData)
			{
				Ptr = ptr;
				ListData = listData;
			}

			public unsafe void AddNoResize(T* value)
			{
				ListData->AddNoResize((IntPtr)value);
			}

			public unsafe void AddRangeNoResize(T** ptr, int count)
			{
				ListData->AddRangeNoResize(ptr, count);
			}

			public unsafe void AddRangeNoResize(UnsafePtrList<T> list)
			{
				ListData->AddRangeNoResize(list.Ptr, list.Length);
			}
		}

		[NativeDisableUnsafePtrRestriction]
		public unsafe readonly T** Ptr;

		public readonly int m_length;

		public readonly int m_capacity;

		public readonly AllocatorManager.AllocatorHandle Allocator;

		[Obsolete("Use Length property (UnityUpgradable) -> Length", true)]
		public int length;

		[Obsolete("Use Capacity property (UnityUpgradable) -> Capacity", true)]
		public int capacity;

		public int Length
		{
			get
			{
				return UnsafePtrListTExtensions.ListData(ref this).Length;
			}
			set
			{
				UnsafePtrListTExtensions.ListData(ref this).Length = value;
			}
		}

		public int Capacity
		{
			get
			{
				return UnsafePtrListTExtensions.ListData(ref this).Capacity;
			}
			set
			{
				UnsafePtrListTExtensions.ListData(ref this).Capacity = value;
			}
		}

		public unsafe T* this[int index]
		{
			get
			{
				return Ptr[CollectionHelper.AssumePositive(index)];
			}
			set
			{
				Ptr[CollectionHelper.AssumePositive(index)] = value;
			}
		}

		public bool IsEmpty
		{
			get
			{
				if (IsCreated)
				{
					return Length == 0;
				}
				return true;
			}
		}

		public unsafe bool IsCreated => Ptr != null;

		public unsafe ref T* ElementAt(int index)
		{
			return ref Ptr[CollectionHelper.AssumePositive(index)];
		}

		public unsafe UnsafePtrList(T** ptr, int length)
		{
			this = default;
			Ptr = ptr;
			m_length = length;
			m_capacity = length;
			Allocator = AllocatorManager.None;
		}

		public unsafe UnsafePtrList(int initialCapacity, AllocatorManager.AllocatorHandle allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
		{
			this = default;
			Ptr = null;
			m_length = 0;
			m_capacity = 0;
			Allocator = AllocatorManager.None;
			UnsafePtrListTExtensions.ListData(ref this) = new UnsafeList<IntPtr>(initialCapacity, allocator, options);
		}

		public unsafe static UnsafePtrList<T>* Create(T** ptr, int length)
		{
			UnsafePtrList<T>* ptr2 = AllocatorManager.Allocate<UnsafePtrList<T>>(AllocatorManager.Persistent);
			*ptr2 = new UnsafePtrList<T>(ptr, length);
			return ptr2;
		}

		public unsafe static UnsafePtrList<T>* Create(int initialCapacity, AllocatorManager.AllocatorHandle allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
		{
			UnsafePtrList<T>* ptr = AllocatorManager.Allocate<UnsafePtrList<T>>(allocator);
			*ptr = new UnsafePtrList<T>(initialCapacity, allocator, options);
			return ptr;
		}

		public unsafe static void Destroy(UnsafePtrList<T>* listData)
		{
			AllocatorManager.AllocatorHandle handle = ((UnsafePtrListTExtensions.ListData(ref *listData).Allocator.Value == AllocatorManager.Invalid.Value) ? AllocatorManager.Persistent : UnsafePtrListTExtensions.ListData(ref *listData).Allocator);
			listData->Dispose();
			AllocatorManager.Free(handle, listData);
		}

		public void Dispose()
		{
			UnsafePtrListTExtensions.ListData(ref this).Dispose();
		}

		[NotBurstCompatible]
		public JobHandle Dispose(JobHandle inputDeps)
		{
			return UnsafePtrListTExtensions.ListData(ref this).Dispose(inputDeps);
		}

		public void Clear()
		{
			UnsafePtrListTExtensions.ListData(ref this).Clear();
		}

		public void Resize(int length, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
		{
			UnsafePtrListTExtensions.ListData(ref this).Resize(length, options);
		}

		public void SetCapacity(int capacity)
		{
			UnsafePtrListTExtensions.ListData(ref this).SetCapacity(capacity);
		}

		public void TrimExcess()
		{
			UnsafePtrListTExtensions.ListData(ref this).TrimExcess();
		}

		public unsafe int IndexOf(void* ptr)
		{
			for (int i = 0; i < Length; i++)
			{
				if (Ptr[i] == ptr)
				{
					return i;
				}
			}
			return -1;
		}

		public unsafe bool Contains(void* ptr)
		{
			return IndexOf(ptr) != -1;
		}

		public unsafe void AddNoResize(void* value)
		{
			UnsafePtrListTExtensions.ListData(ref this).AddNoResize((IntPtr)value);
		}

		public unsafe void AddRangeNoResize(void** ptr, int count)
		{
			UnsafePtrListTExtensions.ListData(ref this).AddRangeNoResize(ptr, count);
		}

		public unsafe void AddRangeNoResize(UnsafePtrList<T> list)
		{
			UnsafePtrListTExtensions.ListData(ref this).AddRangeNoResize(list.Ptr, list.Length);
		}

		public void Add(in IntPtr value)
		{
			UnsafePtrListTExtensions.ListData(ref this).Add(in value);
		}

		public unsafe void Add(void* value)
		{
			UnsafePtrListTExtensions.ListData(ref this).Add((IntPtr)value);
		}

		public unsafe void AddRange(void* ptr, int length)
		{
			UnsafePtrListTExtensions.ListData(ref this).AddRange(ptr, length);
		}

		public void AddRange(UnsafePtrList<T> list)
		{
			UnsafePtrListTExtensions.ListData(ref this).AddRange(UnsafePtrListTExtensions.ListData(ref list));
		}

		public void InsertRangeWithBeginEnd(int begin, int end)
		{
			UnsafePtrListTExtensions.ListData(ref this).InsertRangeWithBeginEnd(begin, end);
		}

		public void RemoveAtSwapBack(int index)
		{
			UnsafePtrListTExtensions.ListData(ref this).RemoveAtSwapBack(index);
		}

		public void RemoveRangeSwapBack(int index, int count)
		{
			UnsafePtrListTExtensions.ListData(ref this).RemoveRangeSwapBack(index, count);
		}

		[Obsolete("RemoveRangeSwapBackWithBeginEnd(begin, end) is deprecated, use RemoveRangeSwapBack(index, count) instead. (RemovedAfter 2021-06-02)", false)]
		public void RemoveRangeSwapBackWithBeginEnd(int begin, int end)
		{
			UnsafePtrListTExtensions.ListData(ref this).RemoveRangeSwapBackWithBeginEnd(begin, end);
		}

		public void RemoveAt(int index)
		{
			UnsafePtrListTExtensions.ListData(ref this).RemoveAt(index);
		}

		public void RemoveRange(int index, int count)
		{
			UnsafePtrListTExtensions.ListData(ref this).RemoveRange(index, count);
		}

		[Obsolete("RemoveRangeWithBeginEnd(begin, end) is deprecated, use RemoveRange(index, count) instead. (RemovedAfter 2021-06-02)", false)]
		public void RemoveRangeWithBeginEnd(int begin, int end)
		{
			UnsafePtrListTExtensions.ListData(ref this).RemoveRangeWithBeginEnd(begin, end);
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			throw new NotImplementedException();
		}

		IEnumerator<IntPtr> IEnumerable<IntPtr>.GetEnumerator()
		{
			throw new NotImplementedException();
		}

		public unsafe ParallelReader AsParallelReader()
		{
			return new ParallelReader(Ptr, Length);
		}

		public unsafe ParallelWriter AsParallelWriter()
		{
			return new ParallelWriter(Ptr, (UnsafeList<IntPtr>*)UnsafeUtility.AddressOf(ref this));
		}
	}
}
