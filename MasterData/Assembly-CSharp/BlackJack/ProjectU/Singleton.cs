namespace BlackJack.ProjectU;

public class Singleton<T> where T : Singleton<T>, new()
{
	private static T m_instance;

	public static T Default => Instance;

	public static T Instance
	{
		get
		{
			CreateInstance(_1: true);
			return m_instance;
		}
	}

	public static bool HasInstance => m_instance != null;

	public static void CreateInstance()
	{
		CreateInstance(_1: false);
	}

	private static void CreateInstance(bool _1)
	{
		if (m_instance == null)
		{
			m_instance = new T();
			m_instance.Init();
		}
	}

	public static void DestroyInstance()
	{
		if (m_instance != null)
		{
			m_instance.UnInit();
			m_instance = null;
		}
	}

	protected virtual void Init()
	{
	}

	protected virtual void UnInit()
	{
	}
}
