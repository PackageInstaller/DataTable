using UnityEngine;

namespace BlackJack.ProjectU.WindowsExt;

public abstract class MonoSingleton<T> : MonoBehaviour where T : Component
{
	private static T instance;

	public static T Instance
	{
		get
		{
			if (instance == null)
			{
				instance = Object.FindObjectOfType<T>();
				if (instance == null)
				{
					instance = new GameObject
					{
						name = typeof(T).Name
					}.AddComponent<T>();
				}
			}
			return instance;
		}
	}

	protected virtual void Awake()
	{
		if (instance == null)
		{
			instance = this as T;
			Object.DontDestroyOnLoad(gameObject);
		}
		else
		{
			Object.Destroy(gameObject);
		}
	}
}
