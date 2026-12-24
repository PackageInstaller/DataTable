namespace VGame.AutoTest
{
	public class EventRecorder
	{
		private List<RecordedEvent> _events = new List<RecordedEvent>(1024);

		private float _startTime;

		private string _startScene;

		private float _duration;

		private string _cachedSceneName;

		private float _lastAcceptedCaptureTime;

		private bool _hasAcceptedCaptureTime;

		private Action<Type, object, string> _captureDelegate;

		private bool _maxEventsCapWarned;

		public bool IsRecording { get; private set; }

		public int EventCount => _events.Count;

		public float ElapsedTime
		{
			get
			{
				if (!IsRecording)
				{
					return _duration;
				}
				return Time.realtimeSinceStartup - _startTime;
			}
		}

		public string StartScene => _startScene;

		public float RecordingStartTime => _startTime;

		public bool RecordGameEvents { get; set; }

		public EventRecorder()
		{
			_captureDelegate = OnEventCaptured;
		}

		public void Begin()
		{
			if (IsRecording)
			{
				AutoTestLog.Warn("Already recording.");
				return;
			}
			if (RecordGameEvents && !ResolveHook())
			{
				AutoTestLog.Error("Cannot start recording: AutoTestEventHook not found.");
				return;
			}
			_events.Clear();
			_startTime = Time.realtimeSinceStartup;
			_startScene = SceneManager.GetActiveScene().name;
			_cachedSceneName = _startScene;
			_duration = 0f;
			_lastAcceptedCaptureTime = 0f;
			_hasAcceptedCaptureTime = false;
			_maxEventsCapWarned = false;
			IsRecording = true;
			SceneManager.activeSceneChanged += OnSceneChanged;
			if (RecordGameEvents)
			{
				SubscribeToHook();
			}
			AutoTestLog.Info("Recording started in scene: " + _startScene + " (gameEvents=" + (RecordGameEvents ? "on" : "off, UGUI-only") + ")");
		}

		public TestCaseData End()
		{
			if (!IsRecording)
			{
				AutoTestLog.Warn("Not currently recording.");
				return null;
			}
			UnsubscribeFromHook();
			SceneManager.activeSceneChanged -= OnSceneChanged;
			IsRecording = false;
			_duration = Time.realtimeSinceStartup - _startTime;
			TestCaseData result = new TestCaseData
			{
				CreatedAt = DateTime.Now.ToString("yyyy-MM-ddTHH:mm:ss"),
				DurationSeconds = _duration,
				StartScene = _startScene,
				TotalEvents = _events.Count,
				Events = new List<RecordedEvent>(_events)
			};
			AutoTestLog.Info($"Recording stopped. {_events.Count} events over {_duration:F1}s.");
			return result;
		}

		private void OnSceneChanged(Scene prev, Scene next)
		{
			_cachedSceneName = next.name;
		}

		private void OnEventCaptured(Type eventType, object eventData, string channel)
		{
			if (!IsRecording || EventReplayer.IsInjecting)
			{
				return;
			}
			if (_events.Count >= 100000)
			{
				if (!_maxEventsCapWarned)
				{
					AutoTestLog.Warn($"Max events ({100000}) reached. Further events from this session will be silently dropped.");
					_maxEventsCapWarned = true;
				}
				return;
			}
			string name = eventType.Name;
			if (EventFilter.ShouldRecord(name))
			{
				Dictionary<string, object> payload;
				try
				{
					payload = EventPayloadSerializer.Serialize(eventType, eventData);
				}
				catch (Exception ex)
				{
					AutoTestLog.Warn("Serialize failed for " + name + ": " + ex.Message);
					return;
				}
				AppendCapturedEvent(new RecordedEvent
				{
					SceneName = _cachedSceneName,
					Channel = channel,
					EventType = name,
					Payload = payload
				}, Time.realtimeSinceStartup - _startTime);
			}
		}

		public List<RecordedEvent> GetCurrentEvents()
		{
			return new List<RecordedEvent>(_events);
		}

		public void AppendEvent(RecordedEvent evt)
		{
			if (IsRecording && evt != null)
			{
				AppendCapturedEvent(evt, evt.Timestamp);
			}
		}

		private void AppendCapturedEvent(RecordedEvent evt, float rawCaptureTime)
		{
			if (!IsRecording || evt == null)
			{
				return;
			}
			if (_events.Count >= 100000)
			{
				if (!_maxEventsCapWarned)
				{
					AutoTestLog.Warn($"Max events ({100000}) reached. Further events from this session will be silently dropped.");
					_maxEventsCapWarned = true;
				}
				return;
			}
			if (rawCaptureTime < 0f)
			{
				rawCaptureTime = 0f;
			}
			float value = (_hasAcceptedCaptureTime ? Mathf.Max(0f, rawCaptureTime - _lastAcceptedCaptureTime) : 0f);
			evt.Index = _events.Count;
			evt.Timestamp = 0f;
			evt.Delay = value;
			_events.Add(evt);
			if (!_hasAcceptedCaptureTime || rawCaptureTime > _lastAcceptedCaptureTime)
			{
				_lastAcceptedCaptureTime = rawCaptureTime;
			}
			_hasAcceptedCaptureTime = true;
		}

		private static bool ResolveHook()
		{
			if (AutoTestEventTap.IsAvailable)
			{
				return true;
			}
			AutoTestLog.Error("Type 'AutoTestEventHook' not found.");
			return false;
		}

		private void SubscribeToHook()
		{
			AutoTestEventTap.Acquire(this);
			AutoTestEventTap.OnEventDetailed += _captureDelegate;
		}

		private void UnsubscribeFromHook()
		{
			AutoTestEventTap.OnEventDetailed -= _captureDelegate;
			AutoTestEventTap.Release(this);
		}
	}
}
