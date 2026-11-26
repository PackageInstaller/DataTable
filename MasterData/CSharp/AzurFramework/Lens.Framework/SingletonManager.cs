namespace Lens.Framework;

public abstract class SingletonManager<T> : IManager where T : class, new()
{
	protected static T p_instance;

	public static bool isInstanced => p_instance != null;

	public virtual void Initialize()
	{
		p_instance = this as T;
	}

	public virtual void Shutdown()
	{
		p_instance = null;
	}
}
