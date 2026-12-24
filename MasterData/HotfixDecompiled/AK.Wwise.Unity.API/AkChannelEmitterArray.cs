public class AkChannelEmitterArray : IDisposable
{
	public IntPtr m_Buffer;

	private IntPtr m_Current;

	private uint m_MaxCount;

	public uint Count { get; private set; }

	public AkChannelEmitterArray(uint in_Count)
	{
		m_Buffer = Marshal.AllocHGlobal((int)(in_Count * 52));
		m_Current = m_Buffer;
		m_MaxCount = in_Count;
		Count = 0u;
	}

	public void Dispose()
	{
		if (m_Buffer != IntPtr.Zero)
		{
			Marshal.FreeHGlobal(m_Buffer);
			m_Buffer = IntPtr.Zero;
			m_MaxCount = 0u;
		}
	}

	~AkChannelEmitterArray()
	{
		Dispose();
	}

	public void Reset()
	{
		m_Current = m_Buffer;
		Count = 0u;
	}

	public void Add(AkVector64 in_Pos, Vector3 in_Forward, Vector3 in_Top, uint in_ChannelMask)
	{
		if (Count >= m_MaxCount)
		{
			throw new IndexOutOfRangeException("Out of range access in AkChannelEmitterArray");
		}
		Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Forward.x), 0));
		m_Current = (IntPtr)(m_Current.ToInt64() + 4);
		Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Forward.y), 0));
		m_Current = (IntPtr)(m_Current.ToInt64() + 4);
		Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Forward.z), 0));
		m_Current = (IntPtr)(m_Current.ToInt64() + 4);
		Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Top.x), 0));
		m_Current = (IntPtr)(m_Current.ToInt64() + 4);
		Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Top.y), 0));
		m_Current = (IntPtr)(m_Current.ToInt64() + 4);
		Marshal.WriteInt32(m_Current, BitConverter.ToInt32(BitConverter.GetBytes(in_Top.z), 0));
		m_Current = (IntPtr)(m_Current.ToInt64() + 4);
		Marshal.WriteInt64(m_Current, BitConverter.ToInt64(BitConverter.GetBytes(in_Pos.X), 0));
		m_Current = (IntPtr)(m_Current.ToInt64() + 8);
		Marshal.WriteInt64(m_Current, BitConverter.ToInt64(BitConverter.GetBytes(in_Pos.Y), 0));
		m_Current = (IntPtr)(m_Current.ToInt64() + 8);
		Marshal.WriteInt64(m_Current, BitConverter.ToInt64(BitConverter.GetBytes(in_Pos.Z), 0));
		m_Current = (IntPtr)(m_Current.ToInt64() + 8);
		Marshal.WriteInt32(m_Current, (int)in_ChannelMask);
		m_Current = (IntPtr)(m_Current.ToInt64() + 4);
		Count++;
	}
}
