[AddComponentMenu("")]
public class CrashSightMonoBehaviour : MonoBehaviour
{
	private static CrashSightMonoBehaviour _instance;

	internal bool _isRunning = true;

	public static CrashSightMonoBehaviour Instance
	{
		get
		{
			if (_instance == null)
			{
				GameObject gameObject = new GameObject("CrashSightMonoBehaviour")
				{
					hideFlags = HideFlags.HideAndDontSave
				};
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				_instance = gameObject.AddComponent<CrashSightMonoBehaviour>();
			}
			return _instance;
		}
	}

	public event Action ApplicationResuming;

	public event Action ApplicationPausing;

	public event Action ApplicationQuitting;

	public void UpdatePauseStatus(bool paused)
	{
		if (paused && _isRunning)
		{
			_isRunning = false;
			ApplicationPausing?.Invoke();
		}
		else if (!paused && !_isRunning)
		{
			_isRunning = true;
			ApplicationResuming?.Invoke();
		}
	}

	internal void OnApplicationPause(bool pauseStatus)
	{
		UpdatePauseStatus(pauseStatus);
	}

	internal void OnApplicationFocus(bool hasFocus)
	{
		UpdatePauseStatus(!hasFocus);
	}

	private void OnApplicationQuit()
	{
		ApplicationQuitting?.Invoke();
		UnityEngine.Object.Destroy(gameObject);
	}

	private void Awake()
	{
		UnityEngine.Object.DontDestroyOnLoad(gameObject);
	}
}
