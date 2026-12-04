using UnityEngine;

namespace IQIGame.Onigao.Framework;

public class SingletonMono<T> : MonoBehaviour where T : MonoBehaviour
{
	protected static T instance;

	public static T Instance
	{
		get
		{
			if (instance == null)
			{
				NewInstance();
				if (instance == null)
				{
					instance = new GameObject(typeof(T).ToString()).AddComponent<T>();
				}
			}
			return instance;
		}
	}

	private static void NewInstance()
	{
		if (!instance)
		{
			instance = (T)Object.FindObjectOfType(typeof(T));
		}
	}
}
