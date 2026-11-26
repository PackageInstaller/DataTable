using System;
using System.Collections;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld;

public sealed class Enumerator : IEnumerator<object>, IEnumerator, IDisposable
{
	private int m_state;

	private object m_current;

	private int m_count;

	object IEnumerator.Current => m_current;

	object IEnumerator<object>.Current => m_current;

	public Enumerator()
	{
	}

	public Enumerator(int state)
	{
		m_state = state;
	}

	bool IEnumerator.MoveNext()
	{
		switch (m_state)
		{
		case 0:
			m_state = -1;
			m_count = 0;
			if (m_count < 10)
			{
				m_current = m_count;
				m_state = 1;
				return true;
			}
			break;
		case 1:
			m_state = -1;
			m_count++;
			break;
		}
		return false;
	}

	void IEnumerator.Reset()
	{
		m_count = 0;
	}

	void IDisposable.Dispose()
	{
	}
}
