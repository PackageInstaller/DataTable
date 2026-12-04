using System;

namespace IQIGame.Onigao.Framework;

public class Singleton<T> where T : Singleton<T>
{
	private static T m_Instance;

	public static T Instance
	{
		get
		{
			if (m_Instance == null)
			{
				m_Instance = (T)Activator.CreateInstance(typeof(T), nonPublic: true);
			}
			return m_Instance;
		}
	}

	protected Singleton()
	{
	}
}
