using UnityEngine;

namespace Flux;

public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
	protected static T _instance;

	public static T Instance
	{
		get
		{
			if (!Application.isPlaying)
			{
				return null;
			}
			if (_instance == null)
			{
				GameObject gameObject = GameObject.Find("DontDestroyOnLoadGO");
				if (gameObject == null)
				{
					gameObject = new GameObject("DontDestroyOnLoadGO");
					Object.DontDestroyOnLoad(gameObject);
				}
				GameObject gameObject2 = new GameObject(typeof(T).ToString());
				gameObject2.transform.SetParent(gameObject.transform, worldPositionStays: false);
				_instance = gameObject2.AddComponent<T>();
				_instance.Init();
			}
			return _instance;
		}
	}

	public virtual void Init()
	{
	}
}
