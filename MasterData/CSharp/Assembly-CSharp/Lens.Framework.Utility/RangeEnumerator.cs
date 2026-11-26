namespace Lens.Framework.Utility;

public ref struct RangeEnumerator
{
	private int m_current;

	private readonly int m_end;

	private readonly int m_step;

	public int Current => m_current;

	public bool MoveNext()
	{
		m_current += m_step;
		return ((m_current - m_end) ^ m_step) < 0;
	}

	public RangeEnumerator(int start, int end, int step = 1)
	{
		m_current = start - step;
		m_end = end;
		m_step = step;
	}
}
