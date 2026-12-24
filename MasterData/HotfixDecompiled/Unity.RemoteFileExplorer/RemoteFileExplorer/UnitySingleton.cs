namespace RemoteFileExplorer
{
	public class UnitySingleton<T> : MonoBehaviour where T : UnityEngine.Component
	{
		private static T _instance;

		public static T Instance
		{
			get
			{
				if (_instance == null)
				{
					_instance = UnityEngine.Object.FindObjectOfType(typeof(T)) as T;
				}
				if (_instance == null)
				{
					_instance = new GameObject
					{
						hideFlags = HideFlags.HideAndDontSave
					}.AddComponent(typeof(T)) as T;
				}
				return _instance;
			}
		}

		private void Awake()
		{
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			if (_instance == null)
			{
				_instance = this as T;
			}
			else
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}
}
