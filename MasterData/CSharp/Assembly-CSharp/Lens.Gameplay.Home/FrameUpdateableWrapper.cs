using System;

namespace Lens.Gameplay.Home;

public class FrameUpdateableWrapper<T> : IFrameUpdateable
{
	private T m_Object;

	private Action<T> m_UpdateAction;

	public T Object => m_Object;

	public FrameUpdateableWrapper(T obj, Action<T> updateAction)
	{
		m_Object = obj;
		m_UpdateAction = updateAction;
	}

	public void OnUpdateSingle()
	{
		if (m_Object != null && m_UpdateAction != null)
		{
			m_UpdateAction(m_Object);
		}
	}
}
