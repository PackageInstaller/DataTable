namespace CustomGamePlay;

public class NamedIDUint<TCounter> where TCounter : BasicCounterUint, new()
{
	public readonly string InvalidName = "InvalidName";

	private static NamedIDUint<TCounter> m_InvalidID;

	public uint m_Index { get; private set; }

	public string m_Name { get; private set; }

	public int Index => (int)m_Index;

	protected static TCounter Counter { get; private set; }

	static NamedIDUint()
	{
		m_InvalidID = new NamedIDUint<TCounter>();
		Counter = new TCounter();
	}

	public NamedIDUint(string inName)
	{
		m_Name = inName;
		m_Index = Counter.GetNextAvailableID();
	}

	public NamedIDUint(NamedIDUint<TCounter> other)
	{
		m_Name = other.m_Name;
		m_Index = other.m_Index;
	}

	public NamedIDUint()
	{
		m_Name = InvalidName;
	}

	public static uint GetSize()
	{
		return Counter.GetSize();
	}

	public static NamedIDUint<TCounter> GetInvalidID()
	{
		return m_InvalidID;
	}
}
