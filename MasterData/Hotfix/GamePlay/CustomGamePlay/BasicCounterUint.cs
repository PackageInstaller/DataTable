namespace CustomGamePlay;

public class BasicCounterUint
{
	private uint m_NextAvailableID;

	public BasicCounterUint(uint initID)
	{
		m_NextAvailableID = initID;
	}

	public BasicCounterUint()
	{
		m_NextAvailableID = 0u;
	}

	public uint GetNextAvailableID()
	{
		return ++m_NextAvailableID;
	}

	public uint GetSize()
	{
		return m_NextAvailableID;
	}
}
