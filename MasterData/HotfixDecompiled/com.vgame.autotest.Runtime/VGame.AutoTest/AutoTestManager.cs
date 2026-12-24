namespace VGame.AutoTest
{
	public class AutoTestManager : MonoBehaviour
	{
		private EventRecorder _recorder;

		private float _lastAutoSaveTime;

		private int _eventsAtLastAutoSave;

		private EventReplayer _replayer;

		private Action<ReplayResult> _replayCallback;

		private UIInputRecorder _uiRecorder;

		private static bool _applicationQuitting;

		public static AutoTestManager Instance { get; private set; }

		public AutoTestState State { get; private set; }

		public float ReplaySpeed
		{
			get
			{
				return _replayer?.Speed ?? 1f;
			}
			set
			{
				if (_replayer != null)
				{
					_replayer.Speed = value;
				}
			}
		}

		public string CurrentTestCaseName { get; private set; }

		public bool RecordGameEvents { get; set; }

		public bool RecordClickSnapshots { get; set; }

		public bool PauseReplayOnRetryTimeout { get; set; }

		public int RecordedEventCount => _recorder?.EventCount ?? 0;

		public float RecordingElapsed => _recorder?.ElapsedTime ?? 0f;

		public float ReplayProgress => _replayer?.Progress ?? 0f;

		public float ReplayElapsed => _replayer?.Elapsed ?? 0f;

		public int ReplayPlayedEvents => _replayer?.PlayedEvents ?? 0;

		public int ReplayTotalEvents => _replayer?.TotalEvents ?? 0;

		public int ReplayLogErrorCount => _replayer?.LogErrorCount ?? 0;

		public ReplayState CurrentReplayState => _replayer?.State ?? ReplayState.Idle;

		public int ReplayPauseAtIndex => _replayer?.PauseAtIndex ?? (-1);

		public static event Action OnInstanceReady;

		private void Awake()
		{
			if (Instance != null && Instance != this)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			_uiRecorder = gameObject.AddComponent<UIInputRecorder>();
		}

		private void Start()
		{
			OnInstanceReady?.Invoke();
		}

		private void Update()
		{
			if (State == AutoTestState.Recording)
			{
				int num = _recorder?.EventCount ?? 0;
				bool flag = Time.realtimeSinceStartup - _lastAutoSaveTime > 30f;
				bool flag2 = num - _eventsAtLastAutoSave >= 50;
				if (flag | flag2)
				{
					AutoSave();
					_lastAutoSaveTime = Time.realtimeSinceStartup;
					_eventsAtLastAutoSave = num;
				}
			}
			else if (State == AutoTestState.Replaying)
			{
				_replayer?.Tick(Time.unscaledDeltaTime);
			}
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus && State == AutoTestState.Recording)
			{
				TriggerAutoSave();
			}
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus && State == AutoTestState.Recording)
			{
				TriggerAutoSave();
			}
		}

		private void OnLowMemory()
		{
			if (State == AutoTestState.Recording)
			{
				AutoTestLog.Warn("Low-memory warning received — forcing AutoSave.");
				TriggerAutoSave();
			}
		}

		private void TriggerAutoSave()
		{
			AutoSave();
			_lastAutoSaveTime = Time.realtimeSinceStartup;
			_eventsAtLastAutoSave = _recorder?.EventCount ?? _eventsAtLastAutoSave;
		}

		private void OnEnable()
		{
			Application.lowMemory += OnLowMemory;
		}

		private void OnDisable()
		{
			Application.lowMemory -= OnLowMemory;
		}

		private void OnApplicationQuit()
		{
			_applicationQuitting = true;
			if (State == AutoTestState.Recording)
			{
				StopRecording();
			}
			else if (State == AutoTestState.Replaying)
			{
				_replayer?.Stop();
			}
		}

		private void OnDestroy()
		{
			if (Instance == this)
			{
				if (State == AutoTestState.Recording)
				{
					StopRecording();
				}
				Instance = null;
			}
		}

		public void StartRecording(string testCaseName)
		{
			if (AutoTestAutoRunner.IsQueueRunning)
			{
				AutoTestLog.Warn("Cannot start recording while an AutoRun queue owns the session.");
				return;
			}
			if (State != AutoTestState.Idle)
			{
				AutoTestLog.Warn($"Cannot start recording: state is {State}");
				return;
			}
			if (string.IsNullOrWhiteSpace(testCaseName))
			{
				AutoTestLog.Error("Test case name cannot be empty.");
				return;
			}
			CurrentTestCaseName = SanitizeName(testCaseName);
			_recorder = new EventRecorder
			{
				RecordGameEvents = RecordGameEvents
			};
			_recorder.Begin();
			if (!_recorder.IsRecording)
			{
				AutoTestLog.Error("StartRecording: EventRecorder.Begin failed (hook not resolved). Recording aborted.");
				_recorder = null;
				CurrentTestCaseName = null;
				return;
			}
			_lastAutoSaveTime = Time.realtimeSinceStartup;
			_eventsAtLastAutoSave = 0;
			State = AutoTestState.Recording;
			if (_uiRecorder != null)
			{
				_uiRecorder.StartRecording(_recorder, _recorder.RecordingStartTime, CurrentTestCaseName);
			}
			AutoTestLog.Info("=== Recording '" + CurrentTestCaseName + "' ===");
		}

		public void StopRecording()
		{
			if (State != AutoTestState.Recording)
			{
				return;
			}
			if (_uiRecorder != null)
			{
				_uiRecorder.StopRecording();
			}
			TestCaseData testCaseData = _recorder.End();
			if (testCaseData != null && testCaseData.Events.Count > 0)
			{
				TestCaseStorage.Save(CurrentTestCaseName, testCaseData);
				AutoTestLog.Info($"=== Saved: '{CurrentTestCaseName}' ({testCaseData.Events.Count} events) ===");
				try
				{
					TestCaseStorage.Delete(CurrentTestCaseName + "_autosave");
				}
				catch
				{
				}
			}
			else
			{
				AutoTestLog.Warn("No events recorded.");
			}
			_recorder = null;
			State = AutoTestState.Idle;
			CurrentTestCaseName = null;
		}

		public void StartReplay(string testCaseName, Action<ReplayResult> onComplete = null, float speed = 1f, bool ownsLogArchive = true)
		{
			if (ownsLogArchive && AutoTestAutoRunner.IsQueueRunning)
			{
				AutoTestLog.Warn("Cannot start standalone replay while an AutoRun queue owns the session.");
				return;
			}
			if (State != AutoTestState.Idle)
			{
				AutoTestLog.Warn($"Cannot start replay: state is {State}");
				return;
			}
			TestCaseData testCaseData = TestCaseStorage.Load(testCaseName);
			if (testCaseData == null)
			{
				AutoTestLog.Error("Test case not found: " + testCaseName);
				return;
			}
			CurrentTestCaseName = testCaseName;
			_replayCallback = onComplete;
			_replayer = new EventReplayer();
			_replayer.OwnsLogArchive = ownsLogArchive;
			_replayer.Speed = speed;
			_replayer.SceneWaitTimeout = 30f;
			_replayer.PauseOnRetryTimeout = PauseReplayOnRetryTimeout;
			_replayer.OnComplete += OnReplayComplete;
			_replayer.Load(testCaseData);
			_replayer.Play();
			if (_replayer.State != ReplayState.Playing)
			{
				AutoTestLog.Error($"StartReplay: EventReplayer.Play failed (replayer state is {_replayer.State}). Replay aborted.");
				_replayer.OnComplete -= OnReplayComplete;
				_replayer = null;
				_replayCallback = null;
				CurrentTestCaseName = null;
			}
			else
			{
				State = AutoTestState.Replaying;
				AutoTestLog.Info($"=== Replay: '{testCaseName}' (speed: {speed}x) ===");
			}
		}

		public void StopReplay()
		{
			if (State == AutoTestState.Replaying)
			{
				_replayer?.Stop();
			}
		}

		public void PauseReplay()
		{
			_replayer?.Pause();
		}

		public void ResumeReplay()
		{
			_replayer?.Resume();
		}

		public void SetReplayPauseAtIndex(int index)
		{
			_replayer?.SetPauseAtIndex(index);
		}

		public void ClearReplayPauseAtIndex()
		{
			_replayer?.ClearPauseAtIndex();
		}

		public List<string> GetTestCaseList()
		{
			return TestCaseStorage.ListAll();
		}

		public bool DeleteTestCase(string name)
		{
			return TestCaseStorage.Delete(name);
		}

		public bool TestCaseExists(string name)
		{
			return TestCaseStorage.Exists(name);
		}

		public static AutoTestManager EnsureInstance()
		{
			if (_applicationQuitting)
			{
				return null;
			}
			if (Instance != null)
			{
				return Instance;
			}
			new GameObject("[AutoTestManager]").AddComponent<AutoTestManager>();
			return Instance;
		}

		public void RunDelayed(float delaySeconds, Action action)
		{
			if (action == null)
			{
				return;
			}
			if (delaySeconds <= 0f)
			{
				try
				{
					action();
					return;
				}
				catch (Exception arg)
				{
					AutoTestLog.Error($"RunDelayed action error: {arg}");
					return;
				}
			}
			StartCoroutine(DelayedRoutine(delaySeconds, action));
		}

		private IEnumerator DelayedRoutine(float delaySeconds, Action action)
		{
			yield return new WaitForSecondsRealtime(delaySeconds);
			try
			{
				action();
			}
			catch (Exception arg)
			{
				AutoTestLog.Error($"RunDelayed action error: {arg}");
			}
		}

		private void OnReplayComplete(ReplayResult result)
		{
			if (_replayer != null)
			{
				_replayer.OnComplete -= OnReplayComplete;
				_replayer = null;
			}
			State = AutoTestState.Idle;
			CurrentTestCaseName = null;
			Action<ReplayResult> replayCallback = _replayCallback;
			_replayCallback = null;
			try
			{
				replayCallback?.Invoke(result);
			}
			catch (Exception arg)
			{
				AutoTestLog.Error($"Replay callback error: {arg}");
			}
		}

		private void AutoSave()
		{
			if (_recorder == null || !_recorder.IsRecording)
			{
				return;
			}
			List<RecordedEvent> currentEvents = _recorder.GetCurrentEvents();
			if (currentEvents.Count == 0)
			{
				return;
			}
			TestCaseData testCaseData = new TestCaseData
			{
				Name = CurrentTestCaseName + "_autosave",
				CreatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
				DurationSeconds = _recorder.ElapsedTime,
				StartScene = _recorder.StartScene,
				TotalEvents = currentEvents.Count,
				Events = currentEvents
			};
			try
			{
				TestCaseStorage.Save(testCaseData.Name, testCaseData);
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("Auto-save failed: " + ex.Message);
			}
		}

		private static string SanitizeName(string name)
		{
			name = name.Trim();
			char[] invalidFileNameChars = Path.GetInvalidFileNameChars();
			foreach (char oldChar in invalidFileNameChars)
			{
				name = name.Replace(oldChar, '_');
			}
			if (name.Length > 100)
			{
				name = name.Substring(0, 100);
			}
			if (name.EndsWith("_autosave", StringComparison.Ordinal))
			{
				AutoTestLog.Warn("Test case name ends with reserved suffix '_autosave' — stripping to avoid collision with crash-recovery files.");
				name = name.Substring(0, name.Length - "_autosave".Length);
			}
			if (!string.IsNullOrEmpty(name))
			{
				return name;
			}
			return "unnamed_test";
		}
	}
}
