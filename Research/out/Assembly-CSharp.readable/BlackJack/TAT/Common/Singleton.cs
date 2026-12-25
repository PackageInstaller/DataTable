namespace BlackJack.TAT.Common;

public class Singleton<T> where T : new()
{
	private static T m_instance;

	public static T Instance()
	{
		if (m_instance == null)
		{
			m_instance = new T();
		}
		return m_instance;
	}
}
