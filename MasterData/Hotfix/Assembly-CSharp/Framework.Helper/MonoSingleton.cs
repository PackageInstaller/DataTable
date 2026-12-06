using UnityEngine;

namespace Framework.Helper;

public static class MonoSingleton<T> where T : MonoBehaviour
{
	private static T _instance;

	public static T Get()
	{
		if (_instance == null)
		{
			_instance = Object.FindObjectOfType<T>();
		}
		return _instance;
	}

	public static bool Valid()
	{
		return Get() != null;
	}

	public static void Set(T instance)
	{
		_instance = instance;
	}
}
