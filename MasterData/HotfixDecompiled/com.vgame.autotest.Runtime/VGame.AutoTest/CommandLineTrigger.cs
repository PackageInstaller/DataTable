namespace VGame.AutoTest
{
	public static class CommandLineTrigger
	{
		private class InitCoroutineHelper : MonoBehaviour
		{
			private IEnumerator Start()
			{
				yield return new WaitForSeconds(2f);
				if (AutoTestManager.Instance == null && !string.IsNullOrEmpty(_pendingAction))
				{
					AutoTestManager.OnInstanceReady -= OnManagerReady;
					AutoTestManager.OnInstanceReady += OnManagerReady;
					AutoTestManager.EnsureInstance();
				}
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		private static string _pendingAction;

		private static string _pendingCase;

		private static float _pendingSpeed = 1f;

		private static bool _exitOnComplete;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void Initialize()
		{
			ParseArguments();
			if (!string.IsNullOrEmpty(_pendingAction))
			{
				UnityEngine.Debug.Log($"[AutoTest] CommandLine: action={_pendingAction}, case={_pendingCase}, speed={_pendingSpeed}");
				if (AutoTestManager.Instance != null)
				{
					ExecutePendingAction();
					return;
				}
				AutoTestManager.OnInstanceReady += OnManagerReady;
				GameObject gameObject = new GameObject("[AutoTest_InitHelper]");
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				gameObject.AddComponent<InitCoroutineHelper>();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}

		private static void OnManagerReady()
		{
			AutoTestManager.OnInstanceReady -= OnManagerReady;
			if (!string.IsNullOrEmpty(_pendingAction))
			{
				ExecutePendingAction();
			}
		}

		private static void ExecutePendingAction()
		{
			AutoTestManager instance = AutoTestManager.Instance;
			if (instance == null)
			{
				UnityEngine.Debug.LogError("[AutoTest] CommandLine: AutoTestManager not available.");
				return;
			}
			string pendingAction = _pendingAction;
			_pendingAction = null;
			switch (pendingAction.ToLower())
			{
			case "replay":
			case "play":
				if (string.IsNullOrEmpty(_pendingCase))
				{
					UnityEngine.Debug.LogError("[AutoTest] CommandLine: No test case specified (autotest_case).");
				}
				else
				{
					instance.StartReplay(_pendingCase, OnReplayComplete, _pendingSpeed);
				}
				break;
			case "record":
				if (string.IsNullOrEmpty(_pendingCase))
				{
					UnityEngine.Debug.LogError("[AutoTest] CommandLine: No test case name specified (autotest_case).");
				}
				else
				{
					instance.StartRecording(_pendingCase);
				}
				break;
			case "list":
			{
				List<string> testCaseList = instance.GetTestCaseList();
				UnityEngine.Debug.Log($"[AutoTest] Available test cases ({testCaseList.Count}):");
				{
					foreach (string item in testCaseList)
					{
						UnityEngine.Debug.Log("  - " + item);
					}
					break;
				}
			}
			default:
				UnityEngine.Debug.LogError("[AutoTest] CommandLine: Unknown action '" + pendingAction + "'");
				break;
			}
		}

		private static void OnReplayComplete(ReplayResult result)
		{
			UnityEngine.Debug.Log(result.ToString());
			if (_exitOnComplete)
			{
				int num = ((!result.Success) ? 1 : 0);
				UnityEngine.Debug.Log($"[AutoTest] Exiting application with code {num}.");
				Application.Quit(num);
			}
		}

		private static void ParseArguments()
		{
			ParseAndroidIntentExtras();
		}

		private static void ParseCommandLineArgs()
		{
			string[] commandLineArgs = Environment.GetCommandLineArgs();
			for (int i = 0; i < commandLineArgs.Length; i++)
			{
				switch (commandLineArgs[i].ToLower())
				{
				case "--autotest":
					if (i + 1 < commandLineArgs.Length)
					{
						_pendingAction = commandLineArgs[++i];
					}
					break;
				case "--autotest-case":
					if (i + 1 < commandLineArgs.Length)
					{
						_pendingCase = commandLineArgs[++i];
					}
					break;
				case "--autotest-speed":
				{
					if (i + 1 < commandLineArgs.Length && float.TryParse(commandLineArgs[++i], NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
					{
						_pendingSpeed = result;
					}
					break;
				}
				case "--autotest-exit-on-complete":
					_exitOnComplete = true;
					break;
				}
			}
		}

		private static void ParseAndroidIntentExtras()
		{
			try
			{
				using AndroidJavaClass androidJavaClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
				using AndroidJavaObject androidJavaObject = androidJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
				using AndroidJavaObject intent = androidJavaObject.Call<AndroidJavaObject>("getIntent", Array.Empty<object>());
				_pendingAction = GetStringExtra(intent, "autotest_action");
				_pendingCase = GetStringExtra(intent, "autotest_case");
				string stringExtra = GetStringExtra(intent, "autotest_speed");
				if (!string.IsNullOrEmpty(stringExtra) && float.TryParse(stringExtra, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					_pendingSpeed = result;
				}
				_exitOnComplete = GetBoolExtra(intent, "autotest_exit_on_complete", defaultValue: false);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("[AutoTest] Failed to parse Android intent extras: " + ex.Message);
			}
		}

		private static string GetStringExtra(AndroidJavaObject intent, string key)
		{
			try
			{
				return intent.Call<string>("getStringExtra", new object[1] { key });
			}
			catch
			{
				return null;
			}
		}

		private static bool GetBoolExtra(AndroidJavaObject intent, string key, bool defaultValue)
		{
			try
			{
				return intent.Call<bool>("getBooleanExtra", new object[2] { key, defaultValue });
			}
			catch
			{
				return defaultValue;
			}
		}
	}
}
