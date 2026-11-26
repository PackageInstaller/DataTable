namespace AzurEngine.Streaming.BRG;

public abstract class Singleton<T> where T : class, new()
{
	protected static T _instance;

	public static T Get()
	{
		if (_instance == null)
		{
			return _instance = new T();
		}
		return _instance;
	}

	public void Ctor()
	{
	}

	public abstract void Init();

	public void Start()
	{
	}

	public void EnterGame()
	{
	}

	public void ExitGame()
	{
	}

	public abstract void Update();

	public abstract void LateUpdate();

	public virtual void MonoUpdate()
	{
	}

	public virtual void MonoLateUpdate()
	{
	}

	public void FixedUpdate()
	{
	}

	public void LateFixedUpdate()
	{
	}

	public abstract void Reset();

	public abstract void Dispose();
}
