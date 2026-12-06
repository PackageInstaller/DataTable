using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UniRx.InternalUtil;
using UnityEngine;

namespace UniRx;

public sealed class MainThreadDispatcher : MonoBehaviour
{
	public enum CullingMode
	{
		Disabled,
		Self,
		All
	}

	[CompilerGenerated]
	private sealed class _003CRunUpdateMicroCoroutine_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainThreadDispatcher _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CRunUpdateMicroCoroutine_003Ed__31(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			MainThreadDispatcher mainThreadDispatcher = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				mainThreadDispatcher.updateMicroCoroutine.Run();
			}
			else
			{
				_003C_003E1__state = -1;
			}
			_003C_003E2__current = null;
			_003C_003E1__state = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003CRunFixedUpdateMicroCoroutine_003Ed__32 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainThreadDispatcher _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > 3)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > 3)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CRunFixedUpdateMicroCoroutine_003Ed__32(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			MainThreadDispatcher mainThreadDispatcher = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				mainThreadDispatcher.fixedUpdateMicroCoroutine.Run();
			}
			else
			{
				_003C_003E1__state = -1;
			}
			_003C_003E2__current = YieldInstructionCache.WaitForFixedUpdate;
			_003C_003E1__state = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	[CompilerGenerated]
	private sealed class _003CRunEndOfFrameMicroCoroutine_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public MainThreadDispatcher _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > 6)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0003: Invalid comparison between Unknown and I4
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0005: Stack underflow*/ > 6)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public _003CRunEndOfFrameMicroCoroutine_003Ed__33(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_ = 5;
			/*Error: End of method reached without returning.*/;
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			MainThreadDispatcher mainThreadDispatcher = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				mainThreadDispatcher.endOfFrameMicroCoroutine.Run();
			}
			else
			{
				_003C_003E1__state = -1;
			}
			_003C_003E2__current = YieldInstructionCache.WaitForEndOfFrame;
			_003C_003E1__state = 1;
			return true;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public static CullingMode cullingMode = CullingMode.Self;

	private ThreadSafeQueueWorker queueWorker = new ThreadSafeQueueWorker();

	private Action<Exception> unhandledExceptionCallback = (Exception ex) =>
	{
		UnityEngine.Debug.LogException(ex);
	};

	private MicroCoroutine updateMicroCoroutine;

	private MicroCoroutine fixedUpdateMicroCoroutine;

	private MicroCoroutine endOfFrameMicroCoroutine;

	private static MainThreadDispatcher instance;

	private static bool initialized;

	private static bool isQuitting = false;

	[ThreadStatic]
	private static object mainThreadToken;

	private Subject<Unit> update;

	private Subject<Unit> lateUpdate;

	public static string InstanceName
	{
		get
		{
			if (instance == null)
			{
				throw new NullReferenceException("MainThreadDispatcher is not initialized.");
			}
			return instance.name;
		}
	}

	public static bool IsInitialized
	{
		get
		{
			if (initialized)
			{
				return instance != null;
			}
			return false;
		}
	}

	private static MainThreadDispatcher Instance
	{
		get
		{
			Initialize();
			return instance;
		}
	}

	public static bool IsInMainThread => mainThreadToken != null;

	public static void Post(Action<object> action, object state)
	{
		MainThreadDispatcher mainThreadDispatcher = Instance;
		if (!isQuitting)
		{
			mainThreadDispatcher?.queueWorker.Enqueue(action, state);
		}
	}

	public static void Send(Action<object> action, object state)
	{
		if (mainThreadToken != null)
		{
			try
			{
				action(state);
				return;
			}
			catch (Exception obj)
			{
				MainThreadDispatcher mainThreadDispatcher = Instance;
				if (mainThreadDispatcher != null)
				{
					mainThreadDispatcher.unhandledExceptionCallback(obj);
				}
				return;
			}
		}
		Post(action, state);
	}

	public static void UnsafeSend(Action action)
	{
		try
		{
			action();
		}
		catch (Exception obj)
		{
			MainThreadDispatcher mainThreadDispatcher = Instance;
			if (mainThreadDispatcher != null)
			{
				mainThreadDispatcher.unhandledExceptionCallback(obj);
			}
		}
	}

	public static void UnsafeSend<T>(Action<T> action, T state)
	{
		try
		{
			action(state);
		}
		catch (Exception obj)
		{
			MainThreadDispatcher mainThreadDispatcher = Instance;
			if (mainThreadDispatcher != null)
			{
				mainThreadDispatcher.unhandledExceptionCallback(obj);
			}
		}
	}

	public static void SendStartCoroutine(IEnumerator routine)
	{
		if (mainThreadToken != null)
		{
			StartCoroutine(routine);
			return;
		}
		MainThreadDispatcher mainThreadDispatcher = Instance;
		if (isQuitting)
		{
			return;
		}
		mainThreadDispatcher?.queueWorker.Enqueue((object _) =>
		{
			MainThreadDispatcher mainThreadDispatcher2 = Instance;
			if (mainThreadDispatcher2 != null)
			{
				((MonoBehaviour)mainThreadDispatcher2).StartCoroutine(routine);
			}
		}, null);
	}

	public static void StartUpdateMicroCoroutine(IEnumerator routine)
	{
		MainThreadDispatcher mainThreadDispatcher = Instance;
		if (mainThreadDispatcher != null)
		{
			mainThreadDispatcher.updateMicroCoroutine.AddCoroutine(routine);
		}
	}

	public static void StartFixedUpdateMicroCoroutine(IEnumerator routine)
	{
		MainThreadDispatcher mainThreadDispatcher = Instance;
		if (mainThreadDispatcher != null)
		{
			mainThreadDispatcher.fixedUpdateMicroCoroutine.AddCoroutine(routine);
		}
	}

	public static void StartEndOfFrameMicroCoroutine(IEnumerator routine)
	{
		MainThreadDispatcher mainThreadDispatcher = Instance;
		if (mainThreadDispatcher != null)
		{
			mainThreadDispatcher.endOfFrameMicroCoroutine.AddCoroutine(routine);
		}
	}

	public new static Coroutine StartCoroutine(IEnumerator routine)
	{
		MainThreadDispatcher mainThreadDispatcher = Instance;
		if (mainThreadDispatcher != null)
		{
			return ((MonoBehaviour)mainThreadDispatcher).StartCoroutine(routine);
		}
		return null;
	}

	public static void RegisterUnhandledExceptionCallback(Action<Exception> exceptionCallback)
	{
		if (exceptionCallback == null)
		{
			Instance.unhandledExceptionCallback = Stubs<Exception>.Ignore;
		}
		else
		{
			Instance.unhandledExceptionCallback = exceptionCallback;
		}
	}

	public static void Initialize()
	{
		if (initialized)
		{
			return;
		}
		MainThreadDispatcher mainThreadDispatcher = null;
		try
		{
			mainThreadDispatcher = UnityEngine.Object.FindObjectOfType<MainThreadDispatcher>();
		}
		catch
		{
			Exception ex = new Exception("UniRx requires a MainThreadDispatcher component created on the main thread. Make sure it is added to the scene before calling UniRx from a worker thread.");
			UnityEngine.Debug.LogException(ex);
			throw ex;
		}
		if (!isQuitting)
		{
			if (mainThreadDispatcher == null)
			{
				new GameObject("MainThreadDispatcher").AddComponent<MainThreadDispatcher>();
			}
			else
			{
				mainThreadDispatcher.Awake();
			}
		}
	}

	private void Awake()
	{
		if (instance == null)
		{
			instance = this;
			mainThreadToken = new object();
			initialized = true;
			updateMicroCoroutine = new MicroCoroutine((Exception ex) =>
			{
				unhandledExceptionCallback(ex);
			});
			fixedUpdateMicroCoroutine = new MicroCoroutine((Exception ex) =>
			{
				unhandledExceptionCallback(ex);
			});
			endOfFrameMicroCoroutine = new MicroCoroutine((Exception ex) =>
			{
				unhandledExceptionCallback(ex);
			});
			StartCoroutine(RunUpdateMicroCoroutine());
			StartCoroutine(RunFixedUpdateMicroCoroutine());
			StartCoroutine(RunEndOfFrameMicroCoroutine());
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
		}
		else if (this != instance)
		{
			if (cullingMode == CullingMode.Self)
			{
				UnityEngine.Debug.LogWarning("There is already a MainThreadDispatcher in the scene. Removing myself...");
				DestroyDispatcher(this);
			}
			else if (cullingMode == CullingMode.All)
			{
				UnityEngine.Debug.LogWarning("There is already a MainThreadDispatcher in the scene. Cleaning up all excess dispatchers...");
				CullAllExcessDispatchers();
			}
			else
			{
				UnityEngine.Debug.LogWarning("There is already a MainThreadDispatcher in the scene.");
			}
		}
	}

	[IteratorStateMachine(typeof(_003CRunUpdateMicroCoroutine_003Ed__31))]
	private IEnumerator RunUpdateMicroCoroutine()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CRunUpdateMicroCoroutine_003Ed__31(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CRunFixedUpdateMicroCoroutine_003Ed__32))]
	private IEnumerator RunFixedUpdateMicroCoroutine()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CRunFixedUpdateMicroCoroutine_003Ed__32(0)
		{
			_003C_003E4__this = this
		};
	}

	[IteratorStateMachine(typeof(_003CRunEndOfFrameMicroCoroutine_003Ed__33))]
	private IEnumerator RunEndOfFrameMicroCoroutine()
	{
		//yield-return decompiler failed: Could not find currentField
		return new _003CRunEndOfFrameMicroCoroutine_003Ed__33(0)
		{
			_003C_003E4__this = this
		};
	}

	private static void DestroyDispatcher(MainThreadDispatcher aDispatcher)
	{
		if (!(aDispatcher != instance))
		{
			return;
		}
		Component[] components = aDispatcher.gameObject.GetComponents<Component>();
		if (aDispatcher.gameObject.transform.childCount == 0 && components.Length == 2)
		{
			if (components[0] is Transform && components[1] is MainThreadDispatcher)
			{
				UnityEngine.Object.Destroy(aDispatcher.gameObject);
			}
		}
		else
		{
			UnityEngine.Object.Destroy(aDispatcher);
		}
	}

	public static void CullAllExcessDispatchers()
	{
		MainThreadDispatcher[] array = UnityEngine.Object.FindObjectsOfType<MainThreadDispatcher>();
		for (int i = 0; i < array.Length; i++)
		{
			DestroyDispatcher(array[i]);
		}
	}

	private void OnDestroy()
	{
		if (instance == this)
		{
			instance = UnityEngine.Object.FindObjectOfType<MainThreadDispatcher>();
			initialized = instance != null;
		}
	}

	private void Update()
	{
		if (update != null)
		{
			try
			{
				update.OnNext(Unit.Default);
			}
			catch (Exception obj)
			{
				unhandledExceptionCallback(obj);
			}
		}
		queueWorker.ExecuteAll(unhandledExceptionCallback);
	}

	public static IObservable<Unit> UpdateAsObservable()
	{
		return Instance.update ?? (Instance.update = new Subject<Unit>());
	}

	private void LateUpdate()
	{
		if (lateUpdate != null)
		{
			lateUpdate.OnNext(Unit.Default);
		}
	}

	public static IObservable<Unit> LateUpdateAsObservable()
	{
		return Instance.lateUpdate ?? (Instance.lateUpdate = new Subject<Unit>());
	}
}
