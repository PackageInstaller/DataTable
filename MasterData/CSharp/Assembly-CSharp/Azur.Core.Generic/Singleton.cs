using System;

namespace Azur.Core.Generic;

public class Singleton<T> : IDisposable where T : Singleton<T>, new()
{
	private static T m_Instance;

	public static T Instance
	{
		get
		{
			if (m_Instance == null)
			{
				m_Instance = new T();
				if (m_Instance is ISingletonInit singletonInit)
				{
					singletonInit.Init();
				}
			}
			return m_Instance;
		}
	}

	public static bool hasInstance => m_Instance != null;

	public void Dispose()
	{
		if (m_Instance == this)
		{
			m_Instance = null;
		}
		OnDispose();
	}

	protected virtual void OnDispose()
	{
	}
}
