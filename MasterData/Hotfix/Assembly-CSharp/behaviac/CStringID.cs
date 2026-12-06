namespace behaviac;

public struct CStringID(string str)
{
	private uint m_id = CRC32.CalcCRC(str);

	public void SetId(string str)
	{
		m_id = CRC32.CalcCRC(str);
	}

	public uint GetId()
	{
		return m_id;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (obj is CStringID cStringID)
		{
			return m_id == cStringID.m_id;
		}
		if (obj is string)
		{
			CStringID cStringID2 = new CStringID((string)obj);
			return m_id == cStringID2.m_id;
		}
		return false;
	}

	public bool Equals(CStringID p)
	{
		if ((object)p == null)
		{
			return false;
		}
		return m_id == p.m_id;
	}

	public override int GetHashCode()
	{
		return (int)m_id;
	}

	public static bool operator ==(CStringID a, CStringID b)
	{
		return a.m_id == b.m_id;
	}

	public static bool operator !=(CStringID a, CStringID b)
	{
		return a.m_id != b.m_id;
	}
}
