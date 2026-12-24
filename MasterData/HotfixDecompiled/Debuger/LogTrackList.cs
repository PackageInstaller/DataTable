public class LogTrackList<T> : ILogTrackList<T>, IDisposable where T : struct
{
	private T[] m_items;

	private int m_size;

	private int m_capcityStep;

	private int m_elementSize = 1;

	public LogTrackList()
	{
		m_capcityStep = 4;
		m_items = new T[4];
		m_size = 0;
		Type typeFromHandle = typeof(T);
		if (typeFromHandle == typeof(int))
		{
			m_elementSize = 4;
		}
		else if (typeFromHandle == typeof(ushort))
		{
			m_elementSize = 2;
		}
	}

	public LogTrackList(int capacityStep, int times)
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
		m_items = new T[capacityStep * times];
		m_size = 0;
		Type typeFromHandle = typeof(T);
		if (typeFromHandle == typeof(int))
		{
			m_elementSize = 4;
		}
		else if (typeFromHandle == typeof(ushort))
		{
			m_elementSize = 2;
		}
	}

	~LogTrackList()
	{
		Dispose();
	}

	public void Dispose()
	{
		m_items = null;
	}

	private bool AdjustCapacity(int newCapacity)
	{
		try
		{
			T[] array = new T[newCapacity];
			Array.Copy(m_items, 0, array, 0, m_size);
			m_items = array;
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	public void Add(T item)
	{
		if (m_size == m_items.Length)
		{
			int newCapacity = m_items.Length + m_capcityStep;
			if (!AdjustCapacity(newCapacity))
			{
				return;
			}
		}
		m_items[m_size++] = item;
	}

	public void Add(ushort item)
	{
		if (m_size == m_items.Length)
		{
			int newCapacity = m_items.Length + m_capcityStep;
			if (!AdjustCapacity(newCapacity))
			{
				return;
			}
		}
		m_items[m_size++] = (T)(object)item;
	}

	public void Add(int item)
	{
		if (m_size == m_items.Length)
		{
			int newCapacity = m_items.Length + m_capcityStep;
			if (!AdjustCapacity(newCapacity))
			{
				return;
			}
		}
		m_items[m_size++] = (T)(object)item;
	}

	public int GetMemorySize()
	{
		return m_elementSize * m_items.Length;
	}

	public void Clear()
	{
		m_size = 0;
	}

	public List<T> ToList()
	{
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
		for (int i = 0; i < m_size; i++)
		{
			list.Add(m_items[i]);
		}
		return list;
	}
}
