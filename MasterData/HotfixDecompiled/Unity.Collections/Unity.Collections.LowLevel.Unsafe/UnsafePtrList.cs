namespace Unity.Collections.LowLevel.Unsafe
{
	[Obsolete("Untyped UnsafePtrList is deprecated, please use UnsafePtrList<T> instead. (RemovedAfter 2021-05-18)", false)]
	[DebuggerTypeProxy(typeof(UnsafePtrListDebugView))]
	[DebuggerDisplay("Length = {Length}, Capacity = {Capacity}, IsCreated = {IsCreated}, IsEmpty = {IsEmpty}")]
	public struct UnsafePtrList : INativeDisposable, IDisposable, INativeList<IntPtr>, IIndexable<IntPtr>, IEnumerable<IntPtr>, IEnumerable
	{
		public struct ParallelReader
		{
			[NativeDisableUnsafePtrRestriction]
			public unsafe readonly void** Ptr;

			public readonly int Length;

			internal unsafe ParallelReader(void** ptr, int length)
			{
				Ptr = ptr;
				Length = length;
			}

			public unsafe int IndexOf(void* value)
			{
				for (int i = 0; i < Length; i++)
				{
					if (Ptr[i] == value)
					{
						return i;
					}
				}
				return -1;
			}

			public unsafe bool Contains(void* value)
			{
				return IndexOf(value) != -1;
			}
		}

		public struct ParallelWriter
		{
			[NativeDisableUnsafePtrRestriction]
			public unsafe readonly void* Ptr;

			[NativeDisableUnsafePtrRestriction]
			public unsafe UnsafeList* ListData;

			internal unsafe ParallelWriter(void* ptr, UnsafeList* listData)
			{
				Ptr = ptr;
				ListData = listData;
			}

			public unsafe void AddNoResize(void* value)
			{
				ListData->AddNoResize((IntPtr)value);
			}

			public unsafe void AddRangeNoResize(void** ptr, int length)
			{
				ListData->AddRangeNoResize<IntPtr>(ptr, length);
			}

			public unsafe void AddRangeNoResize(UnsafePtrList list)
			{
				ListData->AddRangeNoResize<IntPtr>(list.Ptr, list.Length);
			}
		}

		[NativeDisableUnsafePtrRestriction]
		public unsafe readonly void** Ptr;

		public readonly int length;

		public readonly int unused;

		public readonly int capacity;

		public readonly AllocatorManager.AllocatorHandle Allocator;

		public int Length
		{
			get
			{
				return length;
			}
			set
			{
			}
		}

		public int Capacity
		{
			get
			{
				return capacity;
			}
			set
			{
			}
		}

		public unsafe IntPtr this[int index]
		{
			get
			{
				return new IntPtr(Ptr[index]);
			}
			set
			{
				Ptr[index] = (void*)value;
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

		public unsafe ref IntPtr ElementAt(int index)
		{
			return ref *(IntPtr*)((byte*)Ptr + (nint)index * (nint)sizeof(IntPtr));
		}

		public unsafe UnsafePtrList(void** ptr, int length)
		{
			this = default;
			Ptr = ptr;
			this.length = length;
			capacity = length;
			Allocator = AllocatorManager.None;
		}

		public unsafe UnsafePtrList(int initialCapacity, AllocatorManager.AllocatorHandle allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
		{
			this = default;
			Ptr = null;
			length = 0;
			capacity = 0;
			Allocator = AllocatorManager.None;
			int size = IntPtr.Size;
			this.ListData() = new UnsafeList(size, size, initialCapacity, allocator, options);
		}

		public unsafe UnsafePtrList(int initialCapacity, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
		{
			this = default;
			Ptr = null;
			length = 0;
			capacity = 0;
			Allocator = AllocatorManager.None;
			int size = IntPtr.Size;
			this.ListData() = new UnsafeList(size, size, initialCapacity, allocator, options);
		}

		public unsafe static UnsafePtrList* Create(void** ptr, int length)
		{
			UnsafePtrList* ptr2 = AllocatorManager.Allocate<UnsafePtrList>(AllocatorManager.Persistent);
			*ptr2 = new UnsafePtrList(ptr, length);
			return ptr2;
		}

		public unsafe static UnsafePtrList* Create(int initialCapacity, Allocator allocator, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
		{
			UnsafePtrList* ptr = AllocatorManager.Allocate<UnsafePtrList>(allocator);
			*ptr = new UnsafePtrList(initialCapacity, allocator, options);
			return ptr;
		}

		public unsafe static void Destroy(UnsafePtrList* listData)
		{
			AllocatorManager.AllocatorHandle handle = ((listData->ListData().Allocator.Value == AllocatorManager.Invalid.Value) ? AllocatorManager.Persistent : listData->ListData().Allocator);
			listData->Dispose();
			AllocatorManager.Free(handle, listData);
		}

		public void Dispose()
		{
			this.ListData().Dispose();
		}

		[NotBurstCompatible]
		public JobHandle Dispose(JobHandle inputDeps)
		{
			return this.ListData().Dispose(inputDeps);
		}

		public void Clear()
		{
			this.ListData().Clear();
		}

		public void Resize(int length, NativeArrayOptions options = NativeArrayOptions.UninitializedMemory)
		{
			this.ListData().Resize<IntPtr>(length, options);
		}

		public void SetCapacity(int capacity)
		{
			this.ListData().SetCapacity<IntPtr>(capacity);
		}

		public void TrimExcess()
		{
			this.ListData().TrimExcess<IntPtr>();
		}

		public unsafe int IndexOf(void* value)
		{
			for (int i = 0; i < Length; i++)
			{
				if (Ptr[i] == value)
				{
					return i;
				}
			}
			return -1;
		}

		public unsafe bool Contains(void* value)
		{
			return IndexOf(value) != -1;
		}

		public unsafe void AddNoResize(void* value)
		{
			this.ListData().AddNoResize((IntPtr)value);
		}

		public unsafe void AddRangeNoResize(void** ptr, int length)
		{
			this.ListData().AddRangeNoResize<IntPtr>(ptr, length);
		}

		public unsafe void AddRangeNoResize(UnsafePtrList list)
		{
			this.ListData().AddRangeNoResize<IntPtr>(list.Ptr, list.Length);
		}

		public void Add(in IntPtr value)
		{
			this.ListData().Add(value);
		}

		public unsafe void Add(void* value)
		{
			this.ListData().Add((IntPtr)value);
		}

		public unsafe void AddRange(void* ptr, int length)
		{
			this.ListData().AddRange<IntPtr>(ptr, length);
		}

		public void AddRange(UnsafePtrList list)
		{
			this.ListData().AddRange<IntPtr>(list.ListData());
		}

		public void InsertRangeWithBeginEnd(int begin, int end)
		{
			this.ListData().InsertRangeWithBeginEnd<IntPtr>(begin, end);
		}

		public void RemoveAtSwapBack(int index)
		{
			this.ListData().RemoveAtSwapBack<IntPtr>(index);
		}

		public void RemoveRangeSwapBackWithBeginEnd(int begin, int end)
		{
			this.ListData().RemoveRangeSwapBackWithBeginEnd<IntPtr>(begin, end);
		}

		public void RemoveAt(int index)
		{
			this.ListData().RemoveAt<IntPtr>(index);
		}

		public void RemoveRangeWithBeginEnd(int begin, int end)
		{
			this.ListData().RemoveRangeWithBeginEnd<IntPtr>(begin, end);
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
			return new ParallelWriter(Ptr, (UnsafeList*)UnsafeUtility.AddressOf(ref this));
		}
	}
}
