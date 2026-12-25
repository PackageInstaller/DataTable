using System;
using System.Collections.Generic;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class EventPipe<T> where T : class
{
	protected List<IEventListener<T>> m_listenerList = new List<IEventListener<T>>();

	public void _0024jHb(IEventListener<T> p1)
	{
		m_listenerList.Add(p1);
	}

	public void _0024JHb(IEventListener<T> p1)
	{
		m_listenerList.Remove(p1);
	}

	public void _0024kHb(T p1)
	{
		foreach (IEventListener<T> item in new List<IEventListener<T>>(m_listenerList))
		{
			item._0024nId(p1);
		}
	}
}
