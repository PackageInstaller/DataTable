using UnityEngine;

namespace Lens.Framework;

public abstract class SingletonMonoManager<T> : MonoBehaviour, IManager where T : Component
{
	protected static T p_instance;

	public static bool isInstanced => p_instance != null;

	public virtual void Initialize()
	{
		if (p_instance == null)
		{
			p_instance = this as T;
		}
	}

	public virtual void Shutdown()
	{
		if ((bool)p_instance)
		{
			p_instance = null;
		}
		if ((bool)this && (bool)gameObject)
		{
			Object.Destroy(gameObject);
		}
	}
}
