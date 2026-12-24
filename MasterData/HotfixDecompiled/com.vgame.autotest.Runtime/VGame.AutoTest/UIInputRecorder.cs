namespace VGame.AutoTest
{
	public class UIInputRecorder : MonoBehaviour
	{
		private class PointerState
		{
			public int PointerId;

			public string MouseButtonName;

			public Vector2 DownPos;

			public float DownTime;

			public string TargetPath;

			public string TargetText;

			public string TargetComps;

			public bool IsDragging;

			public bool LongPressEmitted;

			public float LastDragSampleTime;

			public Vector2 LastDragSamplePos;

			public bool IsWorldHit;

			public int DragSampleCount;

			public void Reset()
			{
				PointerId = 0;
				MouseButtonName = null;
				DownPos = default;
				DownTime = 0f;
				TargetPath = null;
				TargetText = null;
				TargetComps = null;
				IsDragging = false;
				LongPressEmitted = false;
				LastDragSampleTime = 0f;
				LastDragSamplePos = default;
				IsWorldHit = false;
				DragSampleCount = 0;
			}
		}

		private const int MOUSE_LEFT_ID = -1;

		private const int MOUSE_RIGHT_ID = -2;

		private const int MOUSE_MIDDLE_ID = -3;

		private const float DRAG_THRESHOLD_INCHES = 5f / 48f;

		private const float LONG_PRESS_THRESHOLD = 0.5f;

		private const float DRAG_SAMPLE_INTERVAL_S = 0.05f;

		private const float DRAG_SAMPLE_DISTANCE_INCHES = 0.3125f;

		private const int DRAG_SAMPLE_SOFT_CAP = 60;

		private const float DRAG_SAMPLE_MAX_SCALE = 4f;

		private const float DPI_FALLBACK = 96f;

		private readonly Dictionary<int, PointerState> _pointers = new Dictionary<int, PointerState>(8);

		private readonly Stack<PointerState> _pointerStatePool = new Stack<PointerState>(8);

		private readonly List<RaycastResult> _raycastBuf = new List<RaycastResult>(8);

		private readonly List<UnityEngine.Component> _componentBuf = new List<UnityEngine.Component>(16);

		private readonly List<UnityEngine.Component> _childComponentBuf = new List<UnityEngine.Component>(32);

		private readonly List<string> _pathPartsBuf = new List<string>(8);

		private readonly StringBuilder _signatureBuf = new StringBuilder(64);

		private PointerEventData _raycastPointerData;

		private int _raycastPointerEventSystemId;

		private EventRecorder _recorder;

		private float _recordStartTime;

		private float _lastEmittedTimeScale = 1f;

		private const float TIMESCALE_DELTA_THRESHOLD = 0.05f;

		private string _cachedSceneName;

		private GameObject _focusedInput;

		private string _focusedInputPath;

		private string _focusedInputInitialText;

		private UnityAction<string> _focusedEndEditCallback;

		private InputField _focusedUgui;

		private object _focusedTmp;

		private object _focusedTmpOnEndEditEvent;

		private static PropertyInfo s_tmpTextProp;

		private static Type s_tmpInputFieldType;

		private static MethodInfo s_tmpAddListener;

		private static MethodInfo s_tmpRemoveListener;

		private static FieldInfo s_tmpOnEndEditField;

		private readonly ExpectObserver _expectObserver = new ExpectObserver();

		private readonly ClickDebugCapture _clickDebug = new ClickDebugCapture();

		private readonly bool[] _isMousePrev = new bool[3];

		private readonly bool[] _isMouseNow = new bool[3];

		private readonly bool[] _isMouseDown = new bool[3];

		private readonly bool[] _isMouseUp = new bool[3];

		private bool _usePolledEdges;

		private static readonly KeyCode[] s_capturedKeys = new KeyCode[11]
		{
			KeyCode.Escape,
			KeyCode.Return,
			KeyCode.KeypadEnter,
			KeyCode.Tab,
			KeyCode.Space,
			KeyCode.Backspace,
			KeyCode.Delete,
			KeyCode.UpArrow,
			KeyCode.DownArrow,
			KeyCode.LeftArrow,
			KeyCode.RightArrow
		};

		private bool _warnedNullRecorderWhileRecording;

		public bool IsRecording { get; private set; }

		private static float CurrentDpi
		{
			get
			{
				float dpi = Screen.dpi;
				if (!(dpi > 1f))
				{
					return 96f;
				}
				return dpi;
			}
		}

		private static float DragThresholdPx => 5f / 48f * CurrentDpi;

		private static float DragSampleDistancePx => 0.3125f * CurrentDpi;

		private static bool UseVirtualInput => VirtualInputState.Active;

		private static bool UseInputSystemMouse => Mouse.current != null;

		private static bool UseInputSystemTouch => Touchscreen.current != null;

		public void StartRecording(EventRecorder recorder, float startTime, string caseName = null)
		{
			_recorder = recorder;
			_recordStartTime = startTime;
			ReturnAllPointersToPool();
			_focusedInput = null;
			_focusedInputPath = null;
			_focusedInputInitialText = null;
			_warnedNullRecorderWhileRecording = false;
			_lastEmittedTimeScale = Time.timeScale;
			_expectObserver.Reset();
			IsRecording = true;
			EventSystem[] array = UnityEngine.Object.FindObjectsOfType<EventSystem>(includeInactive: false);
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] != null && array[i].isActiveAndEnabled)
				{
					num++;
				}
			}
			if (num > 1)
			{
				AutoTestLog.Warn($"Recording started with {num} active EventSystem instances in the scene. " + "EventSystem.current will resolve to the most-recently-awake one; events recorded against the wrong EventSystem may fail to replay. Consider removing duplicates.");
			}
			EmitMetaEvent(0f);
			_clickDebug.Begin(caseName);
		}

		private void EmitMetaEvent(float timestamp)
		{
			if (_recorder != null)
			{
				Rect safeArea = Screen.safeArea;
				Dictionary<string, object> payload = new Dictionary<string, object>
				{
					["action"] = "ui_meta",
					["target"] = "__meta__",
					["w"] = Screen.width,
					["h"] = Screen.height,
					["dpi"] = Mathf.Round(Screen.dpi),
					["orient"] = Screen.orientation.ToString(),
					["safeX"] = (int)safeArea.x,
					["safeY"] = (int)safeArea.y,
					["safeW"] = (int)safeArea.width,
					["safeH"] = (int)safeArea.height,
					["platform"] = Application.platform.ToString(),
					["timeScale"] = Mathf.Round(Time.timeScale * 1000f) / 1000f
				};
				AutoTestMetadata.Snapshot(payload);
				AppendEvent(payload, timestamp);
			}
		}

		public void StopRecording()
		{
			foreach (KeyValuePair<int, PointerState> pointer in _pointers)
			{
				PointerState value = pointer.Value;
				if (value.LongPressEmitted)
				{
					RecordUIEventCached("ui_pointer_up", value, value.DownPos, Time.realtimeSinceStartup - _recordStartTime);
				}
			}
			ReturnAllPointersToPool();
			FlushAndClearFocusedInput();
			_warnedNullRecorderWhileRecording = false;
			_expectObserver.FlushAll();
			_clickDebug.End();
			IsRecording = false;
			_recorder = null;
		}

		private void OnApplicationPause(bool pauseStatus)
		{
			if (pauseStatus && IsRecording)
			{
				CloseAllActivePointers("app paused");
				FlushAndClearFocusedInput();
			}
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			if (!hasFocus && IsRecording)
			{
				CloseAllActivePointers("app lost focus");
				FlushAndClearFocusedInput();
			}
		}

		private void OnDisable()
		{
			_clickDebug.OnHostDisabled();
			SceneManager.activeSceneChanged -= OnActiveSceneChanged;
			UnsubscribeFromCurrentField();
			if (IsRecording && _pointers.Count != 0)
			{
				CloseAllActivePointers("recorder disabled");
			}
		}

		private void OnEnable()
		{
			SceneManager.activeSceneChanged += OnActiveSceneChanged;
			_cachedSceneName = SceneManager.GetActiveScene().name;
		}

		private void OnActiveSceneChanged(Scene prev, Scene next)
		{
			_cachedSceneName = next.name;
			if (IsRecording)
			{
				if (_pointers.Count > 0)
				{
					CloseAllActivePointers("scene change " + prev.name + " \ufffd? " + next.name);
				}
				if (_focusedInput != null)
				{
					FlushAndClearFocusedInput();
				}
			}
		}

		private void CloseAllActivePointers(string reason)
		{
			int count = _pointers.Count;
			if (count == 0)
			{
				return;
			}
			float timestamp = Time.realtimeSinceStartup - _recordStartTime;
			foreach (KeyValuePair<int, PointerState> pointer in _pointers)
			{
				PointerState value = pointer.Value;
				if (!string.IsNullOrEmpty(value.TargetPath))
				{
					if (value.IsDragging)
					{
						RecordUIEventCached("ui_drag_end", value, value.LastDragSamplePos, timestamp);
					}
					else if (value.LongPressEmitted)
					{
						RecordUIEventCached("ui_pointer_up", value, value.DownPos, timestamp);
					}
				}
			}
			ReturnAllPointersToPool();
			AutoTestLog.Info($"Cleared {count} active pointers ({reason}).");
		}

		private void PollPointerEdges()
		{
			_usePolledEdges = false;
			for (int i = 0; i < 3; i++)
			{
				_isMousePrev[i] = _isMouseNow[i];
			}
			if (UseVirtualInput)
			{
				_usePolledEdges = true;
				_isMouseNow[0] = VirtualInputState.LeftPressed;
				_isMouseNow[1] = false;
				_isMouseNow[2] = false;
			}
			else if (UseInputSystemMouse)
			{
				_usePolledEdges = true;
				Mouse current = Mouse.current;
				_isMouseNow[0] = current.leftButton.isPressed;
				_isMouseNow[1] = current.rightButton.isPressed;
				_isMouseNow[2] = current.middleButton.isPressed;
			}
			if (_usePolledEdges)
			{
				for (int j = 0; j < 3; j++)
				{
					_isMouseDown[j] = _isMouseNow[j] && !_isMousePrev[j];
					_isMouseUp[j] = !_isMouseNow[j] && _isMousePrev[j];
				}
			}
		}

		private Vector2 ReadMousePosition()
		{
			if (UseVirtualInput)
			{
				return VirtualInputState.Position;
			}
			if (UseInputSystemMouse)
			{
				return Mouse.current.position.ReadValue();
			}
			return Input.mousePosition;
		}

		private bool ReadMouseButtonDown(int button)
		{
			if (_usePolledEdges)
			{
				if (button >= 0 && button < 3)
				{
					return _isMouseDown[button];
				}
				return false;
			}
			return Input.GetMouseButtonDown(button);
		}

		private bool ReadMouseButton(int button)
		{
			if (_usePolledEdges)
			{
				if (button >= 0 && button < 3)
				{
					return _isMouseNow[button];
				}
				return false;
			}
			return Input.GetMouseButton(button);
		}

		private bool ReadMouseButtonUp(int button)
		{
			if (_usePolledEdges)
			{
				if (button >= 0 && button < 3)
				{
					return _isMouseUp[button];
				}
				return false;
			}
			return Input.GetMouseButtonUp(button);
		}

		private Vector2 ReadMouseScrollDelta()
		{
			if (UseVirtualInput)
			{
				return VirtualInputState.ScrollDelta;
			}
			if (UseInputSystemMouse)
			{
				return Mouse.current.scroll.ReadValue() / 120f;
			}
			return Input.mouseScrollDelta;
		}

		private int ReadTouchCount()
		{
			if (UseVirtualInput)
			{
				return 0;
			}
			if (UseInputSystemTouch)
			{
				ReadOnlyArray<TouchControl> touches = Touchscreen.current.touches;
				int num = 0;
				for (int i = 0; i < touches.Count; i++)
				{
					if (touches[i].phase.ReadValue() != UnityEngine.InputSystem.TouchPhase.None)
					{
						num++;
					}
				}
				return num;
			}
			return Input.touchCount;
		}

		private void Update()
		{
			if (IsRecording && !EventReplayer.IsInjecting)
			{
				PollPointerEdges();
				float num = Time.realtimeSinceStartup - _recordStartTime;
				if (ReadTouchCount() > 0)
				{
					ProcessTouches(num);
				}
				else
				{
					ProcessMouseButtons(num);
				}
				ProcessMouseScroll(num);
				CheckLongPress(num);
				ProcessInputFieldFocus(num);
				ProcessKeyboard(num);
				ProcessTimeScale(num);
				_expectObserver.Tick(num);
			}
		}

		private void ProcessTimeScale(float t)
		{
			float timeScale = Time.timeScale;
			if (!(Mathf.Abs(timeScale - _lastEmittedTimeScale) < 0.05f))
			{
				Dictionary<string, object> payload = new Dictionary<string, object>
				{
					["action"] = "ui_timescale",
					["target"] = "__timescale__",
					["timeScale"] = Mathf.Round(timeScale * 1000f) / 1000f
				};
				AppendEvent(payload, t);
				_lastEmittedTimeScale = timeScale;
			}
		}

		private void ProcessMouseButtons(float t)
		{
			ProcessMouseButton(0, -1, "left", t);
			ProcessMouseButton(1, -2, "right", t);
			ProcessMouseButton(2, -3, "middle", t);
		}

		private void ProcessMouseButton(int unityButton, int pointerId, string name, float t)
		{
			Vector2 screenPos = ReadMousePosition();
			bool flag = _pointers.ContainsKey(pointerId);
			if (ReadMouseButtonDown(unityButton))
			{
				OnPointerDown(pointerId, name, screenPos, t);
			}
			else if (ReadMouseButton(unityButton) & flag)
			{
				if (pointerId == -1)
				{
					OnPointerMove(pointerId, screenPos, t);
				}
			}
			else if (ReadMouseButtonUp(unityButton) & flag)
			{
				OnPointerUp(pointerId, screenPos, t);
			}
		}

		private void ProcessTouches(float t)
		{
			if (UseInputSystemTouch)
			{
				ProcessTouchesInputSystem(t);
				return;
			}
			int touchCount = Input.touchCount;
			for (int i = 0; i < touchCount; i++)
			{
				Touch touch = Input.GetTouch(i);
				int fingerId = touch.fingerId;
				Vector2 position = touch.position;
				switch (touch.phase)
				{
				case UnityEngine.TouchPhase.Began:
					OnPointerDown(fingerId, null, position, t);
					break;
				case UnityEngine.TouchPhase.Moved:
				case UnityEngine.TouchPhase.Stationary:
					if (_pointers.ContainsKey(fingerId))
					{
						OnPointerMove(fingerId, position, t);
					}
					break;
				case UnityEngine.TouchPhase.Ended:
				case UnityEngine.TouchPhase.Canceled:
					if (_pointers.ContainsKey(fingerId))
					{
						OnPointerUp(fingerId, position, t);
					}
					break;
				}
			}
		}

		private void ProcessTouchesInputSystem(float t)
		{
			ReadOnlyArray<TouchControl> touches = Touchscreen.current.touches;
			for (int i = 0; i < touches.Count; i++)
			{
				TouchControl touchControl = touches[i];
				int num = touchControl.touchId.ReadValue();
				Vector2 screenPos = touchControl.position.ReadValue();
				switch (touchControl.phase.ReadValue())
				{
				case UnityEngine.InputSystem.TouchPhase.Began:
					OnPointerDown(num, null, screenPos, t);
					break;
				case UnityEngine.InputSystem.TouchPhase.Moved:
				case UnityEngine.InputSystem.TouchPhase.Stationary:
					if (_pointers.ContainsKey(num))
					{
						OnPointerMove(num, screenPos, t);
					}
					break;
				case UnityEngine.InputSystem.TouchPhase.Ended:
				case UnityEngine.InputSystem.TouchPhase.Canceled:
					if (_pointers.ContainsKey(num))
					{
						OnPointerUp(num, screenPos, t);
					}
					break;
				}
			}
		}

		private void ProcessMouseScroll(float t)
		{
			Vector2 vector = ReadMouseScrollDelta();
			if (vector.sqrMagnitude < 0.0001f)
			{
				return;
			}
			Vector2 screenPos = ReadMousePosition();
			GameObject gameObject = RaycastUI(screenPos);
			if (!(gameObject == null) && IsHitInteractable(gameObject, isWorldHit: false))
			{
				string uIPath = GetUIPath(gameObject);
				if (!string.IsNullOrEmpty(uIPath))
				{
					Dictionary<string, object> dictionary = BuildBasePayload("ui_scroll", uIPath, GetTextContent(gameObject), GetComponentSignature(gameObject), screenPos, -1, null, isWorldHit: false);
					dictionary["scrollX"] = Mathf.Round(vector.x * 1000f) / 1000f;
					dictionary["scrollY"] = Mathf.Round(vector.y * 1000f) / 1000f;
					AppendEvent(dictionary, t);
				}
			}
		}

		private void OnPointerDown(int pointerId, string mouseButton, Vector2 screenPos, float t)
		{
			if (_pointers.TryGetValue(pointerId, out var value))
			{
				_clickDebug.Discard(pointerId);
				ReturnPointerStateToPool(value);
			}
			PointerState pointerState;
			if (_pointerStatePool.Count > 0)
			{
				pointerState = _pointerStatePool.Pop();
				pointerState.Reset();
			}
			else
			{
				pointerState = new PointerState();
			}
			pointerState.PointerId = pointerId;
			pointerState.MouseButtonName = mouseButton;
			pointerState.DownPos = screenPos;
			pointerState.DownTime = t + _recordStartTime;
			GameObject gameObject = RaycastWithKind(screenPos, out var isWorldHit);
			if (gameObject != null && IsHitInteractable(gameObject, isWorldHit))
			{
				pointerState.TargetPath = GetUIPath(gameObject);
				pointerState.TargetText = GetTextContent(gameObject);
				pointerState.TargetComps = GetComponentSignature(gameObject);
				pointerState.IsWorldHit = isWorldHit;
			}
			_pointers[pointerId] = pointerState;
			_clickDebug.Arm(this, pointerId, screenPos);
		}

		private bool IsHitInteractable(GameObject target, bool isWorldHit)
		{
			return InteractabilityCheck.IsInteractable(target, isWorldHit);
		}

		private void OnPointerMove(int pointerId, Vector2 screenPos, float t)
		{
			if (!_pointers.TryGetValue(pointerId, out var value))
			{
				return;
			}
			if (!value.IsDragging)
			{
				if (Vector2.Distance(screenPos, value.DownPos) > DragThresholdPx)
				{
					value.IsDragging = true;
					_clickDebug.Discard(pointerId);
					if (value.LongPressEmitted)
					{
						RecordUIEventCached("ui_pointer_up", value, value.DownPos, t);
						value.LongPressEmitted = false;
					}
					RecordUIEventCached("ui_drag_begin", value, value.DownPos, value.DownTime - _recordStartTime);
					value.LastDragSampleTime = t + _recordStartTime;
					value.LastDragSamplePos = value.DownPos;
				}
			}
			else
			{
				float num = t + _recordStartTime;
				float num2 = ((value.DragSampleCount <= 60) ? 1f : Mathf.Min(4f, 1f + (float)(value.DragSampleCount - 60) / 60f));
				float num3 = 0.05f * num2;
				float num4 = DragSampleDistancePx * num2;
				if (num - value.LastDragSampleTime >= num3 || Vector2.Distance(screenPos, value.LastDragSamplePos) >= num4)
				{
					EmitInterpolatedDragSamples(value, screenPos, num);
					RecordUIEventCached("ui_drag_move", value, screenPos, t);
					value.LastDragSampleTime = num;
					value.LastDragSamplePos = screenPos;
					value.DragSampleCount++;
				}
			}
		}

		private void EmitInterpolatedDragSamples(PointerState ps, Vector2 screenPos, float now)
		{
			float num = Vector2.Distance(screenPos, ps.LastDragSamplePos);
			float dragSampleDistancePx = DragSampleDistancePx;
			if (num < dragSampleDistancePx * 2f || dragSampleDistancePx < 0.5f)
			{
				return;
			}
			int num2 = Mathf.Min(16, Mathf.FloorToInt(num / dragSampleDistancePx) - 1);
			if (num2 <= 0)
			{
				return;
			}
			float lastDragSampleTime = ps.LastDragSampleTime;
			float num3 = now - lastDragSampleTime;
			if (!(num3 <= 0f))
			{
				Vector2 lastDragSamplePos = ps.LastDragSamplePos;
				for (int i = 1; i <= num2; i++)
				{
					float num4 = (float)i / (float)(num2 + 1);
					Vector2 screenPos2 = Vector2.Lerp(lastDragSamplePos, screenPos, num4);
					float num5 = lastDragSampleTime + num3 * num4;
					RecordUIEventCached("ui_drag_move", ps, screenPos2, num5 - _recordStartTime);
					ps.DragSampleCount++;
				}
			}
		}

		private void OnPointerUp(int pointerId, Vector2 screenPos, float t)
		{
			if (!_pointers.TryGetValue(pointerId, out var value))
			{
				return;
			}
			if (value.IsDragging)
			{
				RecordUIEventCached("ui_drag_end", value, screenPos, t);
				_clickDebug.Discard(pointerId);
			}
			else if (value.LongPressEmitted)
			{
				RecordUIEventCached("ui_pointer_up", value, screenPos, t);
				_clickDebug.Discard(pointerId);
			}
			else if (!string.IsNullOrEmpty(value.TargetPath))
			{
				RecordedEvent recordedEvent = RecordUIEventCached("ui_click", value, screenPos, t);
				if (recordedEvent != null)
				{
					_expectObserver.ArmForEvent(recordedEvent, UiProbe.FindByPath(value.TargetPath), value.TargetPath, t);
				}
				FinishClickSnapshot(pointerId, recordedEvent, t);
			}
			else
			{
				GameObject gameObject = RaycastWithKind(screenPos, out var isWorldHit);
				if (gameObject != null && IsHitInteractable(gameObject, isWorldHit))
				{
					string uIPath = GetUIPath(gameObject);
					Dictionary<string, object> payload = BuildBasePayload("ui_click", uIPath, GetTextContent(gameObject), GetComponentSignature(gameObject), screenPos, value.PointerId, value.MouseButtonName, isWorldHit);
					RecordedEvent recordedEvent2 = AppendEvent(payload, t);
					if (recordedEvent2 != null)
					{
						_expectObserver.ArmForEvent(recordedEvent2, gameObject, uIPath, t);
					}
					FinishClickSnapshot(pointerId, recordedEvent2, t);
				}
				else
				{
					_clickDebug.Discard(pointerId);
				}
			}
			_pointers.Remove(pointerId);
			ReturnPointerStateToPool(value);
		}

		private void ReturnPointerStateToPool(PointerState ps)
		{
			if (ps != null && _pointerStatePool.Count < 8)
			{
				_pointerStatePool.Push(ps);
			}
		}

		private void ReturnAllPointersToPool()
		{
			foreach (KeyValuePair<int, PointerState> pointer in _pointers)
			{
				_clickDebug.Discard(pointer.Key);
				ReturnPointerStateToPool(pointer.Value);
			}
			_pointers.Clear();
		}

		private void FinishClickSnapshot(int pointerId, RecordedEvent evt, float recordTime)
		{
			if (evt != null)
			{
				_clickDebug.CommitClick(pointerId, evt, recordTime);
			}
			else
			{
				_clickDebug.Discard(pointerId);
			}
		}

		private void CheckLongPress(float t)
		{
			float num = t + _recordStartTime;
			foreach (KeyValuePair<int, PointerState> pointer in _pointers)
			{
				PointerState value = pointer.Value;
				if (!value.IsDragging && !value.LongPressEmitted && !string.IsNullOrEmpty(value.TargetPath) && value.PointerId != -2 && value.PointerId != -3 && !(num - value.DownTime < 0.5f))
				{
					RecordUIEventCached("ui_pointer_down", value, value.DownPos, value.DownTime - _recordStartTime);
					value.LongPressEmitted = true;
					_clickDebug.Discard(value.PointerId);
				}
			}
		}

		private void ProcessInputFieldFocus(float t)
		{
			GameObject gameObject = null;
			string focusedInputInitialText = null;
			EventSystem current = EventSystem.current;
			if (current != null && current.currentSelectedGameObject != null)
			{
				GameObject currentSelectedGameObject = current.currentSelectedGameObject;
				if (TryGetInputFieldText(currentSelectedGameObject, out var text))
				{
					gameObject = currentSelectedGameObject;
					focusedInputInitialText = text;
				}
			}
			if (gameObject != _focusedInput)
			{
				FlushFocusedInputIfChanged(t);
				UnsubscribeFromCurrentField();
				_focusedInput = gameObject;
				_focusedInputPath = ((gameObject != null) ? GetUIPath(gameObject) : null);
				_focusedInputInitialText = focusedInputInitialText;
				if (_focusedInput != null)
				{
					SubscribeToFocusedField();
				}
			}
		}

		private void SubscribeToFocusedField()
		{
			if (_focusedInput == null)
			{
				return;
			}
			InputField component = _focusedInput.GetComponent<InputField>();
			if (component != null)
			{
				_focusedUgui = component;
				_focusedEndEditCallback = OnFocusedFieldEndEdit;
				component.onEndEdit.AddListener(_focusedEndEditCallback);
				return;
			}
			ResolveTmpReflection();
			if (s_tmpInputFieldType == null)
			{
				return;
			}
			UnityEngine.Component component2 = _focusedInput.GetComponent(s_tmpInputFieldType);
			if (component2 == null || s_tmpOnEndEditField == null || s_tmpAddListener == null)
			{
				return;
			}
			object value = s_tmpOnEndEditField.GetValue(component2);
			if (value == null)
			{
				return;
			}
			_focusedTmp = component2;
			_focusedTmpOnEndEditEvent = value;
			_focusedEndEditCallback = OnFocusedFieldEndEdit;
			try
			{
				s_tmpAddListener.Invoke(value, new object[1] { _focusedEndEditCallback });
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("TMP onEndEdit hook failed: " + ex.Message);
				_focusedEndEditCallback = null;
				_focusedTmp = null;
				_focusedTmpOnEndEditEvent = null;
			}
		}

		private void UnsubscribeFromCurrentField()
		{
			if (_focusedEndEditCallback == null)
			{
				return;
			}
			try
			{
				if (_focusedUgui != null)
				{
					_focusedUgui.onEndEdit.RemoveListener(_focusedEndEditCallback);
				}
				else if (_focusedTmpOnEndEditEvent != null && s_tmpRemoveListener != null)
				{
					s_tmpRemoveListener.Invoke(_focusedTmpOnEndEditEvent, new object[1] { _focusedEndEditCallback });
				}
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("InputField unsubscribe failed: " + ex.Message);
			}
			_focusedEndEditCallback = null;
			_focusedUgui = null;
			_focusedTmp = null;
			_focusedTmpOnEndEditEvent = null;
		}

		private void OnFocusedFieldEndEdit(string finalText)
		{
			if (IsRecording && _recorder != null && !(_focusedInput == null) && !string.IsNullOrEmpty(_focusedInputPath) && !string.Equals(finalText, _focusedInputInitialText, StringComparison.Ordinal))
			{
				float timestamp = Time.realtimeSinceStartup - _recordStartTime;
				Dictionary<string, object> dictionary = BuildBasePayload("ui_text_input", _focusedInputPath, null, GetComponentSignature(_focusedInput), Vector2.zero, -1, null, isWorldHit: false);
				dictionary.Remove("vx");
				dictionary.Remove("vy");
				dictionary.Remove("sx");
				dictionary.Remove("sy");
				dictionary["text"] = finalText ?? string.Empty;
				AppendEvent(dictionary, timestamp);
				_focusedInputInitialText = finalText;
			}
		}

		private void FlushAndClearFocusedInput()
		{
			FlushFocusedInputIfChanged(Time.realtimeSinceStartup - _recordStartTime);
			UnsubscribeFromCurrentField();
			_focusedInput = null;
			_focusedInputPath = null;
			_focusedInputInitialText = null;
		}

		private void FlushFocusedInputIfChanged(float t)
		{
			if (!(_focusedInput == null) && !string.IsNullOrEmpty(_focusedInputPath) && TryGetInputFieldText(_focusedInput, out var text) && !string.Equals(text, _focusedInputInitialText, StringComparison.Ordinal))
			{
				Dictionary<string, object> dictionary = BuildBasePayload("ui_text_input", _focusedInputPath, null, GetComponentSignature(_focusedInput), Vector2.zero, -1, null, isWorldHit: false);
				dictionary.Remove("vx");
				dictionary.Remove("vy");
				dictionary.Remove("sx");
				dictionary.Remove("sy");
				dictionary["text"] = text ?? string.Empty;
				AppendEvent(dictionary, t);
			}
		}

		private static bool TryGetInputFieldText(GameObject go, out string text)
		{
			text = null;
			if (go == null)
			{
				return false;
			}
			InputField component = go.GetComponent<InputField>();
			if (component != null)
			{
				text = component.text ?? string.Empty;
				return true;
			}
			if (s_tmpInputFieldType == null)
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				for (int i = 0; i < assemblies.Length; i++)
				{
					s_tmpInputFieldType = assemblies[i].GetType("TMPro.TMP_InputField");
					if (s_tmpInputFieldType != null)
					{
						s_tmpTextProp = s_tmpInputFieldType.GetProperty("text");
						break;
					}
				}
			}
			if (s_tmpInputFieldType != null && s_tmpTextProp != null)
			{
				UnityEngine.Component component2 = go.GetComponent(s_tmpInputFieldType);
				if (component2 != null)
				{
					text = (s_tmpTextProp.GetValue(component2) as string) ?? string.Empty;
					return true;
				}
			}
			return false;
		}

		private static void ResolveTmpReflection()
		{
			if (s_tmpInputFieldType == null)
			{
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				for (int i = 0; i < assemblies.Length; i++)
				{
					s_tmpInputFieldType = assemblies[i].GetType("TMPro.TMP_InputField");
					if (s_tmpInputFieldType != null)
					{
						s_tmpTextProp = s_tmpInputFieldType.GetProperty("text");
						break;
					}
				}
			}
			if (s_tmpInputFieldType == null || s_tmpOnEndEditField != null)
			{
				return;
			}
			s_tmpOnEndEditField = s_tmpInputFieldType.GetField("onEndEdit", BindingFlags.Instance | BindingFlags.Public);
			if (s_tmpOnEndEditField == null)
			{
				return;
			}
			MethodInfo[] methods = s_tmpOnEndEditField.FieldType.GetMethods(BindingFlags.Instance | BindingFlags.Public);
			foreach (MethodInfo methodInfo in methods)
			{
				if (methodInfo.GetParameters().Length == 1)
				{
					if (methodInfo.Name == "AddListener")
					{
						s_tmpAddListener = methodInfo;
					}
					else if (methodInfo.Name == "RemoveListener")
					{
						s_tmpRemoveListener = methodInfo;
					}
				}
			}
		}

		private static string KeyName(KeyCode k)
		{
			return k switch
			{
				KeyCode.Return => "Return", 
				KeyCode.KeypadEnter => "KeypadEnter", 
				KeyCode.Escape => "Escape", 
				KeyCode.Tab => "Tab", 
				KeyCode.Space => "Space", 
				KeyCode.Backspace => "Backspace", 
				KeyCode.Delete => "Delete", 
				KeyCode.UpArrow => "Up", 
				KeyCode.DownArrow => "Down", 
				KeyCode.LeftArrow => "Left", 
				KeyCode.RightArrow => "Right", 
				_ => k.ToString(), 
			};
		}

		private void ProcessKeyboard(float t)
		{
			for (int i = 0; i < s_capturedKeys.Length; i++)
			{
				KeyCode keyCode = s_capturedKeys[i];
				if (!Input.GetKeyDown(keyCode))
				{
					continue;
				}
				Dictionary<string, object> dictionary = new Dictionary<string, object>
				{
					["action"] = "ui_key",
					["key"] = KeyName(keyCode)
				};
				string value = BuildModifierString();
				if (!string.IsNullOrEmpty(value))
				{
					dictionary["mods"] = value;
				}
				EventSystem current = EventSystem.current;
				if (current != null && current.currentSelectedGameObject != null)
				{
					string uIPath = GetUIPath(current.currentSelectedGameObject);
					if (!string.IsNullOrEmpty(uIPath))
					{
						dictionary["target"] = uIPath;
					}
				}
				else
				{
					dictionary["target"] = "__keyboard__";
				}
				AppendEvent(dictionary, t);
			}
		}

		private static string BuildModifierString()
		{
			string text = "";
			if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) || Input.GetKey(KeyCode.LeftMeta) || Input.GetKey(KeyCode.RightMeta))
			{
				text += "ctrl";
			}
			if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
			{
				text = ((text.Length == 0) ? "shift" : (text + ",shift"));
			}
			if (Input.GetKey(KeyCode.LeftAlt) || Input.GetKey(KeyCode.RightAlt))
			{
				text = ((text.Length == 0) ? "alt" : (text + ",alt"));
			}
			return text;
		}

		private static Dictionary<string, object> BuildBasePayload(string action, string targetPath, string text, string comps, Vector2 screenPos, int pointerId, string mouseButton, bool isWorldHit)
		{
			Vector2 vector = new Vector2(screenPos.x / Mathf.Max(1f, Screen.width), screenPos.y / Mathf.Max(1f, Screen.height));
			Rect safeArea = Screen.safeArea;
			float num = Mathf.Max(1f, safeArea.width);
			float num2 = Mathf.Max(1f, safeArea.height);
			Vector2 vector2 = new Vector2((screenPos.x - safeArea.x) / num, (screenPos.y - safeArea.y) / num2);
			Dictionary<string, object> dictionary = new Dictionary<string, object>
			{
				["action"] = action,
				["target"] = targetPath,
				["vx"] = Mathf.Round(vector.x * 10000f) / 10000f,
				["vy"] = Mathf.Round(vector.y * 10000f) / 10000f,
				["sx"] = Mathf.Round(vector2.x * 10000f) / 10000f,
				["sy"] = Mathf.Round(vector2.y * 10000f) / 10000f
			};
			if (!string.IsNullOrEmpty(text))
			{
				dictionary["text"] = text;
			}
			if (!string.IsNullOrEmpty(comps))
			{
				dictionary["comps"] = comps;
			}
			if (pointerId != -1 && pointerId != 0)
			{
				dictionary["ptr"] = pointerId;
			}
			if (!string.IsNullOrEmpty(mouseButton) && mouseButton != "left")
			{
				dictionary["button"] = mouseButton;
			}
			if (isWorldHit)
			{
				dictionary["world"] = true;
			}
			return dictionary;
		}

		private RecordedEvent RecordUIEventCached(string action, PointerState ps, Vector2 screenPos, float timestamp)
		{
			if (_recorder == null)
			{
				return null;
			}
			if (string.IsNullOrEmpty(ps.TargetPath))
			{
				return null;
			}
			Dictionary<string, object> payload = BuildBasePayload(action, ps.TargetPath, ps.TargetText, ps.TargetComps, screenPos, ps.PointerId, ps.MouseButtonName, ps.IsWorldHit);
			return AppendEvent(payload, timestamp);
		}

		private RecordedEvent AppendEvent(Dictionary<string, object> payload, float timestamp)
		{
			if (_recorder == null)
			{
				if (IsRecording && !_warnedNullRecorderWhileRecording)
				{
					AutoTestLog.Warn("UIInputRecorder: IsRecording=true but _recorder is null. Pointer events from this session are being dropped. Check for an external StartRecording/StopRecording race.");
					_warnedNullRecorderWhileRecording = true;
				}
				return null;
			}
			if (_cachedSceneName == null)
			{
				_cachedSceneName = SceneManager.GetActiveScene().name;
			}
			RecordedEvent recordedEvent = new RecordedEvent
			{
				Timestamp = timestamp,
				SceneName = _cachedSceneName,
				Channel = "UGUI",
				EventType = "UIPointerEvent",
				Payload = payload
			};
			if (payload != null && payload.TryGetValue("action", out var value) && value?.ToString() == "ui_click" && payload.TryGetValue("target", out var value2) && AutoTestProjectHooks.IsDialogueChoicePath(value2?.ToString()))
			{
				recordedEvent.Tags = new List<string>(1) { "critical-dialogue-choice" };
			}
			_recorder.AppendEvent(recordedEvent);
			return recordedEvent;
		}

		private string GetTextContent(GameObject go)
		{
			Text componentInChildren = go.GetComponentInChildren<Text>(includeInactive: false);
			if (componentInChildren != null && !string.IsNullOrEmpty(componentInChildren.text))
			{
				return componentInChildren.text;
			}
			_childComponentBuf.Clear();
			go.GetComponentsInChildren(includeInactive: false, _childComponentBuf);
			for (int i = 0; i < _childComponentBuf.Count; i++)
			{
				UnityEngine.Component component = _childComponentBuf[i];
				if (component == null)
				{
					continue;
				}
				string text = component.GetType().Name;
				if (text != "TextMeshProUGUI" && text != "TMP_Text" && text != "TextMeshPro")
				{
					continue;
				}
				PropertyInfo property = component.GetType().GetProperty("text");
				if (!(property == null))
				{
					string text2 = property.GetValue(component) as string;
					if (!string.IsNullOrEmpty(text2))
					{
						_childComponentBuf.Clear();
						return text2;
					}
				}
			}
			_childComponentBuf.Clear();
			return null;
		}

		private string GetComponentSignature(GameObject go)
		{
			_signatureBuf.Length = 0;
			_componentBuf.Clear();
			go.GetComponents(_componentBuf);
			for (int i = 0; i < _componentBuf.Count; i++)
			{
				UnityEngine.Component component = _componentBuf[i];
				if (component == null)
				{
					continue;
				}
				string text = component.GetType().Name;
				switch (text)
				{
				default:
					if (!text.EndsWith("Handler") && !text.Contains("Drag") && !text.StartsWith("UIEventBind"))
					{
						continue;
					}
					break;
				case "Button":
				case "Toggle":
				case "Slider":
				case "InputField":
				case "Dropdown":
				case "ScrollRect":
				case "TMP_InputField":
				case "TMP_Dropdown":
					break;
				}
				if (_signatureBuf.Length > 0)
				{
					_signatureBuf.Append(',');
				}
				_signatureBuf.Append(text);
			}
			_componentBuf.Clear();
			if (_signatureBuf.Length <= 0)
			{
				return null;
			}
			return _signatureBuf.ToString();
		}

		private GameObject RaycastUI(Vector2 screenPos)
		{
			bool isWorldHit;
			return RaycastWithKind(screenPos, out isWorldHit);
		}

		private GameObject RaycastWithKind(Vector2 screenPos, out bool isWorldHit)
		{
			isWorldHit = false;
			EventSystem current = EventSystem.current;
			if (current == null)
			{
				return null;
			}
			int instanceID = current.GetInstanceID();
			if (_raycastPointerData == null || _raycastPointerEventSystemId != instanceID)
			{
				_raycastPointerData = new PointerEventData(current);
				_raycastPointerEventSystemId = instanceID;
			}
			_raycastPointerData.position = screenPos;
			_raycastBuf.Clear();
			current.RaycastAll(_raycastPointerData, _raycastBuf);
			if (_raycastBuf.Count == 0)
			{
				return null;
			}
			RaycastResult raycastResult = _raycastBuf[0];
			GameObject gameObject = raycastResult.gameObject;
			if (raycastResult.module != null)
			{
				string text = raycastResult.module.GetType().Name;
				if (text == "PhysicsRaycaster" || text == "Physics2DRaycaster")
				{
					isWorldHit = true;
				}
			}
			if (!isWorldHit)
			{
				GameObject eventHandler = ExecuteEvents.GetEventHandler<IPointerClickHandler>(gameObject);
				if (eventHandler != null)
				{
					return eventHandler;
				}
				GameObject eventHandler2 = ExecuteEvents.GetEventHandler<IPointerDownHandler>(gameObject);
				if (eventHandler2 != null)
				{
					return eventHandler2;
				}
				GameObject eventHandler3 = ExecuteEvents.GetEventHandler<IPointerUpHandler>(gameObject);
				if (eventHandler3 != null)
				{
					return eventHandler3;
				}
				Selectable selectable = FindComponentInParents<Selectable>(gameObject);
				if (selectable != null)
				{
					return selectable.gameObject;
				}
				GameObject eventHandler4 = ExecuteEvents.GetEventHandler<IBeginDragHandler>(gameObject);
				if (eventHandler4 != null)
				{
					return eventHandler4;
				}
			}
			else
			{
				GameObject eventHandler5 = ExecuteEvents.GetEventHandler<IPointerClickHandler>(gameObject);
				if (eventHandler5 != null)
				{
					return eventHandler5;
				}
			}
			return gameObject;
		}

		private static T FindComponentInParents<T>(GameObject go) where T : UnityEngine.Component
		{
			if (go == null)
			{
				return null;
			}
			Transform parent = go.transform;
			while (parent != null)
			{
				T component = parent.GetComponent<T>();
				if (component != null)
				{
					return component;
				}
				parent = parent.parent;
			}
			return null;
		}

		private string GetUIPath(GameObject go)
		{
			if (go == null)
			{
				return null;
			}
			_pathPartsBuf.Clear();
			Transform parent = go.transform;
			while (parent != null)
			{
				string text = parent.name;
				if (parent.parent != null)
				{
					int num = 0;
					int num2 = -1;
					for (int i = 0; i < parent.parent.childCount; i++)
					{
						Transform child = parent.parent.GetChild(i);
						if (child.name == text)
						{
							if (child == parent)
							{
								num2 = num;
							}
							num++;
						}
					}
					if (num > 1)
					{
						text = $"{text}[{num2}]";
					}
				}
				_pathPartsBuf.Add(text);
				if ((parent.GetComponent<Canvas>() != null && parent.parent == null) || parent.parent == null)
				{
					break;
				}
				parent = parent.parent;
			}
			_pathPartsBuf.Reverse();
			string result = string.Join("/", _pathPartsBuf);
			_pathPartsBuf.Clear();
			return result;
		}
	}
}
