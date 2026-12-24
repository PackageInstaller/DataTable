public class LogTrackListMarshal<T> : ILogTrackList<T>, IDisposable where T : struct
{
	private readonly object m_syncRoot = new object();

	private IntPtr m_items;

	private int m_capacity;

	private int m_capcityStep;

	private int m_size;

	private int m_elementSize = 1;

	private Type m_elementType;

	private bool m_disposed;

	public LogTrackListMarshal()
	{
		m_capcityStep = 4;
		m_elementType = typeof(T);
		m_elementSize = Marshal.SizeOf(m_elementType);
		m_capacity = m_capcityStep;
		m_items = Marshal.AllocHGlobal(m_capacity * m_elementSize);
		m_size = 0;
	}

	~LogTrackListMarshal()
	{
		Dispose();
	}

	public LogTrackListMarshal(int capacityStep, int times)
	{
		if (capacityStep < 0)
		{
			throw new ArgumentException("CapacityStep不能小于0！");
		}
		if (capacityStep == 0)
		{
			capacityStep = 4;
		}
		m_capcityStep = capacityStep;
		m_elementType = typeof(T);
		m_elementSize = Marshal.SizeOf(m_elementType);
		m_capacity = m_capcityStep * times;
		m_items = Marshal.AllocHGlobal(m_capacity * m_elementSize);
		m_size = 0;
	}

	public void Dispose()
	{
		lock (m_syncRoot)
		{
			if (!m_disposed)
			{
				IntPtr items = m_items;
				m_items = IntPtr.Zero;
				m_capacity = 0;
				m_size = 0;
				m_disposed = true;
				if (items != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(items);
				}
			}
		}
	}

	public unsafe void Add(ushort item)
	{
		lock (m_syncRoot)
		{
			if (m_disposed)
			{
				return;
			}
			if (m_size == m_capacity)
			{
				int newCapacity = m_capacity + m_capcityStep;
				if (!AdjustCapacity(newCapacity))
				{
					return;
				}
			}
			ushort* ptr = (ushort*)(void*)m_items;
			ptr[m_size] = item;
			m_size++;
		}
	}

	public unsafe void Add(int item)
	{
		lock (m_syncRoot)
		{
			if (m_disposed)
			{
				return;
			}
			if (m_size == m_capacity)
			{
				int newCapacity = m_capacity + m_capcityStep;
				if (!AdjustCapacity(newCapacity))
				{
					return;
				}
			}
			int* ptr = (int*)(void*)m_items;
			ptr[m_size] = item;
			m_size++;
		}
	}

	private bool AdjustCapacity(int newCapacity)
	{
		IntPtr intPtr = IntPtr.Zero;
		try
		{
			lock (m_syncRoot)
			{
				if (m_disposed)
				{
					return false;
				}
				intPtr = Marshal.AllocHGlobal(newCapacity * m_elementSize);
				CopyBytes(m_items, 0, intPtr, 0, m_capacity * m_elementSize);
				Marshal.FreeHGlobal(m_items);
				m_items = intPtr;
				intPtr = IntPtr.Zero;
				m_capacity = newCapacity;
				return true;
			}
		}
		catch (Exception)
		{
			if (intPtr != IntPtr.Zero)
			{
				Marshal.FreeHGlobal(intPtr);
			}
			return false;
		}
	}

	public int GetMemorySize()
	{
		lock (m_syncRoot)
		{
			return m_elementSize * m_capacity;
		}
	}

	public void Clear()
	{
		lock (m_syncRoot)
		{
			if (!m_disposed)
			{
				m_size = 0;
			}
		}
	}

	public List<T> ToList()
	{
		lock (m_syncRoot)
		{
			if (m_disposed)
			{
				return new List<T>();
			}
			List<T> list = null;
			try
			{
				list = new List<T>(m_size);
			}
			catch (Exception ex)
			{
				Debuger.LogError(ex.Message);
				return new List<T>();
			}
			if (m_elementType == typeof(int))
			{
				T[] array = new T[m_size];
				Marshal.Copy(m_items, (int[])(object)array, 0, m_size);
				list.AddRange(array);
			}
			else if (m_elementType == typeof(ushort))
			{
				short[] array2 = new short[m_size];
				Marshal.Copy(m_items, array2, 0, m_size);
				for (int i = 0; i < m_size; i++)
				{
					list.Add((T)(object)(ushort)array2[i]);
				}
			}
			return list;
		}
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
