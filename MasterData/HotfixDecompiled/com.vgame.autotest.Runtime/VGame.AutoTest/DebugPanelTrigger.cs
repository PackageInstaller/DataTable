namespace VGame.AutoTest
{
	public class DebugPanelTrigger : MonoBehaviour
	{
		private bool _isVisible;

		private string _newRecordName = "";

		private List<string> _testCases = new List<string>();

		private Vector2 _scrollPos;

		private float _replaySpeed = 1f;

		private int _tapCount;

		private float _lastTapTime;

		private const float TAP_TIMEOUT = 0.5f;

		private const float TAP_AREA_SIZE = 100f;

		private List<string> _logHistory = new List<string>();

		private const int MAX_LOG_ENTRIES = 10;

		private Vector2 _logScrollPos;

		private GUIStyle _richLabelStyle;

		private void Start()
		{
			RefreshList();
		}

		private void Update()
		{
			if ((Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl)) && (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.T))
			{
				TogglePanel();
			}
			DetectTripleTap();
		}

		private void DetectTripleTap()
		{
			if (Input.touchCount != 1 || Input.GetTouch(0).phase != UnityEngine.TouchPhase.Began)
			{
				return;
			}
			Touch touch = Input.GetTouch(0);
			if (touch.position.x < 100f && touch.position.y > (float)Screen.height - 100f)
			{
				float realtimeSinceStartup = Time.realtimeSinceStartup;
				if (realtimeSinceStartup - _lastTapTime > 0.5f)
				{
					_tapCount = 0;
				}
				_tapCount++;
				_lastTapTime = realtimeSinceStartup;
				if (_tapCount >= 3)
				{
					TogglePanel();
					_tapCount = 0;
				}
			}
		}

		private void TogglePanel()
		{
			_isVisible = !_isVisible;
			if (_isVisible)
			{
				RefreshList();
			}
		}

		private void OnGUI()
		{
			if (!_isVisible)
			{
				return;
			}
			float num = Mathf.Min((float)Screen.width * 0.9f, 500f);
			float num2 = Mathf.Min((float)Screen.height * 0.85f, 700f);
			float x = ((float)Screen.width - num) / 2f;
			float y = ((float)Screen.height - num2) / 2f;
			Rect rect = new Rect(x, y, num, num2);
			GUI.Box(rect, "");
			GUI.Box(rect, "");
			GUILayout.BeginArea(rect);
			GUILayout.Space(10f);
			if (_richLabelStyle == null)
			{
				_richLabelStyle = new GUIStyle(GUI.skin.label)
				{
					richText = true
				};
			}
			GUILayout.BeginHorizontal();
			GUILayout.Label("<b><size=18> AUTO TEST</size></b>", _richLabelStyle);
			GUILayout.FlexibleSpace();
			if (GUILayout.Button("X", GUILayout.Width(30f), GUILayout.Height(30f)))
			{
				_isVisible = false;
			}
			GUILayout.EndHorizontal();
			GUILayout.Space(10f);
			AutoTestManager instance = AutoTestManager.Instance;
			if (instance == null)
			{
				GUILayout.Label("AutoTestManager not initialized.");
				if (GUILayout.Button("Initialize"))
				{
					AutoTestManager.EnsureInstance();
				}
				GUILayout.EndArea();
				return;
			}
			GUILayout.Label($"State: <b>{instance.State}</b>", _richLabelStyle);
			GUILayout.Space(5f);
			GUILayout.Label("<b>--- Recording ---</b>", _richLabelStyle);
			if (instance.State == AutoTestState.Recording)
			{
				GUILayout.Label("Recording: " + instance.CurrentTestCaseName);
				GUILayout.Label($"Events: {instance.RecordedEventCount} | Time: {instance.RecordingElapsed:F1}s");
				if (GUILayout.Button("STOP RECORDING", GUILayout.Height(40f)))
				{
					instance.StopRecording();
					RefreshList();
					AddLog("Recording saved.");
				}
			}
			else if (instance.State == AutoTestState.Idle)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label("Name:", GUILayout.Width(50f));
				_newRecordName = GUILayout.TextField(_newRecordName, GUILayout.Height(30f));
				GUILayout.EndHorizontal();
				GUI.enabled = !string.IsNullOrWhiteSpace(_newRecordName);
				if (GUILayout.Button("START RECORDING", GUILayout.Height(40f)))
				{
					instance.StartRecording(_newRecordName);
					AddLog("Recording '" + _newRecordName + "'...");
				}
				GUI.enabled = true;
			}
			GUILayout.Space(10f);
			GUILayout.Label("<b>--- Replay ---</b>", _richLabelStyle);
			if (instance.State == AutoTestState.Replaying)
			{
				GUILayout.Label("Replaying: " + instance.CurrentTestCaseName);
				GUILayout.Label($"Progress: {instance.ReplayProgress * 100f:F0}% | Events: {instance.ReplayPlayedEvents}/{instance.ReplayTotalEvents}");
				Rect rect2 = GUILayoutUtility.GetRect(0f, 20f, GUILayout.ExpandWidth(expand: true));
				GUI.Box(rect2, "");
				Rect position = rect2;
				position.width *= instance.ReplayProgress;
				GUI.DrawTexture(position, Texture2D.whiteTexture, ScaleMode.StretchToFill, alphaBlend: true, 0f, Color.green, 0f, 0f);
				GUILayout.BeginHorizontal();
				if (GUILayout.Button("PAUSE", GUILayout.Height(35f)))
				{
					instance.PauseReplay();
				}
				if (GUILayout.Button("RESUME", GUILayout.Height(35f)))
				{
					instance.ResumeReplay();
				}
				if (GUILayout.Button("STOP", GUILayout.Height(35f)))
				{
					instance.StopReplay();
				}
				GUILayout.EndHorizontal();
			}
			else if (instance.State == AutoTestState.Idle)
			{
				GUILayout.BeginHorizontal();
				GUILayout.Label("Speed:", GUILayout.Width(50f));
				if (GUILayout.Button("0.5x"))
				{
					_replaySpeed = 0.5f;
				}
				if (GUILayout.Button("1x"))
				{
					_replaySpeed = 1f;
				}
				if (GUILayout.Button("2x"))
				{
					_replaySpeed = 2f;
				}
				if (GUILayout.Button("4x"))
				{
					_replaySpeed = 4f;
				}
				GUILayout.Label($" ({_replaySpeed}x)", GUILayout.Width(50f));
				GUILayout.EndHorizontal();
			}
			GUILayout.Space(10f);
			GUILayout.Label($"<b>--- Test Cases ({_testCases.Count}) ---</b>", _richLabelStyle);
			_scrollPos = GUILayout.BeginScrollView(_scrollPos, GUILayout.Height(150f));
			foreach (string testCase in _testCases)
			{
				if (!testCase.EndsWith("_autosave"))
				{
					GUILayout.BeginHorizontal();
					GUILayout.Label(testCase, GUILayout.ExpandWidth(expand: true));
					GUI.enabled = instance.State == AutoTestState.Idle;
					if (GUILayout.Button("PLAY", GUILayout.Width(60f), GUILayout.Height(25f)))
					{
						instance.StartReplay(testCase, OnReplayDone, _replaySpeed);
						AddLog("Replaying '" + testCase + "'...");
					}
					GUI.enabled = true;
					GUILayout.EndHorizontal();
				}
			}
			GUILayout.EndScrollView();
			GUILayout.Space(10f);
			GUILayout.Label("<b>--- Log ---</b>", _richLabelStyle);
			_logScrollPos = GUILayout.BeginScrollView(_logScrollPos, GUILayout.Height(80f));
			foreach (string item in _logHistory)
			{
				GUILayout.Label(item, GUI.skin.label);
			}
			GUILayout.EndScrollView();
			GUILayout.EndArea();
		}

		private void RefreshList()
		{
			_testCases = TestCaseStorage.ListAll();
		}

		private void AddLog(string msg)
		{
			string text = DateTime.Now.ToString("HH:mm:ss");
			_logHistory.Add("[" + text + "] " + msg);
			if (_logHistory.Count > 10)
			{
				_logHistory.RemoveAt(0);
			}
		}

		private void OnReplayDone(ReplayResult result)
		{
			string arg = (result.Success ? "PASSED" : "FAILED");
			AddLog($"Replay {arg}: {result.PlayedEvents}/{result.TotalEvents} events");
			RefreshList();
		}
	}
}
