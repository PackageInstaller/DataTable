namespace UnityEngine.Rendering
{
	internal class DebugUpdater : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class <DoAfterInputModuleUpdated>d__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			public Action action;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <DoAfterInputModuleUpdated>d__9(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				switch (<>1__state)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = new WaitForEndOfFrame();
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					<>2__current = new WaitForEndOfFrame();
					<>1__state = 2;
					return true;
				case 2:
					<>1__state = -1;
					action();
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		[CompilerGenerated]
		private sealed class <RefreshRuntimeUINextFrame>d__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private object <>2__current;

			object IEnumerator<object>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <RefreshRuntimeUINextFrame>d__15(int <>1__state)
			{
				this.<>1__state = <>1__state;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				switch (<>1__state)
				{
				default:
					return false;
				case 0:
					<>1__state = -1;
					<>2__current = null;
					<>1__state = 1;
					return true;
				case 1:
					<>1__state = -1;
					DebugManager.instance.ReDrawOnScreenDebug();
					return false;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}
		}

		private static DebugUpdater s_Instance;

		private ScreenOrientation m_Orientation;

		private bool m_RuntimeUiWasVisibleLastFrame;

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
		private static void RuntimeInit()
		{
			if (WrappersManagerImpl.IsPatched(841))
			{
				WrappersManagerImpl.GetPatch(841).__Gen_Wrap_36();
			}
		}

		internal static void SetEnabled(bool enabled)
		{
			if (WrappersManagerImpl.IsPatched(745))
			{
				WrappersManagerImpl.GetPatch(745).__Gen_Wrap_104(enabled);
			}
			else if (enabled)
			{
				EnableRuntime();
			}
			else
			{
				DisableRuntime();
			}
		}

		private static void EnableRuntime()
		{
			if (WrappersManagerImpl.IsPatched(746))
			{
				WrappersManagerImpl.GetPatch(746).__Gen_Wrap_36();
			}
			else if (!(s_Instance != null))
			{
				GameObject gameObject = new GameObject
				{
					name = "[Debug Updater]"
				};
				s_Instance = gameObject.AddComponent<DebugUpdater>();
				s_Instance.m_Orientation = Screen.orientation;
				Object.DontDestroyOnLoad(gameObject);
				DebugManager.instance.EnableInputActions();
				EnhancedTouchSupport.Enable();
			}
		}

		private static void DisableRuntime()
		{
			if (WrappersManagerImpl.IsPatched(747))
			{
				WrappersManagerImpl.GetPatch(747).__Gen_Wrap_36();
				return;
			}
			DebugManager instance = DebugManager.instance;
			instance.displayRuntimeUI = false;
			instance.displayPersistentRuntimeUI = false;
			if (s_Instance != null)
			{
				CoreUtils.Destroy(s_Instance.gameObject);
				s_Instance = null;
			}
		}

		internal static void HandleInternalEventSystemComponents(bool uiEnabled)
		{
			if (WrappersManagerImpl.IsPatched(749))
			{
				WrappersManagerImpl.GetPatch(749).__Gen_Wrap_104(uiEnabled);
			}
			else if (!(s_Instance == null))
			{
				if (uiEnabled)
				{
					s_Instance.EnsureExactlyOneEventSystem();
				}
				else
				{
					s_Instance.DestroyDebugEventSystem();
				}
			}
		}

		private void EnsureExactlyOneEventSystem()
		{
			if (WrappersManagerImpl.IsPatched(750))
			{
				WrappersManagerImpl.GetPatch(750).__Gen_Wrap_12(this);
				return;
			}
			EventSystem[] array = Object.FindObjectsOfType<EventSystem>();
			EventSystem component = GetComponent<EventSystem>();
			if (array.Length > 1 && component != null)
			{
				Debug.Log("More than one EventSystem detected in scene. Destroying EventSystem owned by DebugUpdater.");
				DestroyDebugEventSystem();
			}
			else if (array.Length == 0)
			{
				Debug.Log("No EventSystem available. Creating a new EventSystem to enable Rendering Debugger runtime UI.");
				CreateDebugEventSystem();
			}
			else
			{
				StartCoroutine(DoAfterInputModuleUpdated(CheckInputModuleExists));
			}
		}

		[IteratorStateMachine(typeof(<DoAfterInputModuleUpdated>d__9))]
		private IEnumerator DoAfterInputModuleUpdated(Action action)
		{
			if (WrappersManagerImpl.IsPatched(754))
			{
				return WrappersManagerImpl.GetPatch(754).__Gen_Wrap_270(this, action);
			}
			return new <DoAfterInputModuleUpdated>d__9(0)
			{
				action = action
			};
		}

		private void CheckInputModuleExists()
		{
			if (WrappersManagerImpl.IsPatched(753))
			{
				WrappersManagerImpl.GetPatch(753).__Gen_Wrap_12(this);
			}
			else if (EventSystem.current != null && EventSystem.current.currentInputModule == null)
			{
				Debug.LogWarning("Found a game object with EventSystem component but no corresponding BaseInputModule component - Debug UI input might not work correctly.");
			}
		}

		private void AssignDefaultActions()
		{
			if (WrappersManagerImpl.IsPatched(752))
			{
				WrappersManagerImpl.GetPatch(752).__Gen_Wrap_12(this);
				return;
			}
			if (EventSystem.current != null && EventSystem.current.currentInputModule is InputSystemUIInputModule inputSystemUIInputModule)
			{
				MethodInfo method = inputSystemUIInputModule.GetType().GetMethod("AssignDefaultActions");
				if (method != null)
				{
					method.Invoke(inputSystemUIInputModule, null);
				}
			}
			CheckInputModuleExists();
		}

		private void CreateDebugEventSystem()
		{
			if (WrappersManagerImpl.IsPatched(761))
			{
				WrappersManagerImpl.GetPatch(761).__Gen_Wrap_12(this);
				return;
			}
			gameObject.AddComponent<EventSystem>();
			gameObject.AddComponent<InputSystemUIInputModule>();
			StartCoroutine(DoAfterInputModuleUpdated(AssignDefaultActions));
		}

		private void DestroyDebugEventSystem()
		{
			if (WrappersManagerImpl.IsPatched(751))
			{
				WrappersManagerImpl.GetPatch(751).__Gen_Wrap_12(this);
				return;
			}
			EventSystem component = GetComponent<EventSystem>();
			InputSystemUIInputModule component2 = GetComponent<InputSystemUIInputModule>();
			if ((bool)component2)
			{
				CoreUtils.Destroy(component2);
				StartCoroutine(DoAfterInputModuleUpdated(AssignDefaultActions));
			}
			CoreUtils.Destroy(component);
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(842))
			{
				WrappersManagerImpl.GetPatch(842).__Gen_Wrap_12(this);
				return;
			}
			DebugManager instance = DebugManager.instance;
			if (m_RuntimeUiWasVisibleLastFrame != instance.displayRuntimeUI)
			{
				HandleInternalEventSystemComponents(instance.displayRuntimeUI);
			}
			instance.UpdateActions();
			if (instance.GetAction(DebugAction.EnableDebugMenu) != 0f || instance.GetActionToggleDebugMenuWithTouch())
			{
				instance.displayRuntimeUI = !instance.displayRuntimeUI;
			}
			if (instance.displayRuntimeUI)
			{
				if (instance.GetAction(DebugAction.ResetAll) != 0f)
				{
					instance.Reset();
				}
				if (instance.GetActionReleaseScrollTarget())
				{
					instance.SetScrollTarget(null);
				}
			}
			if (m_Orientation != Screen.orientation)
			{
				StartCoroutine(RefreshRuntimeUINextFrame());
				m_Orientation = Screen.orientation;
			}
			m_RuntimeUiWasVisibleLastFrame = instance.displayRuntimeUI;
		}

		[IteratorStateMachine(typeof(<RefreshRuntimeUINextFrame>d__15))]
		private static IEnumerator RefreshRuntimeUINextFrame()
		{
			if (WrappersManagerImpl.IsPatched(843))
			{
				return WrappersManagerImpl.GetPatch(843).__Gen_Wrap_284();
			}
			return new <RefreshRuntimeUINextFrame>d__15(0);
		}
	}
}
