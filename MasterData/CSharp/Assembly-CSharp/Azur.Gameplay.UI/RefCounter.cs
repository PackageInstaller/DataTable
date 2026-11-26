using System;

namespace Azur.Gameplay.UI;

public class RefCounter
{
	private int m_refCount;

	private Action<object> m_onHandler;

	private Action<object> m_offHandler;

	private object m_tag;

	public RefCounter(Action<object> onHandler, Action<object> offHandler, object tag = null)
	{
		m_refCount = 0;
		m_onHandler = onHandler;
		m_offHandler = offHandler;
		m_tag = tag;
	}

	public void Reset()
	{
		m_refCount = 0;
		m_onHandler = null;
		m_offHandler = null;
		m_tag = null;
	}

	public int GetRefCount()
	{
		return m_refCount;
	}

	public void Retain()
	{
		if (m_refCount < 0)
		{
			throw new InvalidOperationException("[RefCounter.Retain] refCount < 0. Check your logic!");
		}
		m_refCount++;
		if (m_refCount == 1)
		{
			m_onHandler?.Invoke(m_tag);
		}
	}

	public void Release()
	{
		if (m_refCount <= 0)
		{
			throw new InvalidOperationException("[RefCounter.Release] refCount <= 0. Check your logic!");
		}
		m_refCount--;
		if (m_refCount == 0)
		{
			m_offHandler?.Invoke(m_tag);
		}
	}
}
