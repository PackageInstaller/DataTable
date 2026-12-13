using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class EventPipe<T> where T : class
{
	protected List<IEventListener<T>> m_listenerList = new List<IEventListener<T>>();

	public void _0024Ahb(IEventListener<T> _1)
	{
		m_listenerList.Add(_1);
	}

	public void _0024bhb(IEventListener<T> _1)
	{
		m_listenerList.Remove(_1);
	}

	public void _0024Bhb(T _1)
	{
		foreach (IEventListener<T> item in new List<IEventListener<T>>(m_listenerList))
		{
			item._0024jdd(_1);
		}
	}
}
