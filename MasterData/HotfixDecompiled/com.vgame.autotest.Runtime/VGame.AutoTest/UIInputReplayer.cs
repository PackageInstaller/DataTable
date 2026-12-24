namespace VGame.AutoTest
{
	public static class UIInputReplayer
	{
		private class ActivePointer
		{
			public GameObject DragTarget;

			public PointerEventData DragPointer;

			public GameObject DragPressTarget;

			public GameObject PressTarget;

			public PointerEventData PressPointer;

			public float LastDragMoveTime;

			public Vector2 LastDragMovePos;

			public bool IsGuidedSlide;

			public Vector2 GuideStartPos;

			public Vector2 GuideDir;
		}

		private static readonly Regex s_indexedSegment = new Regex("^(.+)\\[(\\d+)\\]$");

		private const float GuidedSlideForceDistance = 160f;

		private static Type s_guidedBaseType;

		private static Type s_guidedSlideType;

		private static bool s_guidedSlideTypeResolved;

		private static float s_lastGuidedSlideRealtime = -1f;

		private const float GuidedSlideDebounceSeconds = 1f;

		private static readonly Dictionary<int, ActivePointer> s_pointers = new Dictionary<int, ActivePointer>(8);

		private static readonly List<RaycastResult> s_raycastBuf = new List<RaycastResult>(8);

		private static readonly Stack<PointerEventData> s_pointerPool = new Stack<PointerEventData>(8);

		private static int s_lastSceneHandle = -1;

		private static int s_lastEventSystemInstanceId;

		private static bool s_keyboardNoEventSystemWarned;

		private static bool s_orientationFlip;

		private static readonly Dictionary<string, float> s_targetFirstFail = new Dictionary<string, float>(8);

		private static readonly HashSet<string> s_targetCascadeWarned = new HashSet<string>();

		private const float SKIP_CASCADE_TIMEOUT = 5f;

		private static readonly HashSet<string> s_waitForInteractableWarned = new HashSet<string>();

		private static Type s_tmpInputFieldType;

		private static PropertyInfo s_tmpTextProp;

		private static FieldInfo s_tmpOnEndEditField;

		private static FieldInfo s_tmpOnSubmitField;

		private static bool s_tmpReflectionResolved;

		public static int s_handlerExceptionCount;

		private static readonly List<string> s_handlerExceptionMessages = new List<string>(8);

		private static readonly string[] s_quitMessageBoxKeywords = new string[16]
		{
			"退出", "断开", "断线", "掉线", "连接已断开", "重新连接", "重连", "登出", "退出登录", "重新登录",
			"返回登录", "重新进入", "被顶", "顶号", "踢下线", "已在其他"
		};

		private static readonly HashSet<string> s_metaReservedKeys = new HashSet<string>
		{
			"action", "target", "w", "h", "dpi", "orient", "safeX", "safeY", "safeW", "safeH",
			"platform", "timeScale"
		};

		private static void RememberTargetFailure(string targetPath)
		{
			if (!string.IsNullOrEmpty(targetPath) && !s_targetFirstFail.ContainsKey(targetPath))
			{
				s_targetFirstFail[targetPath] = Time.realtimeSinceStartup;
			}
		}

		private static bool ShouldSkipMissingTargetCascade(string targetPath)
		{
			if (IsCriticalDialogueNode(targetPath))
			{
				return false;
			}
			if (!IsTopLevelPanelReady(targetPath))
			{
				return false;
			}
			if (HasSkipCascadeFired(targetPath))
			{
				return true;
			}
			RememberTargetFailure(targetPath);
			return false;
		}

		private static bool IsCriticalDialogueNode(string targetPath)
		{
			if (string.IsNullOrEmpty(targetPath))
			{
				return false;
			}
			if (targetPath.IndexOf(AutoTestProjectHooks.DialoguePanelName, StringComparison.Ordinal) < 0)
			{
				return false;
			}
			int num = targetPath.LastIndexOf('/');
			if (!(((num >= 0) ? targetPath.Substring(num + 1) : targetPath) == "Click"))
			{
				return AutoTestProjectHooks.IsDialogueChoicePath(targetPath);
			}
			return true;
		}

		private static bool IsDialogueBranchOption(string segment)
		{
			if (!string.IsNullOrEmpty(segment))
			{
				return segment.StartsWith(AutoTestProjectHooks.DialogueOptionMarker, StringComparison.Ordinal);
			}
			return false;
		}

		internal static bool IsTopLevelPanelReady(string targetPath)
		{
			if (string.IsNullOrEmpty(targetPath))
			{
				return true;
			}
			string[] array = targetPath.Split('/');
			for (int i = 0; i < array.Length - 1; i++)
			{
				if (array[i].StartsWith("Layer", StringComparison.Ordinal))
				{
					GameObject gameObject = GameObject.Find(string.Join("/", array, 0, i + 2));
					if (gameObject != null)
					{
						return gameObject.activeInHierarchy;
					}
					return false;
				}
			}
			return true;
		}

		private static void ClearTargetFailureMemo(string targetPath)
		{
			if (s_targetFirstFail.Count != 0)
			{
				s_targetFirstFail.Remove(targetPath);
				s_targetCascadeWarned.Remove(targetPath);
			}
		}

		private static bool HasSkipCascadeFired(string targetPath)
		{
			if (string.IsNullOrEmpty(targetPath))
			{
				return false;
			}
			if (!s_targetFirstFail.TryGetValue(targetPath, out var value))
			{
				return false;
			}
			if (Time.realtimeSinceStartup - value < 5f)
			{
				return false;
			}
			if (s_targetCascadeWarned.Add(targetPath))
			{
				AutoTestLog.Warn($"Skip-cascade fired for '{targetPath}' — target missing for >{5f}s, " + "subsequent events for this target will be auto-skipped to avoid replay-wide stall. Verify the UI path still exists in the current build.");
			}
			return true;
		}

		public static void ResetSessionState()
		{
			s_pointers.Clear();
			s_targetFirstFail.Clear();
			s_targetCascadeWarned.Clear();
			s_waitForInteractableWarned.Clear();
			s_lastSceneHandle = -1;
			s_lastEventSystemInstanceId = 0;
			s_orientationFlip = false;
			s_keyboardNoEventSystemWarned = false;
			s_handlerExceptionCount = 0;
			s_handlerExceptionMessages?.Clear();
			s_lastGuidedSlideRealtime = -1f;
		}

		public static bool Replay(Dictionary<string, object> payload, int index = -1, bool synthesizePointerClick = true)
		{
			try
			{
				return ReplayInner(payload, index, synthesizePointerClick);
			}
			catch (Exception ex)
			{
				s_handlerExceptionCount++;
				string text = ((payload == null || !payload.TryGetValue("action", out var value)) ? "?" : value?.ToString());
				string text2 = ((payload == null || !payload.TryGetValue("target", out var value2)) ? "?" : value2?.ToString());
				AutoTestLog.Error($"idx {index}: Handler threw during '{text}' @ '{text2}': {ex}");
				if (s_handlerExceptionMessages.Count < 50)
				{
					Exception ex2 = ex;
					while (ex2.InnerException != null)
					{
						ex2 = ex2.InnerException;
					}
					s_handlerExceptionMessages.Add($"idx {index}: Handler threw on '{text}' @ '{text2}': {ex2.GetType().Name}: {ex2.Message}");
				}
				return true;
			}
		}

		public static void DrainHandlerExceptions(List<string> destination)
		{
			if (destination != null && s_handlerExceptionMessages.Count != 0)
			{
				destination.AddRange(s_handlerExceptionMessages);
				s_handlerExceptionMessages.Clear();
			}
		}

		private static bool ShouldWaitForInteractable(Dictionary<string, object> payload)
		{
			if (payload == null || !payload.TryGetValue("waitForInteractable", out var value) || value == null)
			{
				return false;
			}
			if (value is bool)
			{
				return (bool)value;
			}
			try
			{
				return Convert.ToBoolean(value);
			}
			catch
			{
				return false;
			}
		}

		private static void NoteWaitingForInteractable(string targetPath)
		{
			string text = targetPath ?? "(unknown target)";
			if (s_waitForInteractableWarned.Add(text))
			{
				AutoTestLog.Info("Target '" + text + "' is not ready for interaction — honoring waitForInteractable and continuing retry.");
			}
		}

		private static bool ReplayInner(Dictionary<string, object> payload, int index = -1, bool synthesizePointerClick = true)
		{
			if (payload == null)
			{
				return false;
			}
			string text = (payload.TryGetValue("action", out var value) ? value.ToString() : null);
			string text2 = (payload.TryGetValue("target", out var value2) ? value2.ToString() : null);
			bool flag = ShouldWaitForInteractable(payload);
			if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(text2))
			{
				return false;
			}
			DropPointersOnSceneChange();
			DropPooledPointersOnEventSystemChange();
			switch (text)
			{
			case "ui_text_input":
			{
				string text3 = ((!payload.TryGetValue("text", out var value8)) ? "" : value8?.ToString());
				return SimulateTextInput(text2, text3 ?? "");
			}
			case "ui_key":
				return SimulateKey(text2, payload);
			case "ui_meta":
				CompareEnvironment(payload);
				return true;
			case "ui_timescale":
			{
				if (payload.TryGetValue("timeScale", out var value9) && value9 != null)
				{
					float num2;
					try
					{
						num2 = Convert.ToSingle(value9);
					}
					catch
					{
						num2 = 1f;
					}
					float timeScale = Time.timeScale;
					if (Mathf.Abs(num2 - timeScale) > 0.1f)
					{
						AutoTestLog.Warn($"Recorded timeScale change to {num2:F2}, current is {timeScale:F2} — replay clock will diverge from recording.");
					}
				}
				return true;
			}
			default:
			{
				Vector2 screenPos = ResolveScreenPosition(payload);
				string expectedText = ((!payload.TryGetValue("text", out var value3)) ? null : value3?.ToString());
				string expectedComps = ((!payload.TryGetValue("comps", out var value4)) ? null : value4?.ToString());
				int num = (payload.TryGetValue("ptr", out var value5) ? Convert.ToInt32(value5) : 0);
				PointerEventData.InputButton button = ParseButton(payload);
				bool flag2 = payload.TryGetValue("world", out var value6) && Convert.ToBoolean(value6);
				if ((text == "ui_drag_move" || text == "ui_drag_end") && s_pointers.TryGetValue(num, out var value7) && value7 != null && value7.DragPointer != null && value7.DragTarget != null)
				{
					if (!(text == "ui_drag_move"))
					{
						return SimulateDragEnd(null, screenPos, num, button);
					}
					return SimulateDragMove(null, screenPos, num, button);
				}
				switch (text)
				{
				case "ui_drag_begin":
				case "ui_drag_move":
				case "ui_drag_end":
					if (IsGuidedInteractionSlide(text2))
					{
						return TryReplayGuidedInteractionDirect(text);
					}
					break;
				}
				GameObject gameObject = FindUIByPath(text2, screenPos, expectedText, expectedComps);
				if (gameObject == null && IsLikelyDynamicUI(text2))
				{
					Canvas.ForceUpdateCanvases();
					gameObject = FindUIByPath(text2, screenPos, expectedText, expectedComps);
				}
				if (gameObject == null && text == "ui_click")
				{
					gameObject = TryResolveActiveSiblingView(text2, expectedText);
				}
				if (gameObject == null)
				{
					if (flag)
					{
						NoteWaitingForInteractable(text2);
						return false;
					}
					switch (text)
					{
					case "ui_drag_begin":
					case "ui_drag_move":
					case "ui_drag_end":
						if (IsBlockerLayer(text2))
						{
							AutoTestLog.Info("Blocker layer '" + text2 + "' has no drag receiver and is inactive — skipping '" + text + "' as no-op.");
							return true;
						}
						break;
					}
					return ShouldSkipMissingTargetCascade(text2);
				}
				if (!gameObject.activeSelf)
				{
					if (flag)
					{
						NoteWaitingForInteractable(text2);
						return false;
					}
					AutoTestLog.Warn($"idx {index}: target '{text2}' is inactive — activating before replay ('{text}').");
					gameObject.SetActive(value: true);
				}
				if (flag2 && TryReprojectWorldHit(gameObject, out var screenPos2))
				{
					screenPos = screenPos2;
				}
				switch (text)
				{
				case "ui_click":
				case "ui_pointer_down":
				case "ui_drag_begin":
				case "ui_scroll":
				case "ui_drag_move":
					if (IsTargetInteractable(gameObject, flag2))
					{
						break;
					}
					if (text == "ui_click")
					{
						GameObject gameObject2 = TryResolveActiveSiblingView(text2, expectedText);
						if (gameObject2 != null && IsTargetInteractable(gameObject2, isWorldHit: false))
						{
							ClearTargetFailureMemo(text2);
							return SimulateClick(gameObject2, GetButtonScreenCenter(gameObject2), button);
						}
					}
					if (flag)
					{
						NoteWaitingForInteractable(text2);
						return false;
					}
					if (text == "ui_click" && IsBlockerLayer(text2))
					{
						if (TryClickTopmostInteractableAt(screenPos, text2))
						{
							return true;
						}
						AutoTestLog.Info("Blocker layer '" + text2 + "' inactive and no interactable target under recorded position — skipping as no-op.");
						return true;
					}
					if ((text == "ui_drag_begin" || text == "ui_drag_move") && IsBlockerLayer(text2))
					{
						AutoTestLog.Info("Blocker layer '" + text2 + "' not interactable and has no drag receiver — skipping '" + text + "' as no-op.");
						return true;
					}
					if (ShouldSkipMissingTargetCascade(text2))
					{
						AutoTestLog.Info($"Target '{text2}' present but not interactable after >{5f}s of retries — skipping '{text}' as no-op.");
						return true;
					}
					return false;
				}
				ClearTargetFailureMemo(text2);
				if (text == "ui_click" && IsQuitLikeMessageBox(gameObject))
				{
					AutoTestLog.Info("Quit-like MessageBox detected — skipping click on '" + text2 + "' as no-op (preserving game state).");
					return true;
				}
				switch (text)
				{
				case "ui_click":
					return SimulateClick(gameObject, screenPos, button);
				case "ui_pointer_down":
					return SimulatePointerDown(gameObject, screenPos, num, button);
				case "ui_pointer_up":
					return SimulatePointerUp(gameObject, screenPos, num, button, synthesizePointerClick);
				case "ui_drag_begin":
					return SimulateDragBegin(gameObject, screenPos, num, button);
				case "ui_drag_move":
					return SimulateDragMove(gameObject, screenPos, num, button);
				case "ui_drag_end":
					return SimulateDragEnd(gameObject, screenPos, num, button);
				case "ui_scroll":
					return SimulateScroll(gameObject, screenPos, payload);
				default:
					AutoTestLog.Warn("Unknown UI action: " + text);
					return false;
				}
			}
			}
		}

		private static Vector2 ResolveScreenPosition(Dictionary<string, object> payload)
		{
			if (payload.TryGetValue("sx", out var value) && payload.TryGetValue("sy", out var value2))
			{
				float num = Convert.ToSingle(value);
				float num2 = Convert.ToSingle(value2);
				if (s_orientationFlip)
				{
					num = 1f - num;
					num2 = 1f - num2;
				}
				Rect safeArea = Screen.safeArea;
				return new Vector2(safeArea.x + num * safeArea.width, safeArea.y + num2 * safeArea.height);
			}
			float num3 = (payload.TryGetValue("vx", out var value3) ? Convert.ToSingle(value3) : 0.5f);
			float num4 = (payload.TryGetValue("vy", out var value4) ? Convert.ToSingle(value4) : 0.5f);
			if (s_orientationFlip)
			{
				num3 = 1f - num3;
				num4 = 1f - num4;
			}
			return new Vector2(num3 * (float)Screen.width, num4 * (float)Screen.height);
		}

		private static PointerEventData.InputButton ParseButton(Dictionary<string, object> payload)
		{
			if (!payload.TryGetValue("button", out var value) || value == null)
			{
				return PointerEventData.InputButton.Left;
			}
			string text = value.ToString();
			if (text == "right")
			{
				return PointerEventData.InputButton.Right;
			}
			if (text == "middle")
			{
				return PointerEventData.InputButton.Middle;
			}
			return PointerEventData.InputButton.Left;
		}

		private static bool IsLikelyDynamicUI(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return false;
			}
			if (!path.Contains("Dropdown List") && !path.Contains("Popup") && !path.Contains("Blocker") && !path.Contains("Viewport/Content") && !path.Contains("Cutscenes"))
			{
				return path.Contains("GuidedInteraction");
			}
			return true;
		}

		private static ActivePointer GetOrCreatePointer(int pointerId)
		{
			if (!s_pointers.TryGetValue(pointerId, out var value))
			{
				value = new ActivePointer();
				s_pointers[pointerId] = value;
			}
			return value;
		}

		private static void DropPointersOnSceneChange()
		{
			int handle = SceneManager.GetActiveScene().handle;
			if (handle != s_lastSceneHandle)
			{
				if (s_lastSceneHandle != -1 && s_pointers.Count > 0)
				{
					AutoTestLog.Info($"Scene change during replay — dropping {s_pointers.Count} stale pointer(s).");
					s_pointers.Clear();
				}
				s_lastSceneHandle = handle;
			}
		}

		private static void DropPooledPointersOnEventSystemChange()
		{
			EventSystem current = EventSystem.current;
			int num = ((current != null) ? current.GetInstanceID() : 0);
			if (num == s_lastEventSystemInstanceId)
			{
				return;
			}
			if (s_lastEventSystemInstanceId != 0)
			{
				if (s_pointerPool.Count > 0)
				{
					AutoTestLog.Info($"EventSystem changed — dropping {s_pointerPool.Count} pooled PointerEventData.");
					s_pointerPool.Clear();
				}
				if (s_pointers.Count > 0)
				{
					AutoTestLog.Info($"EventSystem changed — dropping {s_pointers.Count} in-flight ActivePointer(s).");
					s_pointers.Clear();
				}
			}
			s_lastEventSystemInstanceId = num;
		}

		public static bool ClickResolvedTarget(GameObject target)
		{
			if (target == null || !target.activeInHierarchy)
			{
				return false;
			}
			Vector2 buttonScreenCenter = GetButtonScreenCenter(target);
			return SimulateClick(target, buttonScreenCenter, PointerEventData.InputButton.Left);
		}

		public static GameObject ResolveUITargetForDrain(string path, Dictionary<string, object> payload, string expectedText, string expectedComps)
		{
			Vector2 screenPos = ((payload != null) ? ResolveScreenPosition(payload) : Vector2.zero);
			return FindUIByPath(path, screenPos, expectedText, expectedComps);
		}

		private static bool SimulateClick(GameObject target, Vector2 screenPos, PointerEventData.InputButton button)
		{
			GameObject gameObject = ResolvePointerHandlerTarget(target, ExecuteEvents.pointerDownHandler);
			GameObject target2 = ResolvePointerHandlerTarget(target, ExecuteEvents.pointerUpHandler);
			GameObject gameObject2 = ResolvePointerHandlerTarget(target, ExecuteEvents.pointerClickHandler);
			PointerEventData pointerEventData = RentPooledPointer(screenPos, button);
			try
			{
				pointerEventData.pointerPress = gameObject;
				pointerEventData.rawPointerPress = gameObject;
				ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerDownHandler);
				ExecuteEvents.Execute(target2, pointerEventData, ExecuteEvents.pointerUpHandler);
				if (!ExecuteEvents.Execute(gameObject2, pointerEventData, ExecuteEvents.pointerClickHandler) && button == PointerEventData.InputButton.Left)
				{
					Button componentInParent = ((gameObject2 != null) ? gameObject2 : target).GetComponentInParent<Button>();
					if (componentInParent != null && componentInParent.interactable)
					{
						componentInParent.onClick.Invoke();
					}
				}
				return true;
			}
			finally
			{
				ReturnPooledPointer(pointerEventData);
			}
		}

		private static GameObject ResolvePointerHandlerTarget<T>(GameObject target, ExecuteEvents.EventFunction<T> _) where T : IEventSystemHandler
		{
			if (target == null)
			{
				return null;
			}
			GameObject eventHandler = ExecuteEvents.GetEventHandler<T>(target);
			if (!(eventHandler != null))
			{
				return target;
			}
			return eventHandler;
		}

		private static bool SimulatePointerDown(GameObject target, Vector2 screenPos, int pointerId, PointerEventData.InputButton button)
		{
			GameObject gameObject = ResolvePointerHandlerTarget(target, ExecuteEvents.pointerDownHandler);
			PointerEventData pointerEventData = CreatePointerEventData(screenPos, button);
			pointerEventData.pointerPress = gameObject;
			pointerEventData.rawPointerPress = gameObject;
			ActivePointer orCreatePointer = GetOrCreatePointer(pointerId);
			orCreatePointer.PressTarget = gameObject;
			orCreatePointer.PressPointer = pointerEventData;
			ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerDownHandler);
			return true;
		}

		private static bool SimulatePointerUp(GameObject target, Vector2 screenPos, int pointerId, PointerEventData.InputButton button, bool synthesizePointerClick = true)
		{
			ActivePointer activePointer = (s_pointers.TryGetValue(pointerId, out var value) ? value : null);
			bool flag = activePointer?.PressPointer == null;
			PointerEventData pointerEventData = activePointer?.PressPointer ?? RentPooledPointer(screenPos, button);
			pointerEventData.position = screenPos;
			GameObject gameObject = activePointer?.PressTarget ?? ResolvePointerHandlerTarget(target, ExecuteEvents.pointerUpHandler);
			if (pointerEventData.pointerPress == null)
			{
				pointerEventData.pointerPress = gameObject;
				pointerEventData.rawPointerPress = gameObject;
			}
			try
			{
				ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerUpHandler);
				if (synthesizePointerClick)
				{
					ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerClickHandler);
				}
				return true;
			}
			finally
			{
				if (activePointer != null)
				{
					activePointer.PressTarget = null;
					activePointer.PressPointer = null;
					if (activePointer.DragTarget == null && activePointer.DragPointer == null)
					{
						s_pointers.Remove(pointerId);
					}
				}
				if (flag)
				{
					ReturnPooledPointer(pointerEventData);
				}
			}
		}

		private static bool SimulateDragBegin(GameObject target, Vector2 screenPos, int pointerId, PointerEventData.InputButton button)
		{
			GameObject gameObject = ExecuteEvents.GetEventHandler<IDragHandler>(target) ?? target;
			PointerEventData pointerEventData = CreatePointerEventData(screenPos, button);
			pointerEventData.pointerDrag = gameObject;
			pointerEventData.dragging = true;
			pointerEventData.pressPosition = screenPos;
			SetEventCamera(pointerEventData, gameObject);
			ActivePointer orCreatePointer = GetOrCreatePointer(pointerId);
			orCreatePointer.DragTarget = gameObject;
			orCreatePointer.DragPointer = pointerEventData;
			orCreatePointer.DragPressTarget = ((gameObject != target) ? target : null);
			orCreatePointer.LastDragMoveTime = Time.realtimeSinceStartup;
			orCreatePointer.LastDragMovePos = screenPos;
			orCreatePointer.IsGuidedSlide = IsGuidedInteractionSlide(GetHierarchyPath(target));
			orCreatePointer.GuideStartPos = screenPos;
			orCreatePointer.GuideDir = Vector2.zero;
			ExecuteEvents.Execute(target, pointerEventData, ExecuteEvents.pointerDownHandler);
			ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.beginDragHandler);
			ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.dragHandler);
			return true;
		}

		private static bool SimulateDragMove(GameObject target, Vector2 screenPos, int pointerId, PointerEventData.InputButton button)
		{
			ActivePointer activePointer = (s_pointers.TryGetValue(pointerId, out var value) ? value : null);
			if (activePointer == null || activePointer.DragPointer == null || activePointer.DragTarget == null)
			{
				return SimulateDragBegin(target, screenPos, pointerId, button);
			}
			PointerEventData dragPointer = activePointer.DragPointer;
			Vector2 vector = (activePointer.IsGuidedSlide ? ApplyGuidedSlideOvershoot(activePointer, screenPos) : screenPos);
			Vector2 position = dragPointer.position;
			dragPointer.delta = vector - position;
			dragPointer.position = vector;
			try
			{
				ExecuteEvents.Execute(activePointer.DragTarget, dragPointer, ExecuteEvents.dragHandler);
				return true;
			}
			finally
			{
				activePointer.LastDragMoveTime = Time.realtimeSinceStartup;
				activePointer.LastDragMovePos = screenPos;
			}
		}

		private static bool SimulateDragEnd(GameObject target, Vector2 screenPos, int pointerId, PointerEventData.InputButton button)
		{
			ActivePointer activePointer = (s_pointers.TryGetValue(pointerId, out var value) ? value : null);
			bool flag = activePointer?.DragPointer == null;
			PointerEventData pointerEventData = activePointer?.DragPointer ?? RentPooledPointer(screenPos, button);
			GameObject gameObject = activePointer?.DragTarget ?? target;
			if (flag)
			{
				SetEventCamera(pointerEventData, gameObject);
			}
			try
			{
				if (activePointer != null && activePointer.LastDragMoveTime > 0f && activePointer.DragPointer != null)
				{
					float num = Mathf.Max(0.001f, Time.realtimeSinceStartup - activePointer.LastDragMoveTime);
					Vector2 delta = (screenPos - activePointer.LastDragMovePos) * Mathf.Min(0.016f / num, 4f);
					pointerEventData.delta = delta;
					pointerEventData.position = screenPos;
					ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.dragHandler);
				}
				Vector2 vector = ((activePointer != null && activePointer.IsGuidedSlide) ? ApplyGuidedSlideOvershoot(activePointer, screenPos) : screenPos);
				pointerEventData.delta = vector - pointerEventData.position;
				pointerEventData.position = vector;
				pointerEventData.dragging = false;
				ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.dragHandler);
				ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.endDragHandler);
				ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerUpHandler);
				if (activePointer != null && activePointer.DragPressTarget != null && activePointer.DragPressTarget != gameObject)
				{
					ExecuteEvents.Execute(activePointer.DragPressTarget, pointerEventData, ExecuteEvents.pointerUpHandler);
				}
				return true;
			}
			finally
			{
				if (activePointer != null)
				{
					activePointer.DragTarget = null;
					activePointer.DragPointer = null;
					activePointer.DragPressTarget = null;
					activePointer.LastDragMoveTime = 0f;
					activePointer.IsGuidedSlide = false;
					activePointer.GuideDir = Vector2.zero;
					if (activePointer.PressTarget == null && activePointer.PressPointer == null)
					{
						s_pointers.Remove(pointerId);
					}
				}
				if (flag)
				{
					ReturnPooledPointer(pointerEventData);
				}
			}
		}

		private static bool SimulateScroll(GameObject target, Vector2 screenPos, Dictionary<string, object> payload)
		{
			float x = (payload.TryGetValue("scrollX", out var value) ? Convert.ToSingle(value) : 0f);
			float y = (payload.TryGetValue("scrollY", out var value2) ? Convert.ToSingle(value2) : 0f);
			PointerEventData pointerEventData = RentPooledPointer(screenPos, PointerEventData.InputButton.Left);
			try
			{
				pointerEventData.scrollDelta = new Vector2(x, y);
				SetEventCamera(pointerEventData, target);
				GameObject gameObject = ExecuteEvents.GetEventHandler<IScrollHandler>(target);
				if (gameObject == null)
				{
					gameObject = target;
				}
				return ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.scrollHandler);
			}
			finally
			{
				ReturnPooledPointer(pointerEventData);
			}
		}

		private static PointerEventData CreatePointerEventData(Vector2 screenPos, PointerEventData.InputButton button)
		{
			return new PointerEventData(EventSystem.current)
			{
				position = screenPos,
				pressPosition = screenPos,
				button = button
			};
		}

		private static void SetEventCamera(PointerEventData pointerData, GameObject target)
		{
			if (target == null)
			{
				return;
			}
			Canvas componentInParent = target.GetComponentInParent<Canvas>();
			if (!(componentInParent == null))
			{
				BaseRaycaster component = componentInParent.rootCanvas.GetComponent<BaseRaycaster>();
				if (!(component == null))
				{
					RaycastResult pointerPressRaycast = (pointerData.pointerCurrentRaycast = new RaycastResult
					{
						gameObject = target,
						module = component,
						screenPosition = pointerData.position
					});
					pointerData.pointerPressRaycast = pointerPressRaycast;
				}
			}
		}

		private static PointerEventData RentPooledPointer(Vector2 screenPos, PointerEventData.InputButton button)
		{
			PointerEventData pointerEventData;
			if (s_pointerPool.Count > 0)
			{
				pointerEventData = s_pointerPool.Pop();
				pointerEventData.position = screenPos;
				pointerEventData.pressPosition = screenPos;
				pointerEventData.delta = Vector2.zero;
				pointerEventData.scrollDelta = Vector2.zero;
				pointerEventData.button = button;
				pointerEventData.pointerPress = null;
				pointerEventData.rawPointerPress = null;
				pointerEventData.pointerDrag = null;
				pointerEventData.dragging = false;
				pointerEventData.pointerEnter = null;
				pointerEventData.eligibleForClick = true;
				pointerEventData.useDragThreshold = true;
			}
			else
			{
				pointerEventData = new PointerEventData(EventSystem.current)
				{
					position = screenPos,
					pressPosition = screenPos,
					button = button
				};
			}
			return pointerEventData;
		}

		private static void ReturnPooledPointer(PointerEventData ped)
		{
			if (ped != null && s_pointerPool.Count < 8)
			{
				s_pointerPool.Push(ped);
			}
		}

		private static bool TryReprojectWorldHit(GameObject target, out Vector2 screenPos)
		{
			screenPos = default;
			if (target == null)
			{
				return false;
			}
			Camera camera = Camera.main;
			if (camera == null)
			{
				Camera[] allCameras = Camera.allCameras;
				for (int i = 0; i < allCameras.Length; i++)
				{
					if (allCameras[i] != null && allCameras[i].isActiveAndEnabled)
					{
						camera = allCameras[i];
						break;
					}
				}
			}
			if (camera == null)
			{
				return false;
			}
			Vector3 vector = camera.WorldToViewportPoint(target.transform.position);
			if (vector.z < 0f)
			{
				return false;
			}
			screenPos = new Vector2(vector.x * (float)Screen.width, vector.y * (float)Screen.height);
			return true;
		}

		private static bool IsTargetInteractable(GameObject target, bool isWorldHit)
		{
			return InteractabilityCheck.IsInteractable(target, isWorldHit);
		}

		private static bool IsGuidedInteractionSlide(string targetPath)
		{
			if (string.IsNullOrEmpty(targetPath))
			{
				return false;
			}
			if (targetPath.IndexOf("GuidedInteractionSlideButton", StringComparison.Ordinal) < 0)
			{
				return false;
			}
			int num = targetPath.LastIndexOf('/');
			return ((num >= 0) ? targetPath.Substring(num + 1) : targetPath).StartsWith("BtnShowImg", StringComparison.Ordinal);
		}

		private static Vector2 ApplyGuidedSlideOvershoot(ActivePointer ap, Vector2 screenPos)
		{
			Vector2 vector = screenPos - ap.GuideStartPos;
			float magnitude = vector.magnitude;
			if (magnitude < 0.5f)
			{
				return screenPos;
			}
			Vector2 vector2 = (ap.GuideDir = vector / magnitude);
			float num = Mathf.Max(magnitude, 160f);
			return ap.GuideStartPos + vector2 * num;
		}

		private static bool TryReplayGuidedInteractionDirect(string action)
		{
			if (s_lastGuidedSlideRealtime > 0f && Time.realtimeSinceStartup - s_lastGuidedSlideRealtime < 1f)
			{
				return true;
			}
			GameObject gameObject = FindLiveGuidedInteraction(out var isSlide, out var guideDir, out var requiredDistance);
			if (gameObject == null)
			{
				AutoTestLog.Info("Guided-interaction '" + action + "': no live GuidedInteractionComp* in scene — skipping as no-op.");
				return true;
			}
			Vector2 buttonScreenCenter = GetButtonScreenCenter(gameObject);
			PointerEventData pointerEventData = CreatePointerEventData(buttonScreenCenter, PointerEventData.InputButton.Left);
			pointerEventData.pressPosition = buttonScreenCenter;
			SetEventCamera(pointerEventData, gameObject);
			try
			{
				if (isSlide)
				{
					float num = Mathf.Max(requiredDistance * 1.6f, 160f);
					Vector2 vector = buttonScreenCenter + guideDir.normalized * num;
					pointerEventData.pointerDrag = gameObject;
					pointerEventData.position = buttonScreenCenter;
					ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerDownHandler);
					ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.beginDragHandler);
					pointerEventData.delta = vector - buttonScreenCenter;
					pointerEventData.position = vector;
					pointerEventData.dragging = true;
					ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.dragHandler);
					pointerEventData.dragging = false;
					ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.endDragHandler);
					ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerUpHandler);
					AutoTestLog.Info($"Guided-slide completed directly on '{GetHierarchyPath(gameObject)}' dir={guideDir} travel={num:F0}px (required={requiredDistance:F0}).");
				}
				else
				{
					ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerDownHandler);
					ExecuteEvents.Execute(gameObject, pointerEventData, ExecuteEvents.pointerUpHandler);
					AutoTestLog.Info("Guided-tap completed directly on '" + GetHierarchyPath(gameObject) + "'.");
				}
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("Guided-interaction direct dispatch threw: " + ex.Message);
			}
			s_lastGuidedSlideRealtime = Time.realtimeSinceStartup;
			return true;
		}

		private static GameObject FindLiveGuidedInteraction(out bool isSlide, out Vector2 guideDir, out float requiredDistance)
		{
			isSlide = false;
			guideDir = Vector2.left;
			requiredDistance = 100f;
			ResolveGuidedTypes(out var baseType, out var slideType);
			if (baseType == null)
			{
				return null;
			}
			UnityEngine.Object[] array = UnityEngine.Object.FindObjectsOfType(baseType);
			if (array == null || array.Length == 0)
			{
				return null;
			}
			UnityEngine.Component component = array[0] as UnityEngine.Component;
			if (component == null)
			{
				return null;
			}
			isSlide = slideType != null && slideType.IsInstanceOfType(component);
			if (isSlide)
			{
				float f = (component.transform.eulerAngles.z + 180f) * (MathF.PI / 180f);
				guideDir = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
				FieldInfo field = slideType.GetField("requiredDistance", BindingFlags.Instance | BindingFlags.Public);
				if (field != null)
				{
					try
					{
						requiredDistance = Convert.ToSingle(field.GetValue(component));
					}
					catch
					{
					}
				}
			}
			return component.gameObject;
		}

		private static void ResolveGuidedTypes(out Type baseType, out Type slideType)
		{
			if (!s_guidedSlideTypeResolved)
			{
				s_guidedSlideTypeResolved = true;
				Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
				foreach (Assembly assembly in assemblies)
				{
					try
					{
						if (s_guidedBaseType == null)
						{
							s_guidedBaseType = assembly.GetType("VGame.GuidedInteractionCompBase");
						}
						if (s_guidedSlideType == null)
						{
							s_guidedSlideType = assembly.GetType("VGame.GuidedInteractionCompSlideButton");
						}
					}
					catch
					{
					}
					if (s_guidedBaseType != null && s_guidedSlideType != null)
					{
						break;
					}
				}
			}
			baseType = s_guidedBaseType;
			slideType = s_guidedSlideType;
		}

		private static Vector2 GetButtonScreenCenter(GameObject go)
		{
			RectTransform rectTransform = go.transform as RectTransform;
			Canvas componentInParent = go.GetComponentInParent<Canvas>();
			Camera cam = null;
			if (componentInParent != null && componentInParent.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				cam = componentInParent.worldCamera;
			}
			if (rectTransform != null)
			{
				return RectTransformUtility.WorldToScreenPoint(cam, rectTransform.position);
			}
			return RectTransformUtility.WorldToScreenPoint(cam, go.transform.position);
		}

		private static bool IsQuitLikeMessageBox(GameObject target)
		{
			if (target == null)
			{
				return false;
			}
			string name = target.name;
			if (!(name == "Btn_Confirm") && !name.StartsWith("Btn_Confirm", StringComparison.Ordinal))
			{
				return false;
			}
			Transform transform = null;
			Transform transform2 = target.transform;
			while (transform2 != null)
			{
				if (transform2.name == "MessageBoxPanel" || transform2.name.StartsWith("MessageBoxPanel", StringComparison.Ordinal))
				{
					transform = transform2;
					break;
				}
				transform2 = transform2.parent;
			}
			if (transform == null)
			{
				return false;
			}
			string text = ReadMessageBoxContent(transform);
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			for (int i = 0; i < s_quitMessageBoxKeywords.Length; i++)
			{
				if (text.IndexOf(s_quitMessageBoxKeywords[i], StringComparison.Ordinal) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		private static string ReadMessageBoxContent(Transform panel)
		{
			Transform transform = FindChildByName(panel, "Txt_Tips");
			string text = ((transform != null) ? ReadAnyText(transform.gameObject) : null);
			if (!string.IsNullOrEmpty(text))
			{
				return text;
			}
			StringBuilder stringBuilder = new StringBuilder();
			UnityEngine.Component[] componentsInChildren = panel.GetComponentsInChildren<UnityEngine.Component>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				string value = ReadTextFromComponent(componentsInChildren[i]);
				if (!string.IsNullOrEmpty(value))
				{
					stringBuilder.Append(value);
					stringBuilder.Append('\n');
				}
			}
			return stringBuilder.ToString();
		}

		private static Transform FindChildByName(Transform root, string childName)
		{
			Transform[] componentsInChildren = root.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (componentsInChildren[i].name == childName)
				{
					return componentsInChildren[i];
				}
			}
			return null;
		}

		private static string ReadAnyText(GameObject go)
		{
			UnityEngine.Component[] components = go.GetComponents<UnityEngine.Component>();
			for (int i = 0; i < components.Length; i++)
			{
				string text = ReadTextFromComponent(components[i]);
				if (!string.IsNullOrEmpty(text))
				{
					return text;
				}
			}
			return null;
		}

		private static string ReadTextFromComponent(UnityEngine.Component c)
		{
			if (c == null)
			{
				return null;
			}
			Type type = c.GetType();
			string name = type.Name;
			if (!(name == "Text") && name.IndexOf("TextMeshPro", StringComparison.Ordinal) < 0 && name.IndexOf("TMP_Text", StringComparison.Ordinal) < 0)
			{
				return null;
			}
			PropertyInfo property = type.GetProperty("text", BindingFlags.Instance | BindingFlags.Public);
			if (property == null || property.PropertyType != typeof(string))
			{
				return null;
			}
			try
			{
				return property.GetValue(c) as string;
			}
			catch
			{
				return null;
			}
		}

		private static bool IsBlockerLayer(string targetPath)
		{
			if (string.IsNullOrEmpty(targetPath))
			{
				return false;
			}
			int num = targetPath.LastIndexOf('/');
			return AutoTestProjectHooks.IsBlockerName((num >= 0) ? targetPath.Substring(num + 1) : targetPath);
		}

		private static bool TryClickTopmostInteractableAt(Vector2 screenPos, string blockerPath)
		{
			EventSystem current = EventSystem.current;
			if (current == null)
			{
				return false;
			}
			PointerEventData eventData = new PointerEventData(current)
			{
				position = screenPos
			};
			List<RaycastResult> list = new List<RaycastResult>();
			current.RaycastAll(eventData, list);
			for (int i = 0; i < list.Count; i++)
			{
				GameObject gameObject = list[i].gameObject;
				if (!(gameObject == null) && !IsBlockerLayer(GetHierarchyPath(gameObject)) && InteractabilityCheck.IsInteractable(gameObject, isWorldHit: false) && !IsQuitLikeMessageBox(gameObject))
				{
					AutoTestLog.Info($"Blocker layer '{blockerPath}' inactive — passthrough click to topmost interactable '{GetHierarchyPath(gameObject)}' at {screenPos}.");
					return SimulateClick(gameObject, screenPos, PointerEventData.InputButton.Left);
				}
			}
			return false;
		}

		private static string GetHierarchyPath(GameObject go)
		{
			if (go == null)
			{
				return string.Empty;
			}
			StringBuilder stringBuilder = new StringBuilder(go.name);
			Transform parent = go.transform.parent;
			while (parent != null)
			{
				stringBuilder.Insert(0, parent.name + "/");
				parent = parent.parent;
			}
			return stringBuilder.ToString();
		}

		private static void CompareEnvironment(Dictionary<string, object> payload)
		{
			int num = TryInt(payload, "w", 0);
			int num2 = TryInt(payload, "h", 0);
			int num3 = TryInt(payload, "dpi", 0);
			string text = ((!payload.TryGetValue("orient", out var value)) ? null : value?.ToString());
			string text2 = ((!payload.TryGetValue("platform", out var value2)) ? null : value2?.ToString());
			int num4 = TryInt(payload, "safeW", 0);
			int num5 = TryInt(payload, "safeH", 0);
			int width = Screen.width;
			int height = Screen.height;
			float dpi = Screen.dpi;
			string text3 = Screen.orientation.ToString();
			string text4 = Application.platform.ToString();
			Rect safeArea = Screen.safeArea;
			List<string> list = new List<string>(4);
			float num6 = ((num2 > 0) ? ((float)num / (float)num2) : 0f);
			float num7 = ((height > 0) ? ((float)width / (float)height) : 0f);
			if (num6 > 0f && num7 > 0f && Mathf.Abs(num6 - num7) > 0.15f)
			{
				list.Add($"aspect {num6:F2}→{num7:F2}");
			}
			if (!string.IsNullOrEmpty(text) && text != text3)
			{
				list.Add("orient " + text + "→" + text3);
			}
			s_orientationFlip = IsOrientation180Flip(text, text3);
			if (s_orientationFlip)
			{
				list.Add("orient flip " + text + "→" + text3 + " (auto-mirroring sx/sy)");
			}
			if (num3 > 0 && dpi > 1f)
			{
				float num8 = dpi / (float)num3;
				if (num8 > 2f || num8 < 0.5f)
				{
					list.Add($"dpi {num3}→{dpi:F0}");
				}
			}
			if (!string.IsNullOrEmpty(text2) && text2 != text4)
			{
				list.Add("platform " + text2 + "→" + text4);
			}
			if (num4 > 0 && num5 > 0)
			{
				float num9 = (float)num4 / (float)Mathf.Max(1, num) * (float)num5 / (float)Mathf.Max(1, num2);
				float num10 = safeArea.width / (float)Mathf.Max(1, width) * safeArea.height / (float)Mathf.Max(1, height);
				if (Mathf.Abs(num9 - num10) > 0.05f)
				{
					list.Add("safeArea differs (notch/cutout)");
				}
			}
			if (payload.TryGetValue("timeScale", out var value3) && value3 != null)
			{
				float num11;
				try
				{
					num11 = Convert.ToSingle(value3);
				}
				catch
				{
					num11 = 1f;
				}
				float timeScale = Time.timeScale;
				if (Mathf.Abs(num11 - timeScale) > 0.1f)
				{
					list.Add($"timeScale {num11:F2}→{timeScale:F2}");
				}
			}
			if (list.Count > 0)
			{
				AutoTestLog.Warn("Recording environment differs from current device — replay may target wrong UI: " + string.Join(", ", list) + $". Recorded {num}x{num2}@{num3}dpi, current {width}x{height}@{dpi:F0}dpi.");
			}
			LogCustomMetadata(payload);
		}

		private static void LogCustomMetadata(Dictionary<string, object> payload)
		{
			if (payload == null || payload.Count == 0)
			{
				return;
			}
			StringBuilder stringBuilder = null;
			foreach (KeyValuePair<string, object> item in payload)
			{
				if (!s_metaReservedKeys.Contains(item.Key) && item.Value != null)
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder("Recording metadata: ");
					}
					else
					{
						stringBuilder.Append(", ");
					}
					stringBuilder.Append(item.Key).Append('=').Append(item.Value);
				}
			}
			if (stringBuilder != null)
			{
				AutoTestLog.Info(stringBuilder.ToString());
			}
		}

		private static int TryInt(Dictionary<string, object> payload, string key, int fallback)
		{
			if (!payload.TryGetValue(key, out var value) || value == null)
			{
				return fallback;
			}
			try
			{
				return Convert.ToInt32(value);
			}
			catch
			{
				return fallback;
			}
		}

		private static bool IsOrientation180Flip(string recorded, string current)
		{
			if (string.IsNullOrEmpty(recorded) || string.IsNullOrEmpty(current))
			{
				return false;
			}
			if ((!(recorded == "LandscapeLeft") || !(current == "LandscapeRight")) && (!(recorded == "LandscapeRight") || !(current == "LandscapeLeft")) && (!(recorded == "Portrait") || !(current == "PortraitUpsideDown")))
			{
				if (recorded == "PortraitUpsideDown")
				{
					return current == "Portrait";
				}
				return false;
			}
			return true;
		}

		private static bool SimulateKey(string targetPath, Dictionary<string, object> payload)
		{
			string text = ((!payload.TryGetValue("key", out var value)) ? null : value?.ToString());
			if (string.IsNullOrEmpty(text))
			{
				return false;
			}
			EventSystem current = EventSystem.current;
			if (current == null)
			{
				if (!s_keyboardNoEventSystemWarned)
				{
					s_keyboardNoEventSystemWarned = true;
					AutoTestLog.Warn("ui_key dispatched without an active EventSystem.current — keyboard events on this replay session will be silently skipped. Add an EventSystem to the replay scene.");
				}
				return true;
			}
			if (!string.IsNullOrEmpty(targetPath) && targetPath != "__keyboard__")
			{
				GameObject gameObject = FindUIByPath(targetPath, Vector2.zero, null, null);
				if (gameObject == null)
				{
					return ShouldSkipMissingTargetCascade(targetPath);
				}
				ClearTargetFailureMemo(targetPath);
				current.SetSelectedGameObject(gameObject);
			}
			GameObject currentSelectedGameObject = current.currentSelectedGameObject;
			BaseEventData eventData = new BaseEventData(current);
			switch (text)
			{
			case "Return":
			case "KeypadEnter":
			case "Space":
				if (currentSelectedGameObject != null)
				{
					ExecuteEvents.Execute(currentSelectedGameObject, eventData, ExecuteEvents.submitHandler);
				}
				else
				{
					ExecuteEvents.Execute(current.gameObject, eventData, ExecuteEvents.submitHandler);
				}
				return true;
			case "Escape":
				if (currentSelectedGameObject != null)
				{
					ExecuteEvents.Execute(currentSelectedGameObject, eventData, ExecuteEvents.cancelHandler);
				}
				else
				{
					ExecuteEvents.Execute(current.gameObject, eventData, ExecuteEvents.cancelHandler);
				}
				return true;
			case "Up":
			case "Down":
			case "Left":
			case "Right":
			{
				if (currentSelectedGameObject == null)
				{
					return true;
				}
				AxisEventData eventData2 = new AxisEventData(current)
				{
					moveDir = text switch
					{
						"Left" => MoveDirection.Left, 
						"Down" => MoveDirection.Down, 
						"Up" => MoveDirection.Up, 
						_ => MoveDirection.Right, 
					}
				};
				ExecuteEvents.Execute(currentSelectedGameObject, eventData2, ExecuteEvents.moveHandler);
				return true;
			}
			case "Tab":
			{
				if (currentSelectedGameObject == null)
				{
					return true;
				}
				bool flag = payload.TryGetValue("mods", out var value2) && value2 != null && value2.ToString().Contains("shift");
				Selectable component = currentSelectedGameObject.GetComponent<Selectable>();
				if (component != null)
				{
					Selectable selectable = (flag ? (component.FindSelectableOnLeft() ?? component.FindSelectableOnUp()) : (component.FindSelectableOnRight() ?? component.FindSelectableOnDown()));
					if (selectable != null)
					{
						current.SetSelectedGameObject(selectable.gameObject);
					}
				}
				return true;
			}
			case "Backspace":
			case "Delete":
				if (currentSelectedGameObject != null)
				{
					ExecuteEvents.Execute(currentSelectedGameObject, eventData, ExecuteEvents.submitHandler);
				}
				return true;
			default:
				AutoTestLog.Warn("ui_key: unhandled key '" + text + "'");
				return true;
			}
		}

		private static GameObject FindUIByPath(string path, Vector2 screenPos, string expectedText, string expectedComps)
		{
			GameObject gameObject = ResolveIndexedPath(path, expectedText);
			if (gameObject != null)
			{
				return gameObject;
			}
			GameObject gameObject2 = RaycastAndVerify(screenPos, path, expectedText);
			if (gameObject2 != null)
			{
				return gameObject2;
			}
			GameObject gameObject3 = FindByContentMatch(path, screenPos, expectedText, expectedComps);
			if (gameObject3 != null)
			{
				return gameObject3;
			}
			return null;
		}

		private static GameObject TryResolveActiveSiblingView(string path, string expectedText)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			string[] array = path.Split('/');
			for (int i = 1; i < array.Length - 1; i++)
			{
				string text = NameWithoutIndex(array[i]);
				if (!text.EndsWith("Parent", StringComparison.Ordinal))
				{
					continue;
				}
				string text2 = text.Substring(0, text.Length - "Parent".Length);
				if (text2.Length == 0 || StripCloneSuffix(NameWithoutIndex(array[i + 1])) != text2)
				{
					continue;
				}
				Transform transform = FindSceneRoot(array[0]);
				if (transform == null)
				{
					continue;
				}
				Transform transform2 = ResolveAncestorSegment(transform, array, i - 1);
				if (transform2 == null)
				{
					continue;
				}
				Transform transform3 = null;
				for (int j = 0; j < transform2.childCount; j++)
				{
					Transform child = transform2.GetChild(j);
					if (!(child.name == text) && child.childCount != 0)
					{
						Transform child2 = child.GetChild(0);
						if (!(child2 == null) && child2.gameObject.activeInHierarchy && InteractabilityCheck.IsInteractable(child2.gameObject, isWorldHit: false))
						{
							transform3 = child2;
							break;
						}
					}
				}
				if (!(transform3 == null))
				{
					Transform transform4 = ((array.Length > i + 2) ? ResolveFromSegments(transform3, array, i + 2, expectedText) : transform3);
					if (!(transform4 == null))
					{
						string text3 = StripCloneSuffix(NameWithoutIndex(transform3.name));
						AutoTestLog.Info("Sibling-view redirect: '" + text2 + "' in '" + text + "' is closed/inactive; '" + text3 + "' is interactable now — resolved '" + GetLeafName(path) + "' there instead.");
						return transform4.gameObject;
					}
				}
			}
			return null;
		}

		private static Transform ResolveAncestorSegment(Transform root, string[] parts, int uptoExclusive)
		{
			Transform transform = root;
			for (int i = 1; i <= uptoExclusive; i++)
			{
				transform = ResolveSegment(transform, parts[i]);
				if (transform == null)
				{
					return null;
				}
			}
			return transform;
		}

		private static string StripCloneSuffix(string name)
		{
			if (name == null || !name.EndsWith(" (Clone)", StringComparison.Ordinal))
			{
				return name;
			}
			return name.Substring(0, name.Length - " (Clone)".Length);
		}

		private static GameObject ResolveIndexedPath(string path, string expectedText = null)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			string[] array = path.Split('/');
			if (array.Length == 0)
			{
				return null;
			}
			Transform transform = FindSceneRoot(array[0]);
			if (transform == null)
			{
				return null;
			}
			Transform transform2 = ResolveFromSegments(transform, array, 1, expectedText);
			if (!(transform2 != null))
			{
				return null;
			}
			return transform2.gameObject;
		}

		private static Transform ResolveFromSegments(Transform parent, string[] parts, int startIndex, string expectedText = null)
		{
			if (startIndex >= parts.Length)
			{
				return parent;
			}
			for (int i = startIndex; i < parts.Length; i++)
			{
				string segment = ((i == startIndex) ? parts[startIndex] : string.Join("/", parts, startIndex, i - startIndex + 1));
				string expectedText2 = ((i == parts.Length - 1 && !IsDialogueBranchOption(segment)) ? expectedText : null);
				Transform transform = ResolveSegment(parent, segment, expectedText2);
				if (transform != null)
				{
					Transform transform2 = ResolveFromSegments(transform, parts, i + 1, expectedText);
					if (transform2 != null)
					{
						return transform2;
					}
				}
			}
			return null;
		}

		private static Transform ResolveSegment(Transform parent, string segment, string expectedText = null)
		{
			Match match = s_indexedSegment.Match(segment);
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				int num = int.Parse(match.Groups[2].Value);
				Transform transform = null;
				int num2 = 0;
				for (int i = 0; i < parent.childCount; i++)
				{
					Transform child = parent.GetChild(i);
					if (child.name == value)
					{
						if (num2 == num)
						{
							transform = child;
							break;
						}
						num2++;
					}
				}
				if (string.IsNullOrEmpty(expectedText))
				{
					return transform;
				}
				if (transform != null && GetTextContent(transform.gameObject) == expectedText)
				{
					return transform;
				}
				Transform transform2 = FindSiblingByText(parent, value, expectedText);
				if (transform2 != null)
				{
					return transform2;
				}
				return null;
			}
			for (int j = 0; j < parent.childCount; j++)
			{
				Transform child2 = parent.GetChild(j);
				if (child2.name == segment)
				{
					return child2;
				}
			}
			return parent.Find(segment);
		}

		private static Transform FindSiblingByText(Transform parent, string name, string expectedText)
		{
			for (int i = 0; i < parent.childCount; i++)
			{
				Transform child = parent.GetChild(i);
				if (!(child.name != name) && GetTextContent(child.gameObject) == expectedText)
				{
					return child;
				}
			}
			return null;
		}

		private static Transform FindSceneRoot(string name)
		{
			GameObject gameObject = GameObject.Find(name);
			if (gameObject != null)
			{
				return gameObject.transform;
			}
			GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
			foreach (GameObject gameObject2 in rootGameObjects)
			{
				if (gameObject2.name == name)
				{
					return gameObject2.transform;
				}
			}
			return null;
		}

		private static GameObject RaycastAndVerify(Vector2 screenPos, string expectedPath, string expectedText)
		{
			if (EventSystem.current == null)
			{
				return null;
			}
			PointerEventData pointerEventData = RentPooledPointer(screenPos, PointerEventData.InputButton.Left);
			s_raycastBuf.Clear();
			EventSystem.current.RaycastAll(pointerEventData, s_raycastBuf);
			ReturnPooledPointer(pointerEventData);
			string leafName = GetLeafName(expectedPath);
			for (int i = 0; i < s_raycastBuf.Count; i++)
			{
				GameObject gameObject = s_raycastBuf[i].gameObject;
				if (gameObject.name == leafName || NameWithoutIndex(gameObject.name) == NameWithoutIndex(leafName))
				{
					return gameObject;
				}
				if (!string.IsNullOrEmpty(expectedText) && GetTextContent(gameObject) == expectedText)
				{
					return gameObject;
				}
			}
			return null;
		}

		private static GameObject FindByContentMatch(string path, Vector2 screenPos, string expectedText, string expectedComps)
		{
			string text = NameWithoutIndex(GetLeafName(path));
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			List<GameObject> list = new List<GameObject>();
			GameObject[] rootGameObjects = SceneManager.GetActiveScene().GetRootGameObjects();
			for (int i = 0; i < rootGameObjects.Length; i++)
			{
				CollectByName(rootGameObjects[i].transform, text, list);
			}
			if (list.Count == 0)
			{
				CollectAllCanvases(text, list);
			}
			if (list.Count == 0)
			{
				return null;
			}
			if (list.Count == 1)
			{
				return list[0];
			}
			if (!string.IsNullOrEmpty(expectedText))
			{
				List<GameObject> list2 = new List<GameObject>();
				foreach (GameObject item in list)
				{
					if (GetTextContent(item) == expectedText)
					{
						list2.Add(item);
					}
				}
				if (list2.Count == 1)
				{
					return list2[0];
				}
				if (list2.Count > 1)
				{
					list = list2;
				}
			}
			return PickClosestToScreenPosition(list, screenPos);
		}

		private static void CollectByName(Transform parent, string name, List<GameObject> output)
		{
			if (parent.name == name)
			{
				output.Add(parent.gameObject);
			}
			for (int i = 0; i < parent.childCount; i++)
			{
				CollectByName(parent.GetChild(i), name, output);
			}
		}

		private static void CollectAllCanvases(string name, List<GameObject> output)
		{
			Canvas[] array = UnityEngine.Object.FindObjectsOfType<Canvas>(includeInactive: true);
			for (int i = 0; i < array.Length; i++)
			{
				CollectByName(array[i].transform, name, output);
			}
		}

		private static GameObject PickClosestToScreenPosition(List<GameObject> candidates, Vector2 screenPos)
		{
			GameObject result = null;
			float num = float.MaxValue;
			foreach (GameObject candidate in candidates)
			{
				RectTransform rectTransform = candidate.transform as RectTransform;
				if (rectTransform == null)
				{
					continue;
				}
				Canvas componentInParent = candidate.GetComponentInParent<Canvas>();
				if (!(componentInParent == null))
				{
					float num2 = Vector2.Distance(RectTransformUtility.WorldToScreenPoint((componentInParent.renderMode == RenderMode.ScreenSpaceOverlay) ? null : componentInParent.worldCamera, rectTransform.position), screenPos);
					if (num2 < num)
					{
						num = num2;
						result = candidate;
					}
				}
			}
			return result;
		}

		private static string GetLeafName(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			int num = path.LastIndexOf('/');
			if (num < 0)
			{
				return path;
			}
			return path.Substring(num + 1);
		}

		private static string NameWithoutIndex(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return name;
			}
			Match match = s_indexedSegment.Match(name);
			if (!match.Success)
			{
				return name;
			}
			return match.Groups[1].Value;
		}

		private static string GetTextContent(GameObject go)
		{
			Text componentInChildren = go.GetComponentInChildren<Text>(includeInactive: false);
			if (componentInChildren != null && !string.IsNullOrEmpty(componentInChildren.text))
			{
				return componentInChildren.text;
			}
			UnityEngine.Component[] componentsInChildren = go.GetComponentsInChildren<UnityEngine.Component>(includeInactive: false);
			foreach (UnityEngine.Component component in componentsInChildren)
			{
				if (component == null)
				{
					continue;
				}
				switch (component.GetType().Name)
				{
				case "TextMeshProUGUI":
				case "TMP_Text":
				case "TextMeshPro":
				{
					PropertyInfo property = component.GetType().GetProperty("text");
					if (property != null)
					{
						string text = property.GetValue(component) as string;
						if (!string.IsNullOrEmpty(text))
						{
							return text;
						}
					}
					break;
				}
				}
			}
			return null;
		}

		private static bool SimulateTextInput(string targetPath, string text)
		{
			GameObject gameObject = FindUIByPath(targetPath, Vector2.zero, null, null);
			if (gameObject == null)
			{
				return ShouldSkipMissingTargetCascade(targetPath);
			}
			ClearTargetFailureMemo(targetPath);
			if (!IsTargetInteractable(gameObject, isWorldHit: false))
			{
				return false;
			}
			EventSystem current = EventSystem.current;
			if (current != null)
			{
				current.SetSelectedGameObject(gameObject);
			}
			InputField component = gameObject.GetComponent<InputField>();
			if (component != null)
			{
				component.text = text;
				component.onValueChanged?.Invoke(text);
				component.onEndEdit?.Invoke(text);
				if (current != null)
				{
					ExecuteEvents.Execute(gameObject, new BaseEventData(current), ExecuteEvents.submitHandler);
				}
				return true;
			}
			ResolveTmpReflection();
			if (s_tmpInputFieldType != null && s_tmpTextProp != null)
			{
				UnityEngine.Component component2 = gameObject.GetComponent(s_tmpInputFieldType);
				if (component2 != null)
				{
					s_tmpTextProp.SetValue(component2, text);
					InvokeUnityEvent(s_tmpOnEndEditField?.GetValue(component2), text);
					InvokeUnityEvent(s_tmpOnSubmitField?.GetValue(component2), text);
					return true;
				}
			}
			AutoTestLog.Warn("ui_text_input: '" + targetPath + "' is not an InputField/TMP_InputField. Skipping.");
			return true;
		}

		private static void ResolveTmpReflection()
		{
			if (s_tmpReflectionResolved)
			{
				return;
			}
			s_tmpReflectionResolved = true;
			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++)
			{
				s_tmpInputFieldType = assemblies[i].GetType("TMPro.TMP_InputField");
				if (s_tmpInputFieldType != null)
				{
					s_tmpTextProp = s_tmpInputFieldType.GetProperty("text");
					s_tmpOnEndEditField = s_tmpInputFieldType.GetField("onEndEdit", BindingFlags.Instance | BindingFlags.Public);
					s_tmpOnSubmitField = s_tmpInputFieldType.GetField("onSubmit", BindingFlags.Instance | BindingFlags.Public);
					break;
				}
			}
		}

		private static void InvokeUnityEvent(object unityEvent, string arg)
		{
			if (unityEvent == null)
			{
				return;
			}
			MethodInfo method = unityEvent.GetType().GetMethod("Invoke", new Type[1] { typeof(string) });
			if (!(method != null))
			{
				return;
			}
			try
			{
				method.Invoke(unityEvent, new object[1] { arg });
			}
			catch (Exception ex)
			{
				AutoTestLog.Warn("InputField event invoke failed: " + ex.Message);
			}
		}
	}
}
