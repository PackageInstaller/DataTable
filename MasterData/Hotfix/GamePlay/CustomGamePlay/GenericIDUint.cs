namespace CustomGamePlay;

public class GenericIDUint<TCounter> where TCounter : BasicCounterUint, new()
{
	private static GenericIDUint<TCounter> m_InvalidID;

	public uint m_Index { get; private set; }

	protected static TCounter Counter { get; private set; }

	static GenericIDUint()
	{
		m_InvalidID = new GenericIDUint<TCounter>();
		Counter = new TCounter();
	}

	public GenericIDUint(GenericIDUint<TCounter> other)
	{
		m_Index = other.m_Index;
	}

	public GenericIDUint()
	{
	}

	protected GenericIDUint(uint inIndex)
	{
		m_Index = inIndex;
	}

	public static GenericIDUint<TCounter> GetNextID()
	{
		return new GenericIDUint<TCounter>(Counter.GetNextAvailableID());
	}

	public static GenericIDUint<TCounter> GetInvalidID()
	{
		return m_InvalidID;
	}

	public static uint GetSize()
	{
		return Counter.GetSize();
	}

	public override int GetHashCode()
	{
		return (int)m_Index;
	}

	public override string ToString()
	{
		return m_Index.ToString();
	}
}
