namespace FrameSync.Marshals
{
	public abstract class MarshalArrayBase : IDisposable
	{
		private static readonly List<IDisposable> ms_cache = new List<IDisposable>();

		protected IntPtr m_header;

		protected int m_length;

		protected int m_elementSize;

		protected bool m_disposed = false;

		protected Type m_elementType;

		public static long TotalMemory { get; private set; }

		public int Length => m_length;

		public int ElementSize => m_elementSize;

		public Type ElementType => m_elementType;

		public int ByteLength => m_length * m_elementSize;

		public unsafe void* Pointer => (void*)m_header;

		public IntPtr Ptr => m_header;

		[MethodImpl((MethodImplOptions)32)]
		public static void Cleanup()
		{
			foreach (IDisposable item in ms_cache)
			{
				item.Dispose();
			}
			ms_cache.Clear();
		}

		[MethodImpl((MethodImplOptions)32)]
		protected MarshalArrayBase(int length, Type type)
		{
			m_length = length;
			m_elementType = type;
			m_elementSize = Marshal.SizeOf(m_elementType);
			int num = m_length * m_elementSize;
			m_header = Marshal.AllocHGlobal(num);
			TotalMemory += num;
			ms_cache.Add(this);
		}

		~MarshalArrayBase()
		{
			Dispose();
		}

		protected void Dispose(bool disposing)
		{
			if (!m_disposed)
			{
				if (m_header != IntPtr.Zero)
				{
					TotalMemory -= m_length * m_elementSize;
					Marshal.FreeHGlobal(m_header);
					m_length = 0;
					m_header = IntPtr.Zero;
				}
				m_disposed = true;
			}
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		public unsafe void* GetElementPointer(int index)
		{
			return (byte*)(void*)m_header + index * m_elementSize;
		}

		public unsafe IntPtr GetElementPtr(int index)
		{
			return (IntPtr)((byte*)(void*)m_header + index * m_elementSize);
		}

		public unsafe T GetValue<T>(int index)
		{
			if (index < 0 || index >= m_length)
			{
				throw new IndexOutOfRangeException("index is out of range");
			}
			byte* ptr = (byte*)(void*)m_header + index * m_elementSize;
			return (T)Marshal.PtrToStructure((IntPtr)ptr, m_elementType);
		}

		public unsafe void SetValue<T>(int index, T value)
		{
			if (index < 0 || index >= m_length)
			{
				throw new IndexOutOfRangeException("index is out of range");
			}
			byte* ptr = (byte*)(void*)m_header + index * m_elementSize;
			Marshal.StructureToPtr(value, (IntPtr)ptr, fDeleteOld: true);
		}

		public static int IndexOf<T>(MarshalArrayBase source, T item, int beginIndex, int count)
		{
			if (beginIndex < 0 || count < 0)
			{
				throw new ArgumentException("beginIndex < 0 or count < 0");
			}
			if (source.Length - beginIndex < count)
			{
				count = source.Length - beginIndex;
			}
			int num = beginIndex + count;
			for (int i = beginIndex; i < num; i++)
			{
				if (source.GetValue<T>(i).Equals(item))
				{
					return i;
				}
			}
			return -1;
		}

		public static int LastIndexOf<T>(MarshalArrayBase source, T item, int beginIndex, int count)
		{
			if (beginIndex < 0 || count < 0)
			{
				throw new ArgumentException("beginIndex < 0 or count < 0");
			}
			if (beginIndex >= source.Length)
			{
				beginIndex = source.Length - 1;
			}
			if (beginIndex + 1 < count)
			{
				count = beginIndex + 1;
			}
			int num = beginIndex - count;
			for (int num2 = beginIndex; num2 > num; num2--)
			{
				if (source.GetValue<T>(num2).Equals(item))
				{
					return num2;
				}
			}
			return -1;
		}

		public static int Copy<T>(MarshalArrayBase source, int sourceOffset, T[] destination, int destOffset, int count)
		{
			if (sourceOffset < 0 || destOffset < 0 || count < 0)
			{
				throw new ArgumentException("sourceOffset < 0 or destOffset < 0 or count < 0");
			}
			if (source.Length - sourceOffset < count)
			{
				count = source.Length - sourceOffset;
			}
			if (destination.Length - destOffset < count)
			{
				count = destination.Length - destOffset;
			}
			int i = sourceOffset;
			int num = destOffset;
			for (int num2 = sourceOffset + count; i < num2; i++)
			{
				destination[num] = source.GetValue<T>(i);
				num++;
			}
			return count;
		}

		public static int Copy<T>(T[] source, int sourceOffset, MarshalArrayBase destination, int destOffset, int count)
		{
			if (sourceOffset < 0 || destOffset < 0 || count < 0)
			{
				throw new ArgumentException("sourceOffset < 0 or destOffset < 0 or count < 0");
			}
			if (source.Length - sourceOffset < count)
			{
				count = source.Length - sourceOffset;
			}
			if (destination.Length - destOffset < count)
			{
				count = destination.Length - destOffset;
			}
			int i = sourceOffset;
			int num = destOffset;
			for (int num2 = sourceOffset + count; i < num2; i++)
			{
				destination.SetValue(num, source[i]);
				num++;
			}
			return count;
		}

		public static int Copy(MarshalArrayBase source, int sourceOffset, MarshalArrayBase destination, int destOffset, int count)
		{
			if (sourceOffset < 0 || destOffset < 0 || count < 0)
			{
				throw new ArgumentException("sourceOffset < 0 or destOffset < 0 or count < 0");
			}
			if (source.Length - sourceOffset < count)
			{
				count = source.Length - sourceOffset;
			}
			if (destination.Length - destOffset < count)
			{
				count = destination.Length - destOffset;
			}
			return CopyBytes(source.Ptr, source.m_elementSize * sourceOffset, destination.Ptr, destination.m_elementSize * destOffset, source.m_elementSize * count);
		}

		public unsafe static int CopyBytes(IntPtr source, int sourceOffset, IntPtr destination, int destOffset, int count)
		{
			if (source == IntPtr.Zero)
			{
				throw new ArgumentException("source is null!");
			}
			if (destination == IntPtr.Zero)
			{
				throw new ArgumentException("destination is null");
			}
			if (sourceOffset < 0 || destOffset < 0 || count < 0)
			{
				throw new ArgumentException("sourceOffset < 0 or destOffset < 0 or count < 0");
			}
			if (count == 0)
			{
				return 0;
			}
			byte* ptr = (byte*)(void*)source;
			ptr += sourceOffset;
			byte* ptr2 = (byte*)(void*)destination;
			ptr2 += destOffset;
			if (ptr == ptr2)
			{
				return count;
			}
			if (source != destination || ptr > ptr2)
			{
				byte* ptr3 = ptr + count;
				while (ptr < ptr3)
				{
					*ptr2 = *ptr;
					ptr++;
					ptr2++;
				}
			}
			else
			{
				byte* ptr4 = ptr - 1;
				ptr = ptr + count - 1;
				ptr2 = ptr2 + count - 1;
				while (ptr > ptr4)
				{
					*ptr2 = *ptr;
					ptr--;
					ptr2--;
				}
			}
			return count;
		}
	}
}
