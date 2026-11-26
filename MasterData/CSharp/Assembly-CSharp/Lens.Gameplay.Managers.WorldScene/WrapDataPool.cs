using System.Collections.Generic;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene;

public class WrapDataPool<T> where T : Object
{
	private Stack<WrapData<T>> m_pool = (Stack<WrapData<T>>)(object)new Stack<WrapData<WrapData<T>>>();

	private readonly int m_initialCapacity;

	public WrapDataPool(int initialCapacity = 10)
	{
		m_initialCapacity = initialCapacity;
		for (int i = 0; i < m_initialCapacity; i++)
		{
			((Stack<WrapData<WrapData<T>>>)(object)m_pool).Push((WrapData<WrapData<T>>)(object)new WrapData<T>(EPriority.DontCare));
		}
	}

	public WrapData<T> Get(EPriority priority)
	{
		WrapData<T> wrapData;
		if (((Stack<WrapData<WrapData<T>>>)(object)m_pool).Count > 0)
		{
			wrapData = (WrapData<T>)(object)((Stack<WrapData<WrapData<T>>>)(object)m_pool).Pop();
			wrapData.priority = priority;
		}
		else
		{
			wrapData = new WrapData<T>(priority);
		}
		return wrapData;
	}

	public void Release(WrapData<T> wrapData)
	{
		wrapData.Reset();
		((Stack<WrapData<WrapData<T>>>)(object)m_pool).Push((WrapData<WrapData<T>>)(object)wrapData);
	}

	public void Dispose()
	{
		((Stack<WrapData<WrapData<T>>>)(object)m_pool).Clear();
	}
}
