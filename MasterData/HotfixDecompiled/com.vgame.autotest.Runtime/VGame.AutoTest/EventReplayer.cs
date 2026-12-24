namespace VGame.AutoTest
{
	public class EventReplayer : IReplayDriver
	{
		private float _speed = 1f;

		public float SceneWaitTimeout = 30f;

		public float RetryInterval = 2f;

		public float RetryMaxDuration = 10f;

		public float PeekAheadDelay = 5f;

		public bool PauseOnRetryTimeout;

		public bool OwnsLogArchive = true;

		private ReplayPolicySet _policySet;

		private ReplayPolicy _activePolicy;

		private int _activePolicyForIndex = -1;

		private static readonly ReplayPolicy s_noisePolicy = new ReplayPolicy
		{
			RetryMaxDuration = 2f,
			RetryInterval = 0.4f
		};

		private int _pauseAtIndex = -1;

		private List<RecordedEvent> _events;

		private TestCaseData _testCaseData;

		private float _elapsed;

		private float _totalDuration;

		private float _currentDelayElapsed;

		private readonly ReplayCursor _cursorState = new ReplayCursor();

		private int _playedCount;

		private int _skippedCount;

		private readonly HashSet<RecordedEvent> _countedPlayedEvents = new HashSet<RecordedEvent>();

		private readonly HashSet<RecordedEvent> _countedSkippedEvents = new HashSet<RecordedEvent>();

		private List<string> _errors = new List<string>();

		private List<string> _warnings = new List<string>();

		private int _logErrorCount;

		private readonly List<string> _logErrorSamples = new List<string>();

		private readonly HashSet<string> _logErrorSeen = new HashSet<string>();

		private Application.LogCallback _logHandler;

		private bool _logHooked;

		private string _waitingForScene;

		private float _sceneWaitStart;

		private readonly HashSet<string> _failedScenes = new HashSet<string>();

		private float _gameTime;

		private ReplayState _stateBeforePause;

		private float _retryNextAttemptTime;

		private float _retryStartTime;

		private int _retryAttemptCount;

		private bool _peekAttempted;

		private bool _strictBusinessRetry;

		private RecordedEvent _strictBusinessRetryEvent;

		private bool _strictBusinessEpisodeStarted;

		private bool _lastInjectionWasPermanentSkip;

		private float _retryLastHeartbeatTime;

		private const float RETRY_HEARTBEAT_INTERVAL_S = 5f;

		private const float SKIPPABLE_IF_PANEL_ABSENT_GRACE_S = 5f;

		private float _sceneWaitLastHeartbeatTime;

		private const int SEND_DRAIN_MAX = 50;

		private const int SEND_DRAIN_STABLE = 2;

		private const int SEND_DRAIN_VETO_STABLE = 6;

		private const float SEND_DRAIN_INTERVAL = 0.5f;

		private bool _sendDrainActive;

		private int _sendDrainDone;

		private float _sendDrainNextTime;

		private GameObject _sendButtonCached;

		private int _sendDrainResumeIdx = -1;

		private int _sendDrainLastFingerprint;

		private int _sendDrainStableCount;

		private int _sendDrainMinClicks;

		private const float VERIFY_WINDOW_S = 1.5f;

		private const float VERIFY_SETTLE_S = 0.1f;

		private bool _isVerifying;

		private RecordedEvent _verifyEvent;

		private int _verifyBaselineFingerprint;

		private float _verifyStartTime;

		private int _verifyRetryAttempt;

		private readonly ExpectVerifier _expectVerifier = new ExpectVerifier();

		private bool _verifyByExpect;

		private int _verifiedByExpectCount;

		private int _verifiedByFingerprintCount;

		private int _inconclusiveVerifyCount;

		private bool _uiLockWaitLogged;

		private bool _calibrated;

		private float _nextCalibrationSampleTime;

		private string _calibratedForScene;

		private float _calibrationDeadline;

		private const float CALIBRATION_TIMEOUT_S = 15f;

		private const int DIALOGUE_ADVANCE_MAX = 40;

		private int _dialogueAdvanceCount;

		private int _dialogueAdvanceForCursor = -1;

		private string _snapshotWaitPanel;

		private string _lastOpenedSnapshotPanel;

		private RecordedEvent _snapshotWaitEvent;

		private float _snapshotWaitStart;

		private int _snapshotSkipReclicks;

		private float _snapshotSkipNext;

		public static bool IsInjecting { get; private set; }

		public ReplayState State { get; private set; }

		public float Progress
		{
			get
			{
				if (!(_totalDuration > 0f))
				{
					return 0f;
				}
				return Mathf.Clamp01(_elapsed / _totalDuration);
			}
		}

		public float Elapsed => _elapsed;

		public int TotalEvents
		{
			get
			{
				if (_events == null)
				{
					return 0;
				}
				return _events.Count;
			}
		}

		public int PlayedEvents => _playedCount;

		public int SkippedEvents => _skippedCount;

		public int LogErrorCount => _logErrorCount;

		public float Speed
		{
			get
			{
				return _speed;
			}
			set
			{
				_speed = Mathf.Max(0.01f, value);
			}
		}

		private float EffectiveRetryInterval => CurrentPolicy()?.RetryInterval ?? RetryInterval;

		private float EffectiveRetryMaxDuration => CurrentPolicy()?.RetryMaxDuration ?? RetryMaxDuration;

		private float EffectivePeekAheadDelay => CurrentPolicy()?.PeekAheadDelay ?? PeekAheadDelay;

		private float EffectiveSceneWaitTimeout => CurrentPolicy()?.SceneWaitTimeout ?? SceneWaitTimeout;

		private float EffectiveVerifyWindow => CurrentPolicy()?.VerifyWindow ?? 1.5f;

		public int PauseAtIndex => _pauseAtIndex;

		private int _cursor => _cursorState.Index;

		private static string SEND_BUTTON_TEXT => AutoTestProjectHooks.ChatSendButtonText;

		private static string DIALOGUE_OPTION_MARKER => AutoTestProjectHooks.DialogueOptionMarker;

		private static string DIALOGUE_CONTINUE_NODE => AutoTestProjectHooks.DialogueContinueNode;

		float IReplayDriver.RetryWindowSeconds => EffectiveRetryMaxDuration;

		float IReplayDriver.PeekAheadSeconds => EffectivePeekAheadDelay;

		public event Action<ReplayResult> OnComplete;

		private ReplayPolicy CurrentPolicy()
		{
			int cursor = _cursor;
			if (_activePolicyForIndex == cursor)
			{
				return _activePolicy;
			}
			RecordedEvent evt = ((_events != null && cursor >= 0 && cursor < _events.Count) ? _events[cursor] : null);
			ReplayPolicy replayPolicy = (HasTag(evt, "likely-noise") ? s_noisePolicy : null);
			if (_policySet != null)
			{
				ReplayPolicy replayPolicy2 = _policySet.Resolve(evt);
				replayPolicy = ((replayPolicy == null) ? replayPolicy2 : replayPolicy.MergedWith(replayPolicy2));
			}
			_activePolicy = replayPolicy;
			_activePolicyForIndex = cursor;
			return _activePolicy;
		}

		private static bool HasTag(RecordedEvent evt, string tag)
		{
			List<string> list = evt?.Tags;
			if (list == null)
			{
				return false;
			}
			for (int i = 0; i < list.Count; i++)
			{
				if (string.Equals(list[i], tag, StringComparison.Ordinal))
				{
					return true;
				}
			}
			return false;
		}

		private static string GetTargetPath(RecordedEvent evt)
		{
			if (evt?.Payload == null || !evt.Payload.TryGetValue("target", out var value))
			{
				return null;
			}
			return value?.ToString();
		}

		private static bool IsCriticalDialogueChoice(RecordedEvent evt)
		{
			if (HasTag(evt, "critical-dialogue-choice"))
			{
				return true;
			}
			if (evt?.Payload == null)
			{
				return false;
			}
			if (evt.Payload.TryGetValue("target", out var value))
			{
				return AutoTestProjectHooks.IsDialogueChoicePath(value?.ToString());
			}
			return false;
		}

		private static bool RequiresBusinessEventVerification(RecordedEvent evt)
		{
			if (evt?.Expect != null)
			{
				return evt.Expect.HasEventObservation();
			}
			return false;
		}

		private void ArmStrictBusinessRetry(RecordedEvent evt)
		{
			if (RequiresBusinessEventVerification(evt) && (!_strictBusinessRetry || _strictBusinessRetryEvent != evt))
			{
				_strictBusinessRetry = true;
				_strictBusinessRetryEvent = evt;
				_strictBusinessEpisodeStarted = false;
			}
		}

		public void SetPauseAtIndex(int index)
		{
			_pauseAtIndex = index;
		}

		public void ClearPauseAtIndex()
		{
			_pauseAtIndex = -1;
		}

		public EventReplayer()
		{
			_cursorState.OnMoved += OnCursorMoved;
			_expectVerifier.GlobalUiFingerprint = ComputeSceneUIFingerprint;
		}

		private void OnCursorMoved(int from, int to, string why)
		{
			_dialogueAdvanceCount = 0;
			_dialogueAdvanceForCursor = to;
			_strictBusinessRetry = false;
			_strictBusinessRetryEvent = null;
			_strictBusinessEpisodeStarted = false;
			_verifyRetryAttempt = 0;
			_currentDelayElapsed = 0f;
			switch (why)
			{
			case "scene-wait-timeout":
			case "scene-cascade":
			{
				RecordedEvent current = _cursorState.Current;
				if (current != null && _failedScenes.Contains(current.SceneName))
				{
					_currentDelayElapsed = _cursorState.DelayAt(to);
				}
				break;
			}
			case "skip-to-live-dialogue":
			case "panel-already-gone":
			case "snapshot-next-screen-live":
			case "back-to-ready-click":
				_currentDelayElapsed = _cursorState.DelayAt(to);
				break;
			}
		}

		public void Load(TestCaseData data)
		{
			_testCaseData = data;
			_events = data.Events;
			_policySet = data.Policy;
			_activePolicy = null;
			_activePolicyForIndex = -1;
			State = ReplayState.Idle;
			_cursorState.Load(_events);
			_totalDuration = _cursorState.TotalScheduledDuration;
			_elapsed = 0f;
			_currentDelayElapsed = 0f;
			_gameTime = 0f;
			_playedCount = 0;
			_skippedCount = 0;
			_strictBusinessRetry = false;
			_strictBusinessRetryEvent = null;
			_strictBusinessEpisodeStarted = false;
			_countedPlayedEvents.Clear();
			_countedSkippedEvents.Clear();
			_errors.Clear();
			_warnings.Clear();
			_failedScenes.Clear();
			_logErrorCount = 0;
			_logErrorSamples.Clear();
			_logErrorSeen.Clear();
			_sendDrainActive = false;
			_sendDrainDone = 0;
			_sendDrainNextTime = 0f;
			_sendButtonCached = null;
			_sendDrainResumeIdx = -1;
			_sendDrainLastFingerprint = 0;
			_sendDrainStableCount = 0;
			_sendDrainMinClicks = 0;
			_isVerifying = false;
			_verifyEvent = null;
			_verifyBaselineFingerprint = 0;
			_verifyStartTime = 0f;
			_verifyRetryAttempt = 0;
			_verifyByExpect = false;
			_expectVerifier.Close();
			_verifiedByExpectCount = 0;
			_verifiedByFingerprintCount = 0;
			_inconclusiveVerifyCount = 0;
			_dialogueAdvanceCount = 0;
			_dialogueAdvanceForCursor = -1;
			_calibrated = false;
			_nextCalibrationSampleTime = 0f;
			_calibratedForScene = null;
			_calibrationDeadline = 15f;
			_waitingForScene = null;
			_sceneWaitStart = 0f;
			_sceneWaitLastHeartbeatTime = 0f;
			_stateBeforePause = ReplayState.Idle;
		}

		public void Play()
		{
			if (_events == null || _events.Count == 0)
			{
				AutoTestLog.Error("No events loaded for replay.");
				return;
			}
			UIInputReplayer.ResetSessionState();
			EventInjector.ResetSessionState();
			UiFingerprint.ResetSession();
			_calibrated = false;
			_nextCalibrationSampleTime = 0f;
			_calibratedForScene = null;
			_calibrationDeadline = _gameTime + 15f;
			VerifyEventSystemPresent();
			EventTypeRegistry.Initialize();
			HookLogMonitor();
			if (OwnsLogArchive)
			{
				AutoTestLog.Begin(_testCaseData?.Name);
			}
			if (_cursorState.FormatMixed)
			{
				AutoTestLog.Error("Replay timing format is mixed: some events contain dt and some contain only legacy t. Missing dt entries will be replayed with zero delay; re-record or fully migrate this case.");
			}
			AutoTestProjectHooks.TryEnableHostUiLock();
			_uiLockWaitLogged = false;
			AutoTestProjectHooks.TryEnableHostChatDrainSignal();
			RegisterBuiltinStrategies();
			State = ReplayState.Playing;
			AutoTestLog.Info($"Replay started: '{_testCaseData.Name}' ({_events.Count} events, {_totalDuration:F1}s)");
		}

		private void VerifyEventSystemPresent()
		{
			EventSystem current = EventSystem.current;
			if (current != null && current.isActiveAndEnabled)
			{
				return;
			}
			EventSystem[] array = UnityEngine.Object.FindObjectsOfType<EventSystem>(includeInactive: false);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null && array[i].isActiveAndEnabled)
				{
					return;
				}
			}
			AutoTestLog.Warn("No active UnityEngine.EventSystems.EventSystem found in the scene. UGUI pointer / keyboard events will fail to dispatch. Add an EventSystem to the startup scene before triggering replay.");
		}

		public void Tick(float deltaTime)
		{
			if (State != ReplayState.Playing && State != ReplayState.WaitingForScene && State != ReplayState.Retrying)
			{
				return;
			}
			if (_pauseAtIndex >= 0 && _cursor > _pauseAtIndex)
			{
				int pauseAtIndex = _pauseAtIndex;
				_pauseAtIndex = -1;
				Pause();
				AutoTestLog.Info($"Pause-at-index {pauseAtIndex} reached (cursor now {_cursor}) — auto-pausing replay.");
				if (OwnsLogArchive)
				{
					AutoTestLog.End($"paused at requested index {pauseAtIndex}");
				}
				else
				{
					AutoTestLog.Flush();
				}
				return;
			}
			_gameTime += deltaTime;
			if (!string.IsNullOrEmpty(_snapshotWaitPanel))
			{
				HandleSnapshotPanelWait();
				return;
			}
			if (State == ReplayState.WaitingForScene)
			{
				HandleSceneWait();
				return;
			}
			if (State == ReplayState.Retrying)
			{
				HandleRetry();
				return;
			}
			string name = SceneManager.GetActiveScene().name;
			if (_calibrated && name != _calibratedForScene)
			{
				_calibrated = false;
				_nextCalibrationSampleTime = _gameTime;
				_calibrationDeadline = _gameTime + 15f;
				UiFingerprint.RecalibrateForNewScene();
				AutoTestLog.Info("Scene changed to '" + name + "' — recalibrating UI fingerprint text sensitivity.");
			}
			if (!_calibrated)
			{
				if (_gameTime >= _nextCalibrationSampleTime)
				{
					_nextCalibrationSampleTime = _gameTime + 0.35f;
					if (UiFingerprint.ProbeVolatility())
					{
						_calibrated = true;
						_calibratedForScene = name;
						AutoTestLog.Info($"UI fingerprint calibrated: {UiFingerprint.VolatileNameCount} " + "self-updating label(s) excluded; text changes now count as evidence.");
					}
				}
				if (!_calibrated && _gameTime >= _calibrationDeadline)
				{
					_calibrated = true;
					_calibratedForScene = name;
					AutoTestLog.Warn("UI fingerprint calibration did not complete in time (UI root not found?) — continuing with a structure-only fingerprint, which cannot detect text-only changes.");
				}
				if (!_calibrated)
				{
					return;
				}
			}
			if (_isVerifying)
			{
				HandleVerify();
				return;
			}
			if (_sendDrainActive)
			{
				HandleSendDrain();
				return;
			}
			if (_cursor < _events.Count)
			{
				float num = _cursorState.DelayAt(_cursor);
				float b = Mathf.Max(0f, num - _currentDelayElapsed);
				float num2 = Mathf.Min(deltaTime * _speed, b);
				_currentDelayElapsed += num2;
				_elapsed += num2;
				if (num > 3f && _currentDelayElapsed >= 0.5f && ClickTargetsOpenPanel(_events[_cursor], _lastOpenedSnapshotPanel))
				{
					_currentDelayElapsed = num;
				}
				if (_currentDelayElapsed + 0.0001f < num)
				{
					return;
				}
			}
			while (_cursor < _events.Count)
			{
				RecordedEvent recordedEvent = _events[_cursor];
				if (_currentDelayElapsed + 0.0001f < _cursorState.DelayAt(_cursor))
				{
					break;
				}
				if (recordedEvent.IsUiWait)
				{
					NotePlayed(recordedEvent);
					AutoTestLog.Info($"ui_wait completed: {DescribeEvent(recordedEvent)} (waited {_cursorState.DelayAt(_cursor):F2}s)");
					_cursorState.AdvancePlayed("ui-wait");
					return;
				}
				string handledBy;
				switch (ReplayStrategyRegistry.Run(new ReplayContext(recordedEvent, _cursor, _gameTime, 0f, 0, ReplayPhase.BeforeInject), out handledBy))
				{
				case StrategyResult.HandledFail:
					AutoTestLog.Error("Strategy '" + handledBy + "' failed the replay at " + DescribeEvent(recordedEvent));
					Complete(success: false);
					return;
				case StrategyResult.HandledYieldFrame:
					return;
				case StrategyResult.HandledAdvance:
					continue;
				}
				if (!TryInjectAndVerify(recordedEvent))
				{
					EnterRetryState(recordedEvent);
				}
				return;
			}
			if (_cursor >= _events.Count)
			{
				Complete(success: true);
			}
		}

		private bool TryStartSendDrain(RecordedEvent evt)
		{
			if (evt?.Payload == null)
			{
				return false;
			}
			if (!evt.Payload.TryGetValue("action", out var value) || value?.ToString() != "ui_click")
			{
				return false;
			}
			if (!evt.Payload.TryGetValue("text", out var value2) || value2?.ToString() != SEND_BUTTON_TEXT)
			{
				string text = value2?.ToString();
				if (!string.IsNullOrEmpty(text) && text.Contains(SEND_BUTTON_TEXT))
				{
					AutoTestLog.Warn("Send-drain skipped: ui_click text '" + text + "' does not equal '" + SEND_BUTTON_TEXT + "' exactly. Check for whitespace / rich-text / localization differences in the recorded case.");
				}
				return false;
			}
			GameObject gameObject = null;
			string text2 = null;
			if (evt.Payload.TryGetValue("target", out var value3))
			{
				text2 = value3?.ToString();
				if (!string.IsNullOrEmpty(text2))
				{
					string expectedComps = ((!evt.Payload.TryGetValue("comps", out var value4)) ? null : value4?.ToString());
					gameObject = UIInputReplayer.ResolveUITargetForDrain(text2, evt.Payload, SEND_BUTTON_TEXT, expectedComps);
				}
			}
			if (gameObject == null)
			{
				AutoTestLog.Info("Send-drain deferred: send button not found at path '" + text2 + "' (chat panel likely not up yet). Will re-attempt on retry.");
				return false;
			}
			int i;
			for (i = _cursor; i < _events.Count; i++)
			{
				RecordedEvent recordedEvent = _events[i];
				if (recordedEvent?.Payload == null || !recordedEvent.Payload.TryGetValue("action", out var value5) || !(value5?.ToString() == "ui_click") || !recordedEvent.Payload.TryGetValue("text", out var value6) || !(value6?.ToString() == SEND_BUTTON_TEXT))
				{
					break;
				}
			}
			AutoTestLog.Warn($"Send-drain started: consecutive send run at idx {_cursor}-{i - 1} " + $"({i - _cursor} recorded sends). Clicking '{gameObject.name}' until chat state stops " + $"changing for {2} clicks (or {50} cap), then resuming from idx {i}.");
			_sendDrainActive = true;
			_sendDrainDone = 0;
			_sendDrainNextTime = _gameTime;
			_sendButtonCached = gameObject;
			_sendDrainResumeIdx = i;
			_sendDrainLastFingerprint = ComputeChatFingerprint(gameObject);
			_sendDrainStableCount = 0;
			_sendDrainMinClicks = Mathf.Max(1, i - _cursor);
			return true;
		}

		private static int ComputeChatFingerprint(GameObject sendButton)
		{
			if (sendButton == null)
			{
				return 0;
			}
			Transform root = sendButton.transform;
			Transform transform = sendButton.transform;
			while (transform != null)
			{
				if (transform.name == AutoTestProjectHooks.ChatGroupNode)
				{
					root = transform;
					break;
				}
				transform = transform.parent;
			}
			return UiFingerprint.HashSubtree(root, 17, includeText: false);
		}

		private bool TryAdvanceDialogueForOption(RecordedEvent evt)
		{
			if (evt?.Payload == null)
			{
				return false;
			}
			if (!evt.Payload.TryGetValue("action", out var value) || value?.ToString() != "ui_click")
			{
				return false;
			}
			if (!evt.Payload.TryGetValue("target", out var value2))
			{
				return false;
			}
			string text = value2?.ToString();
			bool flag = !string.IsNullOrEmpty(text) && text.IndexOf(DIALOGUE_OPTION_MARKER, StringComparison.Ordinal) >= 0;
			bool flag2 = HasTag(evt, "allow-dialogue-drain");
			if (!flag && !flag2)
			{
				return false;
			}
			Transform transform = null;
			Transform[] array = UnityEngine.Object.FindObjectsOfType<Transform>(includeInactive: true);
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null && array[i].name.StartsWith(AutoTestProjectHooks.DialoguePanelName, StringComparison.Ordinal))
				{
					transform = array[i];
					break;
				}
			}
			if (transform == null || !transform.gameObject.activeInHierarchy)
			{
				return false;
			}
			Transform transform2 = null;
			Transform[] componentsInChildren = transform.GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform3 in componentsInChildren)
			{
				if (transform3.name == "Options")
				{
					transform2 = transform3;
					break;
				}
			}
			if (transform2 != null && transform2.childCount > 0)
			{
				return false;
			}
			if (_dialogueAdvanceForCursor != _cursor)
			{
				_dialogueAdvanceForCursor = _cursor;
				_dialogueAdvanceCount = 0;
			}
			if (flag && _dialogueAdvanceCount >= 40)
			{
				AutoTestLog.Warn($"Dialogue-advance cap ({40}) reached for '{text}' " + $"at idx {_cursor} but options never appeared — falling back to normal retry/skip.");
				return false;
			}
			Transform transform4 = null;
			componentsInChildren = transform.GetComponentsInChildren<Transform>(includeInactive: true);
			foreach (Transform transform5 in componentsInChildren)
			{
				if (transform5.name == DIALOGUE_CONTINUE_NODE && transform5.gameObject.activeInHierarchy)
				{
					transform4 = transform5;
					break;
				}
			}
			if (transform4 == null)
			{
				return false;
			}
			IsInjecting = true;
			bool flag3;
			try
			{
				flag3 = UIInputReplayer.ClickResolvedTarget(transform4.gameObject);
			}
			finally
			{
				IsInjecting = false;
			}
			_dialogueAdvanceCount++;
			string text2 = (flag ? ("choice options not up yet for '" + text + "'") : ("'" + text + "' is blocked behind an unrecorded dialogue stretch"));
			AutoTestLog.Info($"Dialogue-advance {_dialogueAdvanceCount}/{40} at idx {_cursor}: {text2}, " + $"clicked '{DIALOGUE_CONTINUE_NODE}' (handled={flag3}) to push dialogue forward.");
			return true;
		}

		private void HandleSendDrain()
		{
			if (_gameTime < _sendDrainNextTime)
			{
				return;
			}
			bool flag = _sendButtonCached != null && _sendButtonCached.activeInHierarchy;
			bool flag2 = _sendDrainDone >= _sendDrainMinClicks && _sendDrainStableCount >= 2;
			bool flag3 = false;
			if (flag2 && _sendDrainStableCount < 6 && AutoTestProjectHooks.GetChatDrainEndSignal() == false)
			{
				flag3 = true;
				flag2 = false;
			}
			if (flag && !flag2 && _sendDrainDone < 50)
			{
				bool flag4 = UIInputReplayer.ClickResolvedTarget(_sendButtonCached);
				_sendDrainDone++;
				_sendDrainNextTime = _gameTime + 0.5f;
				int num = ComputeChatFingerprint(_sendButtonCached);
				if (num == _sendDrainLastFingerprint)
				{
					_sendDrainStableCount++;
				}
				else
				{
					_sendDrainStableCount = 0;
				}
				_sendDrainLastFingerprint = num;
				AutoTestLog.Info($"Send-drain click at idx {_cursor}: {_sendDrainDone}/{_sendDrainMinClicks}min " + $"(handled={flag4}, stable={_sendDrainStableCount}/{2}" + (flag3 ? ", business state says not finished — ignoring stable fingerprint" : "") + ").");
				return;
			}
			string arg;
			if (flag)
			{
				arg = ((!flag2) ? $"reached cap {50}" : $"chat state unchanged for {2} clicks after {_sendDrainDone} sends (chat ended)");
			}
			else
			{
				arg = "send button inactive";
			}
			int sendDrainResumeIdx = _sendDrainResumeIdx;
			_sendDrainActive = false;
			_sendButtonCached = null;
			_sendDrainResumeIdx = -1;
			if (sendDrainResumeIdx >= 0 && sendDrainResumeIdx < _events.Count)
			{
				for (int i = _cursor; i < sendDrainResumeIdx; i++)
				{
					NotePlayed(_events[i]);
				}
				_cursorState.JumpTo(sendDrainResumeIdx, "send-drain-resume");
			}
			else if (sendDrainResumeIdx >= _events.Count)
			{
				_cursorState.JumpTo(_events.Count, "send-drain-tail");
			}
			AutoTestLog.Warn($"Send-drain complete after {_sendDrainDone} clicks ({arg}) — resuming from idx {_cursor}.");
			State = ReplayState.Playing;
		}

		private void EnterRetryState(RecordedEvent evt)
		{
			bool flag = _strictBusinessRetry && _strictBusinessEpisodeStarted && _strictBusinessRetryEvent == evt;
			State = ReplayState.Retrying;
			if (!flag)
			{
				_retryStartTime = _gameTime;
				_retryAttemptCount = 1;
				_peekAttempted = false;
				if (_strictBusinessRetry && _strictBusinessRetryEvent == evt)
				{
					_strictBusinessEpisodeStarted = true;
				}
			}
			_retryNextAttemptTime = _gameTime + EffectiveRetryInterval;
			_retryLastHeartbeatTime = _gameTime;
			AutoTestLog.Warn($"Event failed, retrying every {EffectiveRetryInterval}s: {DescribeEvent(evt)}" + (flag ? " (preserving business-event retry budget)" : ""));
		}

		private void HandleRetry()
		{
			RecordedEvent current = _cursorState.Current;
			if (_strictBusinessRetry && _strictBusinessRetryEvent == current)
			{
				bool flag = HasTag(current, "skippable-if-panel-absent");
				if (flag && _gameTime - _retryStartTime >= 5f && !UIInputReplayer.IsTopLevelPanelReady(GetTargetPath(current)) && !AutoTestProjectHooks.IsDialoguePanelActive())
				{
					SkipStrictBusinessEventAsAbsentBranch(current, "grace period elapsed");
					return;
				}
				if (EffectiveRetryMaxDuration > 0f && _gameTime - _retryStartTime >= EffectiveRetryMaxDuration)
				{
					if (flag && !UIInputReplayer.IsTopLevelPanelReady(GetTargetPath(current)))
					{
						SkipStrictBusinessEventAsAbsentBranch(current, "retry budget exhausted");
					}
					else
					{
						if (TryResumeAfterGonePanel(current))
						{
							return;
						}
						if (ReplayClickBaseline.InactiveRecordedPanel(current) != null)
						{
							AutoTestLog.Warn("Recorded panel closed without the expected events; continuing: " + DescribeEvent(current));
							_strictBusinessRetry = false;
							_strictBusinessRetryEvent = null;
							_strictBusinessEpisodeStarted = false;
							NotePlayed(current);
							_cursorState.AdvancePlayed("panel-closed");
							State = ReplayState.Playing;
						}
						else
						{
							string text = $"Business-event expectation retry budget exhausted after {_gameTime - _retryStartTime:F1}s: {DescribeEvent(current)}";
							if (_errors.Count < 100)
							{
								_errors.Add(text);
							}
							AutoTestLog.Error(text);
							Complete(success: false);
						}
					}
					return;
				}
			}
			if (_gameTime - _retryLastHeartbeatTime >= 5f)
			{
				_retryLastHeartbeatTime = _gameTime;
				float num = _gameTime - _retryStartTime;
				AutoTestLog.Info($"Retrying ({_retryAttemptCount} attempts, " + $"{num:F0}s/{EffectiveRetryMaxDuration:F0}s): {DescribeEvent(_events[_cursor])}");
			}
			if (_gameTime < _retryNextAttemptTime)
			{
				return;
			}
			RecordedEvent evt = _events[_cursor];
			string handledBy;
			switch (ReplayStrategyRegistry.Run(new ReplayContext(evt, _cursor, _gameTime, _gameTime - _retryStartTime, _retryAttemptCount, ReplayPhase.OnMiss), out handledBy))
			{
			case StrategyResult.HandledFail:
				AutoTestLog.Error("Strategy '" + handledBy + "' failed the replay at " + DescribeEvent(evt));
				Complete(success: false);
				return;
			case StrategyResult.HandledYieldFrame:
			case StrategyResult.HandledAdvance:
				return;
			}
			_retryAttemptCount++;
			if (TryInjectAndVerify(evt))
			{
				State = ReplayState.Playing;
				AutoTestLog.Info($"Event injected after {_retryAttemptCount} attempts" + (_isVerifying ? " (verifying expected effect)" : "") + ": " + DescribeEvent(evt));
			}
			else
			{
				_retryNextAttemptTime = _gameTime + EffectiveRetryInterval;
			}
		}

		private static bool IsSameScene(string expected, string current)
		{
			if (string.Equals(expected, current, StringComparison.Ordinal))
			{
				return true;
			}
			if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(current))
			{
				return false;
			}
			if (!(expected == "Index") || !(current == "IndexBuild"))
			{
				if (expected == "IndexBuild")
				{
					return current == "Index";
				}
				return false;
			}
			return true;
		}

		bool IReplayDriver.NeedsScene(RecordedEvent evt, out bool alreadyFailed)
		{
			alreadyFailed = false;
			if (evt == null || string.IsNullOrEmpty(evt.SceneName))
			{
				return false;
			}
			if (IsSameScene(evt.SceneName, SceneManager.GetActiveScene().name))
			{
				return false;
			}
			alreadyFailed = _failedScenes.Contains(evt.SceneName);
			return true;
		}

		void IReplayDriver.BeginSceneWait(RecordedEvent evt)
		{
			_waitingForScene = evt.SceneName;
			_sceneWaitStart = _gameTime;
			_sceneWaitLastHeartbeatTime = _gameTime;
			State = ReplayState.WaitingForScene;
		}

		private bool TryResumeAfterGonePanel(RecordedEvent evt)
		{
			if (ReplayClickBaseline.InactiveRecordedPanel(evt) == null)
			{
				return false;
			}
			int num = _events.IndexOf(evt);
			if (num < 0)
			{
				return false;
			}
			int num2 = 0;
			for (int i = num + 1; i < _events.Count; i++)
			{
				if (num2 >= 24)
				{
					break;
				}
				RecordedEvent recordedEvent = _events[i];
				if (recordedEvent?.Payload != null && recordedEvent.Payload.TryGetValue("action", out var value) && !(value?.ToString() != "ui_click"))
				{
					num2++;
					string text = ReplayClickBaseline.TargetPanel(recordedEvent);
					if (!string.IsNullOrEmpty(text) && text.IndexOf("Dialogue", StringComparison.Ordinal) < 0 && text.IndexOf("CommonSkip", StringComparison.Ordinal) < 0 && !ReplayClickBaseline.IsChromePanel(text) && ReplayClickBaseline.IsRecordedClickReady(recordedEvent))
					{
						_strictBusinessRetry = false;
						_strictBusinessRetryEvent = null;
						_strictBusinessEpisodeStarted = false;
						NotePlayed(evt);
						_cursorState.JumpTo(i, "panel-already-gone");
						State = ReplayState.Playing;
						AutoTestLog.Warn("Recorded panel is gone. Resuming at " + DescribeEvent(recordedEvent));
						return true;
					}
				}
			}
			return false;
		}

		private void SkipStrictBusinessEventAsAbsentBranch(RecordedEvent evt, string trigger)
		{
			string text = "Business-event expectation target's top-level panel never appeared " + $"this run ({trigger}, {_gameTime - _retryStartTime:F1}s elapsed) — treating as a " + "skipped branch (tag 'skippable-if-panel-absent'): " + DescribeEvent(evt);
			AutoTestLog.Warn(text);
			if (_warnings.Count < 100)
			{
				_warnings.Add(text);
			}
			NoteSkipped(evt);
			_strictBusinessRetry = false;
			_strictBusinessRetryEvent = null;
			_strictBusinessEpisodeStarted = false;
			_cursorState.AdvanceSkipped("skippable-if-panel-absent");
			State = ReplayState.Playing;
		}

		void IReplayDriver.SkipCurrentEvent(string reason, string warning)
		{
			RecordedEvent current = _cursorState.Current;
			if (RequiresBusinessEventVerification(current))
			{
				string text = "Business-event expectation skipped via '" + reason + "': " + DescribeEvent(current);
				if (_errors.Count < 100)
				{
					_errors.Add(text);
				}
				AutoTestLog.Error(text);
				Complete(success: false);
			}
			else
			{
				NoteSkipped(current);
				if (!string.IsNullOrEmpty(warning) && _warnings.Count < 100)
				{
					_warnings.Add(warning);
				}
				_cursorState.AdvanceSkipped(reason);
			}
		}

		void IReplayDriver.ResumePlaying()
		{
			if (State != ReplayState.Completed && State != ReplayState.Failed)
			{
				State = ReplayState.Playing;
			}
		}

		void IReplayDriver.DeferNextAttempt()
		{
			_retryNextAttemptTime = _gameTime + EffectiveRetryInterval;
		}

		bool IReplayDriver.TryStartChatDrain(RecordedEvent evt)
		{
			return TryStartSendDrain(evt);
		}

		bool IReplayDriver.TryNudgeDialogue(RecordedEvent evt)
		{
			return TryAdvanceDialogueForOption(evt);
		}

		bool IReplayDriver.CanProbeAhead()
		{
			RecordedEvent current = _cursorState.Current;
			RecordedEvent recordedEvent = _cursorState.Peek(1);
			if (!_peekAttempted && recordedEvent != null && !recordedEvent.IsUiWait && !RequiresBusinessEventVerification(current))
			{
				return !RequiresBusinessEventVerification(recordedEvent);
			}
			return false;
		}

		bool IReplayDriver.TryProbeAhead()
		{
			_peekAttempted = true;
			RecordedEvent current = _cursorState.Current;
			RecordedEvent recordedEvent = _cursorState.Peek(1);
			if (recordedEvent == null || recordedEvent.IsUiWait || RequiresBusinessEventVerification(current) || RequiresBusinessEventVerification(recordedEvent))
			{
				AutoTestLog.Info("Peek-ahead suppressed: business-event expectation requires normal verification.");
				return false;
			}
			if (IsCriticalDialogueChoice(recordedEvent))
			{
				AutoTestLog.Info("Peek-ahead suppressed: next event is a critical dialogue choice: " + DescribeEvent(recordedEvent));
				return false;
			}
			if (!TryInjectAndVerify(recordedEvent, allowVerify: false, advanceCursor: false))
			{
				AutoTestLog.Info($"Peek-ahead: stuck {EffectivePeekAheadDelay:F0}s+ on {DescribeEvent(current)}, " + "next event (" + DescribeEvent(recordedEvent) + ") also failed to probe-inject, keeping the stuck event and continuing normal retry to timeout.");
				return false;
			}
			if (_lastInjectionWasPermanentSkip)
			{
				AutoTestLog.Warn("Peek-ahead: next event was permanently skipped during probe, not treated as success: " + DescribeEvent(recordedEvent));
				return false;
			}
			NoteSkipped(current);
			NotePlayed(recordedEvent);
			_retryAttemptCount = 0;
			AutoTestLog.Warn($"Peek-ahead: stuck {EffectivePeekAheadDelay:F0}s+ on " + DescribeEvent(current) + ", next event succeeded on probe, skipping stuck event and continuing from " + DescribeEvent(recordedEvent) + ".");
			_cursorState.AdvanceSkipped("peek-ahead-stuck-obsolete");
			_cursorState.AdvancePlayed("peek-ahead-probe-played");
			return true;
		}

		bool IReplayDriver.TryPauseForInspection(RecordedEvent evt)
		{
			return false;
		}

		bool IReplayDriver.IsUiInputLocked()
		{
			return AutoTestProjectHooks.IsUiInputLocked();
		}

		void IReplayDriver.NoteUiLockWait(RecordedEvent evt)
		{
			if (!_uiLockWaitLogged)
			{
				_uiLockWaitLogged = true;
				AutoTestLog.Info("UI input is locked by the game (animation / transition), waiting before: " + DescribeEvent(evt));
			}
		}

		private void RegisterBuiltinStrategies()
		{
			ReplayStrategyRegistry.Register(new SceneGateStrategy(this));
			ReplayStrategyRegistry.Register(new SendDrainStrategy(this));
			ReplayStrategyRegistry.Register(new AnimationLockGateStrategy(this));
			ReplayStrategyRegistry.Register(new DialogueAdvanceStrategy(this));
			ReplayStrategyRegistry.Register(new PeekAheadStrategy(this));
			ReplayStrategyRegistry.Register(new RetryTimeoutStrategy(this));
		}

		internal static string Describe(RecordedEvent evt)
		{
			return DescribeEvent(evt);
		}

		private static string DescribeEvent(RecordedEvent evt)
		{
			if (evt.Channel == "UGUI" && evt.Payload != null)
			{
				evt.Payload.TryGetValue("target", out var value);
				evt.Payload.TryGetValue("action", out var value2);
				return $"idx {evt.Index}: {value2}@{value}";
			}
			return $"idx {evt.Index}: {evt.Channel}:{evt.EventType}";
		}

		public void Pause()
		{
			if (State == ReplayState.Playing || State == ReplayState.Retrying || State == ReplayState.WaitingForScene)
			{
				_stateBeforePause = State;
				State = ReplayState.Paused;
			}
		}

		public void Resume()
		{
			if (State == ReplayState.Paused)
			{
				State = ((_stateBeforePause == ReplayState.Idle) ? ReplayState.Playing : _stateBeforePause);
				_stateBeforePause = ReplayState.Idle;
				if (OwnsLogArchive && !AutoTestLog.IsActive)
				{
					AutoTestLog.Begin(_testCaseData?.Name);
				}
			}
		}

		public void Stop()
		{
			Complete(success: false);
		}

		private static bool IsVerifiableClick(RecordedEvent evt)
		{
			if (evt == null || evt.Channel != "UGUI" || evt.Payload == null)
			{
				return false;
			}
			if (evt.Payload.TryGetValue("action", out var value))
			{
				return value?.ToString() == "ui_click";
			}
			return false;
		}

		private bool TryInjectAndVerify(RecordedEvent evt, bool allowVerify = true, bool advanceCursor = true)
		{
			if (IsVerifiableClick(evt) && AutoTestProjectHooks.IsUiInputLocked())
			{
				if (!_uiLockWaitLogged)
				{
					_uiLockWaitLogged = true;
					AutoTestLog.Info("UI input is locked by the game (animation / transition) — waiting before: " + DescribeEvent(evt));
				}
				return false;
			}
			_uiLockWaitLogged = false;
			bool flag = allowVerify && IsVerifiableClick(evt);
			bool flag2 = flag && evt.Expect != null && evt.Expect.HasObservations;
			int verifyBaselineFingerprint = ((flag && !flag2) ? ComputeSceneUIFingerprint() : 0);
			bool flag3 = false;
			if (flag2)
			{
				_expectVerifier.WindowOverride = CurrentPolicy()?.VerifyWindow;
				flag3 = _expectVerifier.PrepareAttempt(evt);
				if (!flag3)
				{
					ArmStrictBusinessRetry(evt);
					AutoTestLog.Warn("Expectation prepare failed (" + (_expectVerifier.LastReason ?? "unknown") + "): " + DescribeEvent(evt));
					return false;
				}
			}
			if (!TryInjectEvent(evt, advanceCursor))
			{
				ArmStrictBusinessRetry(evt);
				if (flag3)
				{
					_expectVerifier.AbortAttempt();
				}
				return false;
			}
			if (!flag)
			{
				if (advanceCursor)
				{
					_cursorState.AdvancePlayed("played");
					_verifyRetryAttempt = 0;
					AutoTestLog.Info("Event played: " + DescribeEvent(evt));
				}
				return true;
			}
			_isVerifying = true;
			_verifyEvent = evt;
			_verifyBaselineFingerprint = verifyBaselineFingerprint;
			_verifyStartTime = _gameTime;
			_verifyByExpect = flag2;
			if (flag2)
			{
				_expectVerifier.CommitAttempt(_gameTime);
			}
			return true;
		}

		private static bool ClickTargetsOpenPanel(RecordedEvent evt, string openedPanel)
		{
			if (string.IsNullOrEmpty(openedPanel) || evt?.Payload == null)
			{
				return false;
			}
			if (!evt.Payload.TryGetValue("action", out var value))
			{
				return false;
			}
			string text = value?.ToString();
			if (text != "ui_click" && text != "ui_pointer_down")
			{
				return false;
			}
			string text2 = ReplayClickBaseline.TargetPanel(evt);
			if (text2 != openedPanel || ReplayClickBaseline.IsChromePanel(text2))
			{
				return false;
			}
			if (!ReplayClickBaseline.IsLivePanelActive(text2))
			{
				return false;
			}
			return ReplayClickBaseline.IsRecordedClickReady(evt);
		}

		private void HandleSnapshotPanelWait()
		{
			if (ReplayClickBaseline.IsLivePanelActive(_snapshotWaitPanel))
			{
				RecordedEvent snapshotWaitEvent = _snapshotWaitEvent;
				_lastOpenedSnapshotPanel = _snapshotWaitPanel;
				_snapshotWaitPanel = null;
				_snapshotWaitEvent = null;
				NotePlayed(snapshotWaitEvent);
				_cursorState.AdvancePlayed("snapshot-panel-open");
				State = ReplayState.Playing;
				AutoTestLog.Info("Snapshot panel opened, continuing: " + DescribeEvent(snapshotWaitEvent));
			}
			else if (!TryResumeAtReadyDialogue() && !HoldingSkipForDialogue() && !TryReclickVisibleSkip() && !TryResumeAtLaterVisibleClick())
			{
				string text = ReplayClickBaseline.LiveNewSnapshotPanel(_snapshotWaitEvent);
				if (!string.IsNullOrEmpty(text))
				{
					RecordedEvent snapshotWaitEvent2 = _snapshotWaitEvent;
					string snapshotWaitPanel = _snapshotWaitPanel;
					_snapshotWaitPanel = null;
					_snapshotWaitEvent = null;
					NotePlayed(snapshotWaitEvent2);
					_cursorState.AdvancePlayed("snapshot-panel-skipped-ahead");
					State = ReplayState.Playing;
					AutoTestLog.Info("Snapshot skipped to '" + text + "' ('" + snapshotWaitPanel + "' did not open), continuing: " + DescribeEvent(snapshotWaitEvent2));
				}
				else if (!TryResumeAtNextRecordedScreen() && !(_gameTime - _snapshotWaitStart < 45f))
				{
					string snapshotWaitPanel2 = _snapshotWaitPanel;
					RecordedEvent snapshotWaitEvent3 = _snapshotWaitEvent;
					_snapshotWaitPanel = null;
					_snapshotWaitEvent = null;
					AutoTestLog.Error("Snapshot panel '" + snapshotWaitPanel2 + "' did not open within " + 45f.ToString("F0") + "s: " + DescribeEvent(snapshotWaitEvent3));
					Complete(success: false);
				}
			}
		}

		private bool TryResumeAtNextRecordedScreen()
		{
			if (_snapshotWaitEvent == null)
			{
				return false;
			}
			int num = _events.IndexOf(_snapshotWaitEvent);
			if (num < 0)
			{
				return false;
			}
			for (int i = num + 1; i < _events.Count; i++)
			{
				RecordedEvent recordedEvent = _events[i];
				if (recordedEvent?.Payload == null || !recordedEvent.Payload.TryGetValue("action", out var value))
				{
					continue;
				}
				string text = value?.ToString();
				if (!(text != "ui_click") || !(text != "ui_pointer_down"))
				{
					string text2 = ReplayClickBaseline.TargetPanel(recordedEvent);
					string text3 = ReplayClickBaseline.TargetPanel(_snapshotWaitEvent);
					if (string.IsNullOrEmpty(text2) || text2 == _snapshotWaitPanel || text2 == text3)
					{
						return false;
					}
					if (ReplayClickBaseline.IsChromePanel(text2))
					{
						return false;
					}
					if (text2.IndexOf("Dialogue", StringComparison.Ordinal) >= 0)
					{
						return false;
					}
					if (!ReplayClickBaseline.IsLivePanelActive(text2))
					{
						return false;
					}
					RecordedEvent snapshotWaitEvent = _snapshotWaitEvent;
					_snapshotWaitPanel = null;
					_snapshotWaitEvent = null;
					NotePlayed(snapshotWaitEvent);
					_cursorState.JumpTo(i, "snapshot-next-screen-live");
					State = ReplayState.Playing;
					AutoTestLog.Info("Next recorded screen '" + text2 + "' is already open. Resuming at " + DescribeEvent(recordedEvent));
					return true;
				}
			}
			return false;
		}

		private bool HoldingSkipForDialogue()
		{
			if (_snapshotWaitEvent?.Payload == null)
			{
				return false;
			}
			if (!_snapshotWaitEvent.Payload.TryGetValue("target", out var value))
			{
				return false;
			}
			if ((value?.ToString() ?? "").IndexOf("/SkipBtn", StringComparison.Ordinal) < 0)
			{
				return false;
			}
			return _gameTime - _snapshotWaitStart < 8f;
		}

		private bool TryResumeAtReadyDialogue()
		{
			if (_snapshotWaitEvent?.Payload == null)
			{
				return false;
			}
			if (!_snapshotWaitEvent.Payload.TryGetValue("target", out var value))
			{
				return false;
			}
			if ((value?.ToString() ?? "").IndexOf("/SkipBtn", StringComparison.Ordinal) < 0)
			{
				return false;
			}
			int num = _events.IndexOf(_snapshotWaitEvent);
			if (num < 0)
			{
				return false;
			}
			int num2 = 0;
			string text = (_snapshotWaitPanel ?? "").Replace(" (Clone)", "");
			for (int i = num + 1; i < _events.Count; i++)
			{
				if (num2 >= 8)
				{
					break;
				}
				RecordedEvent recordedEvent = _events[i];
				if (recordedEvent?.Payload == null || !recordedEvent.Payload.TryGetValue("action", out var value2))
				{
					continue;
				}
				string text2 = value2?.ToString();
				if (text2 != "ui_click" && text2 != "ui_pointer_down")
				{
					continue;
				}
				num2++;
				if (!recordedEvent.Payload.TryGetValue("target", out var value3))
				{
					continue;
				}
				string text3 = value3?.ToString() ?? "";
				string text4 = (ReplayClickBaseline.TargetPanel(recordedEvent) ?? "").Replace(" (Clone)", "");
				if (!string.IsNullOrEmpty(text) && text4 == text && text3.IndexOf("DialoguePanel", StringComparison.Ordinal) < 0)
				{
					if (ReplayClickBaseline.IsRecordedClickReady(recordedEvent))
					{
						RecordedEvent snapshotWaitEvent = _snapshotWaitEvent;
						_snapshotWaitPanel = null;
						_snapshotWaitEvent = null;
						NotePlayed(snapshotWaitEvent);
						_cursorState.JumpTo(i, "skip-to-live-dialogue");
						State = ReplayState.Playing;
						AutoTestLog.Info("Skip opened the recorded screen. Playing: " + DescribeEvent(recordedEvent));
						return true;
					}
					if (_gameTime - _snapshotWaitStart < 8f || _snapshotSkipReclicks <= 0)
					{
						return false;
					}
				}
				else
				{
					if (text3.IndexOf("DialoguePanel", StringComparison.Ordinal) < 0)
					{
						continue;
					}
					if (ReplayClickBaseline.IsRecordedClickReady(recordedEvent))
					{
						if (_gameTime - _snapshotWaitStart < 8f)
						{
							return false;
						}
						RecordedEvent snapshotWaitEvent2 = _snapshotWaitEvent;
						_snapshotWaitPanel = null;
						_snapshotWaitEvent = null;
						NotePlayed(snapshotWaitEvent2);
						_cursorState.JumpTo(i, "skip-to-live-dialogue");
						State = ReplayState.Playing;
						AutoTestLog.Info("Skip confirm is not up. Playing the dialogue click that is on screen: " + DescribeEvent(recordedEvent));
						return true;
					}
					if (_gameTime - _snapshotWaitStart < 8f)
					{
						return false;
					}
				}
			}
			return false;
		}

		private bool TryReclickVisibleSkip()
		{
			if (_snapshotSkipReclicks >= 5 || _gameTime < _snapshotSkipNext)
			{
				return false;
			}
			if (_snapshotWaitEvent?.Payload == null)
			{
				return false;
			}
			if (!_snapshotWaitEvent.Payload.TryGetValue("target", out var value))
			{
				return false;
			}
			if ((value?.ToString() ?? "").IndexOf("/SkipBtn", StringComparison.Ordinal) < 0)
			{
				return false;
			}
			Transform transform = null;
			Transform[] array = UnityEngine.Object.FindObjectsOfType<Transform>(includeInactive: false);
			foreach (Transform transform2 in array)
			{
				if (transform2 != null && transform2.name == "SkipBtn" && transform2.gameObject.activeInHierarchy)
				{
					transform = transform2;
					break;
				}
			}
			if (transform == null)
			{
				return false;
			}
			_snapshotSkipReclicks++;
			_snapshotSkipNext = _gameTime + 2f;
			bool flag = UIInputReplayer.ClickResolvedTarget(transform.gameObject);
			AutoTestLog.Info("Skip button still visible, clicking again (" + _snapshotSkipReclicks.ToString(CultureInfo.InvariantCulture) + "/5, handled=" + flag + ").");
			return true;
		}

		private bool TryResumeAtLaterVisibleClick()
		{
			if (_snapshotSkipReclicks <= 0 || _snapshotWaitEvent == null)
			{
				return false;
			}
			int num = _events.IndexOf(_snapshotWaitEvent);
			if (num < 0)
			{
				return false;
			}
			int num2 = 0;
			for (int i = num + 1; i < _events.Count; i++)
			{
				if (num2 >= 12)
				{
					break;
				}
				RecordedEvent recordedEvent = _events[i];
				if (recordedEvent?.Payload != null && recordedEvent.Payload.TryGetValue("action", out var value) && !(value?.ToString() != "ui_click"))
				{
					num2++;
					if (recordedEvent.Payload.TryGetValue("target", out var value2) && ClickPathTailIsActive(value2?.ToString()))
					{
						RecordedEvent snapshotWaitEvent = _snapshotWaitEvent;
						_snapshotWaitPanel = null;
						_snapshotWaitEvent = null;
						NotePlayed(snapshotWaitEvent);
						_cursorState.JumpTo(i, "snapshot-skip-landed");
						State = ReplayState.Playing;
						AutoTestLog.Info("Skip landed past the confirm popup. Resuming at " + DescribeEvent(recordedEvent));
						return true;
					}
				}
			}
			return false;
		}

		private static bool ClickPathTailIsActive(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return false;
			}
			string[] array = path.Split('/');
			if (array.Length < 2)
			{
				return false;
			}
			string text = array[array.Length - 1];
			string text2 = array[array.Length - 2];
			int num = text2.IndexOf('[');
			if (num >= 0)
			{
				text2 = text2.Substring(0, num);
			}
			text2 = text2.Replace(" (Clone)", "");
			if (text2 == "DialoguePanel" || text2 == "CommonSkipPanel")
			{
				return false;
			}
			if (text2.IndexOf("Panel", StringComparison.Ordinal) < 0 && text2.IndexOf("View", StringComparison.Ordinal) < 0)
			{
				return false;
			}
			Transform[] array2 = UnityEngine.Object.FindObjectsOfType<Transform>(includeInactive: false);
			foreach (Transform transform in array2)
			{
				if (!(transform == null) && !(transform.name != text) && transform.gameObject.activeInHierarchy)
				{
					Transform parent = transform.parent;
					if (!(parent == null) && parent.name.Replace(" (Clone)", "") == text2)
					{
						return true;
					}
				}
			}
			return false;
		}

		private void HandleVerify()
		{
			float num = _gameTime - _verifyStartTime;
			if (num < 0.1f)
			{
				return;
			}
			VerifyOutcome verifyOutcome;
			string text;
			if (_verifyByExpect)
			{
				verifyOutcome = _expectVerifier.Poll(_gameTime);
				text = _expectVerifier.LastReason;
			}
			else
			{
				bool flag = ComputeSceneUIFingerprint() != _verifyBaselineFingerprint;
				verifyOutcome = (flag ? VerifyOutcome.Satisfied : ((!(num < EffectiveVerifyWindow)) ? VerifyOutcome.Timeout : VerifyOutcome.Pending));
				text = (flag ? "UI structure changed" : $"UI structure unchanged for {EffectiveVerifyWindow}s");
			}
			if (verifyOutcome == VerifyOutcome.Pending)
			{
				return;
			}
			RecordedEvent verifyEvent = _verifyEvent;
			switch (verifyOutcome)
			{
			case VerifyOutcome.Satisfied:
			{
				bool verifyByExpect = _verifyByExpect;
				string text2 = ReplayClickBaseline.MissingNextPanel(verifyEvent);
				if (text2 != null)
				{
					CloseVerification();
					_snapshotWaitPanel = text2;
					_snapshotWaitEvent = verifyEvent;
					_snapshotWaitStart = _gameTime;
					_snapshotSkipReclicks = 0;
					_snapshotSkipNext = _gameTime + 2f;
					AutoTestLog.Warn("Snapshot after this click shows '" + text2 + "' active. Waiting for it without clicking again: " + DescribeEvent(verifyEvent));
					return;
				}
				CloseVerification();
				_verifyRetryAttempt = 0;
				if (verifyByExpect)
				{
					_verifiedByExpectCount++;
				}
				else
				{
					_verifiedByFingerprintCount++;
				}
				NotePlayed(verifyEvent);
				_cursorState.AdvancePlayed("verified");
				State = ReplayState.Playing;
				AutoTestLog.Info("Event played (verified: " + text + "): " + DescribeEvent(verifyEvent));
				return;
			}
			case VerifyOutcome.Inconclusive:
				CloseVerification();
				_verifyRetryAttempt = 0;
				_inconclusiveVerifyCount++;
				if (_warnings.Count < 100)
				{
					_warnings.Add("Unverifiable (" + text + "): " + DescribeEvent(verifyEvent));
				}
				NotePlayed(verifyEvent);
				_cursorState.AdvancePlayed("verify-inconclusive-accepted");
				State = ReplayState.Playing;
				AutoTestLog.Warn("Event accepted unverified (" + text + "): " + DescribeEvent(verifyEvent));
				return;
			}
			bool num2 = _verifyByExpect && _expectVerifier.RequiresBusinessEvidence;
			_verifyRetryAttempt++;
			CloseVerification();
			if (num2)
			{
				if (ReplayClickBaseline.LiveScreenMatchesClickSnapshots(verifyEvent))
				{
					_verifyRetryAttempt = 0;
					NotePlayed(verifyEvent);
					_cursorState.AdvancePlayed("snapshot-business-miss");
					State = ReplayState.Playing;
					AutoTestLog.Warn("Click matched the snapshot screen but the recorded business events did not fire; continuing: " + DescribeEvent(verifyEvent));
				}
				else
				{
					ArmStrictBusinessRetry(verifyEvent);
					AutoTestLog.Warn("Business event expectation missing (" + text + ") — preserving retry budget: " + DescribeEvent(verifyEvent));
					EnterRetryState(verifyEvent);
				}
			}
			else
			{
				AutoTestLog.Warn("Injected click had no matching observation (" + text + "); not clicking again: " + DescribeEvent(verifyEvent));
				_verifyRetryAttempt = 0;
				_inconclusiveVerifyCount++;
				NotePlayed(verifyEvent);
				_cursorState.AdvancePlayed("verify-single-inject");
				State = ReplayState.Playing;
			}
		}

		private void CloseVerification()
		{
			_isVerifying = false;
			_verifyEvent = null;
			_verifyByExpect = false;
			_expectVerifier.Close();
		}

		private static int ComputeSceneUIFingerprint()
		{
			return UiFingerprint.Compute(UiFingerprint.IsCalibrated);
		}

		private void NotePlayed(RecordedEvent evt)
		{
			if (evt != null && _countedPlayedEvents.Add(evt))
			{
				_playedCount++;
			}
		}

		private void NoteSkipped(RecordedEvent evt)
		{
			if (evt != null && _countedSkippedEvents.Add(evt))
			{
				_skippedCount++;
			}
		}

		private bool PointerUpStartsDrag(RecordedEvent evt)
		{
			if (evt?.Payload == null)
			{
				return false;
			}
			if (!evt.Payload.TryGetValue("action", out var value) || value?.ToString() != "ui_pointer_up")
			{
				return false;
			}
			int num = _events.IndexOf(evt);
			if (num < 0 || num + 1 >= _events.Count)
			{
				return false;
			}
			RecordedEvent recordedEvent = _events[num + 1];
			if (recordedEvent?.Payload == null)
			{
				return false;
			}
			if (recordedEvent.Payload.TryGetValue("action", out var value2))
			{
				return value2?.ToString() == "ui_drag_begin";
			}
			return false;
		}

		private bool TryInjectEvent(RecordedEvent evt, bool countOutcome = true)
		{
			_lastInjectionWasPermanentSkip = false;
			if (evt.Channel == "UGUI")
			{
				ReplayClickBaseline.CheckOnce(evt);
				IsInjecting = true;
				try
				{
					bool flag = !PointerUpStartsDrag(evt);
					if (!flag)
					{
						AutoTestLog.Info("pointer_up is followed by drag_begin — not synthesizing a click: " + DescribeEvent(evt));
					}
					bool flag2 = UIInputReplayer.Replay(evt.Payload, evt.Index, flag);
					UIInputReplayer.DrainHandlerExceptions(_errors);
					if (flag2)
					{
						if (countOutcome && !IsVerifiableClick(evt))
						{
							NotePlayed(evt);
						}
						return true;
					}
					return false;
				}
				finally
				{
					IsInjecting = false;
				}
			}
			Type type = EventTypeRegistry.GetType(evt.EventType);
			if (type == null)
			{
				_lastInjectionWasPermanentSkip = true;
				if (countOutcome)
				{
					NoteSkipped(evt);
				}
				if (_warnings.Count < 100)
				{
					_warnings.Add("Type not found: " + evt.EventType);
				}
				return true;
			}
			object eventData;
			try
			{
				eventData = EventPayloadSerializer.Deserialize(type, evt.Payload);
			}
			catch (Exception ex)
			{
				_lastInjectionWasPermanentSkip = true;
				if (countOutcome)
				{
					NoteSkipped(evt);
				}
				if (_errors.Count < 100)
				{
					_errors.Add("Deserialize failed: " + evt.EventType + ": " + ex.Message);
				}
				return true;
			}
			IsInjecting = true;
			try
			{
				bool flag3 = EventInjector.Inject(type, eventData, evt.Channel);
				int count = _errors.Count;
				EventInjector.DrainHandlerExceptions(_errors);
				bool flag4 = _errors.Count > count;
				if (flag3)
				{
					if (countOutcome)
					{
						NotePlayed(evt);
					}
					return true;
				}
				if (flag4)
				{
					_lastInjectionWasPermanentSkip = true;
					if (countOutcome)
					{
						NoteSkipped(evt);
					}
					return true;
				}
				return false;
			}
			finally
			{
				IsInjecting = false;
			}
		}

		private void HandleSceneWait()
		{
			string name = SceneManager.GetActiveScene().name;
			if (IsSameScene(_waitingForScene, name))
			{
				State = ReplayState.Playing;
				_waitingForScene = null;
				return;
			}
			if (_gameTime - _sceneWaitLastHeartbeatTime >= 5f)
			{
				_sceneWaitLastHeartbeatTime = _gameTime;
				float num = _gameTime - _sceneWaitStart;
				AutoTestLog.Info($"Still waiting for scene '{_waitingForScene}' at idx {_cursor} " + $"({num:F0}s/{EffectiveSceneWaitTimeout:F0}s, current scene: '{name}').");
			}
			if (_gameTime - _sceneWaitStart > EffectiveSceneWaitTimeout)
			{
				if (_warnings.Count < 100)
				{
					_warnings.Add("Scene wait timeout: expected '" + _waitingForScene + "'");
				}
				AutoTestLog.Warn($"Scene wait timeout for '{_waitingForScene}' at idx {_cursor}. Subsequent events expecting this scene will be auto-skipped.");
				_failedScenes.Add(_waitingForScene);
				NoteSkipped(_cursorState.Current);
				_cursorState.AdvanceSkipped("scene-wait-timeout");
				_waitingForScene = null;
				State = ReplayState.Playing;
			}
		}

		private void Complete(bool success)
		{
			if (State == ReplayState.Completed || State == ReplayState.Failed)
			{
				return;
			}
			State = (success ? ReplayState.Completed : ReplayState.Failed);
			IsInjecting = false;
			_pauseAtIndex = -1;
			CloseVerification();
			AutoTestProjectHooks.DisableHostUiLock();
			UnhookLogMonitor();
			UIInputReplayer.DrainHandlerExceptions(_errors);
			EventInjector.DrainHandlerExceptions(_errors);
			ReplayResult replayResult = new ReplayResult
			{
				Success = (success && _errors.Count == 0 && _logErrorCount == 0),
				TestCaseName = (_testCaseData?.Name ?? "unknown"),
				TotalEvents = (_events?.Count ?? 0),
				PlayedEvents = _playedCount,
				SkippedEvents = _skippedCount,
				HandlerExceptionCount = UIInputReplayer.s_handlerExceptionCount + EventInjector.s_handlerExceptionCount,
				LogErrorCount = _logErrorCount,
				DurationSeconds = _elapsed,
				VerifiedByExpect = _verifiedByExpectCount,
				VerifiedByFingerprint = _verifiedByFingerprintCount,
				InconclusiveVerifications = _inconclusiveVerifyCount,
				Errors = new List<string>(_errors),
				Warnings = new List<string>(_warnings),
				LogErrors = new List<string>(_logErrorSamples)
			};
			string message = replayResult.ToString();
			AutoTestLog.Info(message);
			UnityEngine.Debug.Log(message);
			if (OwnsLogArchive)
			{
				AutoTestLog.End((State == ReplayState.Completed) ? "replay completed" : "replay stopped / failed");
			}
			Action<ReplayResult> action = OnComplete;
			if (action == null)
			{
				return;
			}
			Delegate[] invocationList = action.GetInvocationList();
			foreach (Delegate obj in invocationList)
			{
				try
				{
					((Action<ReplayResult>)obj)(replayResult);
				}
				catch (Exception arg)
				{
					AutoTestLog.Error($"Replay OnComplete subscriber threw: {arg}");
				}
			}
		}

		private void HookLogMonitor()
		{
			if (!_logHooked)
			{
				_logHandler = OnLogMessage;
				Application.logMessageReceived += _logHandler;
				_logHooked = true;
			}
		}

		private void UnhookLogMonitor()
		{
			if (_logHooked)
			{
				Application.logMessageReceived -= _logHandler;
				_logHandler = null;
				_logHooked = false;
			}
		}

		private void OnLogMessage(string condition, string stackTrace, LogType type)
		{
			if ((type != LogType.Error && type != LogType.Exception && type != LogType.Assert) || string.IsNullOrEmpty(condition) || !condition.StartsWith("[AutoTest]", StringComparison.Ordinal))
			{
				return;
			}
			_logErrorCount++;
			if (_logErrorSamples.Count < 50)
			{
				string text = condition ?? string.Empty;
				int num = text.IndexOf('\n');
				if (num >= 0)
				{
					text = text.Substring(0, num);
				}
				text = text.Trim();
				if (_logErrorSeen.Add(text))
				{
					_logErrorSamples.Add($"[{type}] {text}");
				}
			}
		}
	}
}
