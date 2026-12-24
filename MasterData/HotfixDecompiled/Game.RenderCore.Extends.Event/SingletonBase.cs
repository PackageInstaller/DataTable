public abstract class SingletonBase<T> where T : new()
{
	private static T _ServiceContext;

	private static readonly object lockObj = new object();

	public static T Instance
	{
		get
		{
			if (_ServiceContext == null)
			{
				object obj = lockObj;
				bool lockTaken = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				try
				{
					Monitor.Enter(obj, ref lockTaken);
					if (_ServiceContext == null)
					{
						_ServiceContext = new T();
					}
				}
				finally
				{
					if (lockTaken)
					{
						Monitor.Exit(obj);
					}
				}
			}
			return _ServiceContext;
		}
	}

	protected SingletonBase()
	{
		OnInitialize();
	}

	public virtual void OnInitialize()
	{
	}

	public void Init()
	{
	}
}
