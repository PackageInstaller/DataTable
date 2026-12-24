namespace VGame.AutoTest.Testing
{
	[DisallowMultipleComponent]
	public class VirtualInputInjector : MonoBehaviour
	{
		private enum ActionKind
		{
			Click,
			Text,
			Wait
		}

		private struct InjectAction
		{
			public ActionKind Kind;

			public Vector2 Pos;

			public string Text;

			public int WaitFrames;

			public string Label;
		}

		public int FramesAfterMove = 2;

		public int FramesHeld = 3;

		public int FramesAfterUp = 4;

		public int FramesBetweenActions = 6;

		private readonly Queue<InjectAction> _queue = new Queue<InjectAction>();

		private bool _running;

		private Mouse _virtualMouse;

		public bool IsRunning => _running;

		public int PendingCount => _queue.Count;

		public static VirtualInputInjector GetOrCreate()
		{
			VirtualInputInjector virtualInputInjector = UnityEngine.Object.FindObjectOfType<VirtualInputInjector>();
			if (virtualInputInjector != null)
			{
				return virtualInputInjector;
			}
			GameObject gameObject = new GameObject("[AutoTest] VirtualInputInjector");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			return gameObject.AddComponent<VirtualInputInjector>();
		}

		public void EnqueueClick(Vector2 screenPos, string label = null)
		{
			_queue.Enqueue(new InjectAction
			{
				Kind = ActionKind.Click,
				Pos = screenPos,
				Label = label
			});
		}

		public void EnqueueText(string text, string label = null)
		{
			_queue.Enqueue(new InjectAction
			{
				Kind = ActionKind.Text,
				Text = text,
				Label = label
			});
		}

		public void EnqueueWait(int frames, string label = null)
		{
			_queue.Enqueue(new InjectAction
			{
				Kind = ActionKind.Wait,
				WaitFrames = frames,
				Label = label
			});
		}

		public void Clear()
		{
			_queue.Clear();
		}

		public void Run(Action onComplete = null)
		{
			if (_running)
			{
				AutoTestLog.Warn("VirtualInputInjector already running; ignoring Run().");
			}
			else
			{
				StartCoroutine(RunCoroutine(onComplete));
			}
		}

		private IEnumerator RunCoroutine(Action onComplete)
		{
			_running = true;
			EnsureMouseDevice();
			while (_queue.Count > 0)
			{
				InjectAction a = _queue.Dequeue();
				switch (a.Kind)
				{
				case ActionKind.Click:
					yield return ClickRoutine(a.Pos, a.Label);
					break;
				case ActionKind.Text:
					TypeText(a.Text);
					AutoTestLog.Info("Injected text '" + a.Text + "' (" + a.Label + ").");
					break;
				case ActionKind.Wait:
				{
					for (int i = 0; i < a.WaitFrames; i++)
					{
						yield return null;
					}
					break;
				}
				}
				for (int i = 0; i < FramesBetweenActions; i++)
				{
					yield return null;
				}
			}
			_running = false;
			onComplete?.Invoke();
		}

		private void EnsureMouseDevice()
		{
			_virtualMouse = Mouse.current;
			if (_virtualMouse == null)
			{
				_virtualMouse = InputSystem.AddDevice<Mouse>("AutoTestVirtualMouse");
				AutoTestLog.Info("Added virtual Mouse device.");
			}
		}

		private IEnumerator ClickRoutine(Vector2 pos, string label)
		{
			Mouse mouse = _virtualMouse ?? Mouse.current;
			if (mouse == null)
			{
				AutoTestLog.Error("No mouse device for injection.");
				yield break;
			}
			InputSystem.QueueStateEvent(mouse, new MouseState
			{
				position = pos
			});
			InputSystem.Update();
			for (int i = 0; i < FramesAfterMove; i++)
			{
				yield return null;
			}
			InputSystem.QueueStateEvent(mouse, new MouseState
			{
				position = pos,
				buttons = 1
			});
			InputSystem.Update();
			for (int i = 0; i < FramesHeld; i++)
			{
				yield return null;
			}
			InputSystem.QueueStateEvent(mouse, new MouseState
			{
				position = pos,
				buttons = 0
			});
			InputSystem.Update();
			for (int i = 0; i < FramesAfterUp; i++)
			{
				yield return null;
			}
			AutoTestLog.Info($"Injected click @({pos.x:F0},{pos.y:F0}) {label}.");
		}

		private void TypeText(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return;
			}
			EventSystem current = EventSystem.current;
			GameObject gameObject = ((current != null) ? current.currentSelectedGameObject : null);
			if (gameObject == null)
			{
				AutoTestLog.Warn("TypeText: no focused InputField to type into.");
				return;
			}
			InputField component = gameObject.GetComponent<InputField>();
			if (component != null)
			{
				component.text = text;
				component.onValueChanged?.Invoke(text);
				component.onEndEdit?.Invoke(text);
				return;
			}
			UnityEngine.Component[] components = gameObject.GetComponents<UnityEngine.Component>();
			foreach (UnityEngine.Component component2 in components)
			{
				if (component2 == null)
				{
					continue;
				}
				Type type = component2.GetType();
				if (!(type.Name != "TMP_InputField"))
				{
					PropertyInfo property = type.GetProperty("text");
					if (property != null)
					{
						property.SetValue(component2, text);
					}
					AutoTestLog.Info("TypeText set TMP_InputField.text='" + text + "'.");
					return;
				}
			}
			AutoTestLog.Warn("TypeText: focused object is not an InputField.");
		}
	}
}
