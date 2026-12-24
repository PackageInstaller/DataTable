public class SingletonMono<T> : MonoBehaviour where T : MonoBehaviour
{
	private static T _instance;

	public static T Instance
	{
		get
		{
			if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(null))
			{
				_instance = (T)UnityEngine.Object.FindObjectOfType((Type)(typeof(T)));
				if ((UnityEngine.Object)(_instance) == (UnityEngine.Object)(null))
				{
					GameObject gameObject = new GameObject();
					_instance = gameObject.AddComponent<T>();
					((UnityEngine.Object)(gameObject)).name = (string)(typeof(T).ToString());
					UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object)(gameObject));
				}
			}
			return _instance;
		}
	}

	public virtual void OnDestroy()
	{
		_instance = null;
	}
}
