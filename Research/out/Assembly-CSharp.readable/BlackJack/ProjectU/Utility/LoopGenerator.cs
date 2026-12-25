using System.Collections.Generic;

namespace BlackJack.ProjectU.Utility;

public class LoopGenerator<T>
{
	private int m_index;

	private IList<T> m_inputSource;

	public LoopGenerator(IList<T> p1)
	{
		m_inputSource = p1;
		m_index = 0;
	}

	public T GetNextElement()
	{
		int count = m_inputSource.Count;
		if (m_index < 0 || m_index >= count)
		{
			return default;
		}
		T result = m_inputSource.get_Item(m_index);
		m_index = (m_index + 1) % count;
		return result;
	}
}
