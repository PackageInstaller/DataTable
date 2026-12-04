using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using IQIGame.Onigao.Framework;
using IQIGame.Rendering;
using Live2D.Cubism.Extension;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.Game;

public class UIManager : FrameMonoModule
{
	public delegate void UIShowHideCall(Type windowType, IUICreateConfig createConfig, bool isShow, int curFullScreenCount);

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CLoadWindowAsync_003Ed__121 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIBaseWindow window;

		public UIManager _003C_003E4__this;

		public bool fromPool;

		private uint _003Cversion_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIManager uIManager = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					_003Cversion_003E5__2 = window.openVersion;
				}
				try
				{
					UniTask.Awaiter awaiter;
					if (num != 0)
					{
						AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = AutoResetUniTaskCompletionSource.Create();
						uIManager.StartLoadWindowTask(window, window.createConfig.prefabPath, autoResetUniTaskCompletionSource, _003Cversion_003E5__2, fromPool).Forget();
						awaiter = autoResetUniTaskCompletionSource.Task.GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					awaiter.GetResult();
				}
				catch (Exception ex)
				{
					if (!(ex is OperationCanceledException))
					{
						if (window.openVersion == _003Cversion_003E5__2)
						{
							uIManager.RemoveAsyncLoading(window, isFailed: true);
						}
						LogGame.LogException(ex);
					}
					if (window.openVersion == _003Cversion_003E5__2)
					{
						uIManager.RemoveAndDispose(window);
						uIManager.RecalcFullScreenCover(window, isVisible: false);
					}
					result = false;
					goto end_IL_000e;
				}
				result = true;
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CInnerShowWindowAsync_003Ed__124 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIBaseWindow window;

		public bool showOpenVfx;

		public UIManager _003C_003E4__this;

		public bool fromPool;

		public UIBaseData data;

		private uint _003Cversion_003E5__2;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIManager uIManager = _003C_003E4__this;
			bool result;
			try
			{
				if (num != 0)
				{
					_003Cversion_003E5__2 = window.openVersion;
				}
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						if (showOpenVfx)
						{
							uIManager.ShowFadeInEfx(skipStartPhase: true);
						}
						awaiter = uIManager.LoadWindowAsync(window, fromPool).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool flag = awaiter.GetResult();
					if (flag)
					{
						window.Show(data);
						flag = window.openVersion == _003Cversion_003E5__2 && window.isActive;
						uIManager.RecalcFullScreenCover(window, isVisible: true);
						if (flag)
						{
							uIManager.onUIShowHide?.Invoke(window.GetType(), window.createConfig, isShow: true, uIManager.GetVisualFullScreenCount());
						}
					}
					if (showOpenVfx)
					{
						uIManager.TryHideFadeInEfx();
					}
					result = flag;
				}
				catch (Exception ex) when (!(ex is OperationCanceledException))
				{
					LogGame.LogException(ex);
					LogGame.LogError($"[InnerShowWindowAsync] 异常, windowType={window.GetType().Name}, showOpenVfx={showOpenVfx}");
					throw;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowWindowAsync_003Ed__132<T> : IAsyncStateMachine where T : UIBaseWindow, new()
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIManager _003C_003E4__this;

		public UIBaseData data;

		public OverrideWinConfig overrideSetting;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIManager uIManager = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<bool>.Awaiter awaiter;
				if (num != 0)
				{
					awaiter = uIManager.ShowWindowAsync(typeof(T), data, overrideSetting).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				result = awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowWindowAsync_003Ed__133 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<bool> _003C_003Et__builder;

		public UIManager _003C_003E4__this;

		public Type windowType;

		public UIBaseData data;

		public OverrideWinConfig overrideSetting;

		private UniTask<(bool, bool)>.Awaiter _003C_003Eu__1;

		private UniTask<bool>.Awaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIManager uIManager = _003C_003E4__this;
			bool result;
			try
			{
				UniTask<(bool, bool)>.Awaiter awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00bb;
				}
				UniTask<bool>.Awaiter awaiter2;
				if (num == 1)
				{
					awaiter2 = _003C_003Eu__2;
					_003C_003Eu__2 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0153;
				}
				if (!uIManager._isClosingAll)
				{
					UIBaseWindow window = uIManager.GetWindow(windowType);
					if (window != null && !window.createConfig.allowMultiple)
					{
						uIManager.CloseWindow(window);
					}
					awaiter = uIManager.ShowWindowFromPoolAsync(windowType, data, overrideSetting).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_00bb;
				}
				result = false;
				goto end_IL_000e;
				IL_00bb:
				var (flag, flag2) = awaiter.GetResult();
				if (!flag)
				{
					UIBaseWindow window2 = uIManager.CreateWindow(windowType, overrideSetting);
					awaiter2 = uIManager.InnerShowWindowAsync(window2, data, showOpenVfx: false).GetAwaiter();
					if (!awaiter2.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__2 = awaiter2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
						return;
					}
					goto IL_0153;
				}
				result = flag2;
				goto end_IL_000e;
				IL_0153:
				result = awaiter2.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CShowWindowFromPoolAsync_003Ed__134 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool, bool)> _003C_003Et__builder;

		public UIManager _003C_003E4__this;

		public Type windowType;

		public OverrideWinConfig overrideConfig;

		public UIBaseData data;

		private UIBaseWindow _003Cwindow_003E5__2;

		private uint _003Cversion_003E5__3;

		private UniTask<bool>.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			UIManager uIManager = _003C_003E4__this;
			(bool, bool) result;
			try
			{
				if (num == 0)
				{
					goto IL_0040;
				}
				if (uIManager.PrepareWindowFromPool(windowType, overrideConfig, out _003Cwindow_003E5__2))
				{
					_003Cversion_003E5__3 = _003Cwindow_003E5__2.openVersion;
					goto IL_0040;
				}
				result = (false, false);
				goto end_IL_000e;
				IL_0040:
				try
				{
					UniTask<bool>.Awaiter awaiter;
					if (num != 0)
					{
						awaiter = uIManager.InnerShowWindowAsync(_003Cwindow_003E5__2, data, showOpenVfx: false, fromPool: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					bool result2 = awaiter.GetResult();
					result = (true, result2);
				}
				catch (Exception ex)
				{
					try
					{
						if (!(ex is OperationCanceledException))
						{
							LogGame.LogException(ex);
						}
						if (_003Cwindow_003E5__2.openVersion == _003Cversion_003E5__3)
						{
							uIManager.CloseWindow(_003Cwindow_003E5__2);
						}
					}
					catch (Exception e)
					{
						LogGame.LogError("Exception occur again when close window after exception.");
						LogGame.LogException(e);
					}
					result = (true, false);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Cwindow_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Cwindow_003E5__2 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[SerializeField]
	private UINoDrawRaycast _lockMask;

	[SerializeField]
	private GameObject _fadeinEfx;

	[SerializeField]
	private RectTransform _loadingEfxRoot;

	[Header("对象池过期时间（秒）")]
	[SerializeField]
	public int _poolExpireTime = 60;

	private Transform _uiRoot;

	private Canvas _rootCanvas;

	private CanvasScaler _uiCanvasScaler;

	private Camera _uiCamera;

	private Camera _mainCam;

	private UITransition _uiTransition;

	private RectTransform[] _uiLayoutLevelRoot;

	private float _notchLeftOrTop;

	private float _notchRightOrBottom;

	private int _lastWidth;

	private int _lastHeight;

	private MethodInfo _methodCanvasUpdate;

	private Dictionary<int, int> _lockReasons = new Dictionary<int, int>();

	private UIWindowPool _uiPool;

	public static Action exitGame;

	public static Func<bool> escapeBlockChecker;

	private const int LastValidUIStartOrderInLayer = 32600;

	private Dictionary<Type, List<UIBaseWindow>> _typeWindowsMap = new Dictionary<Type, List<UIBaseWindow>>();

	private List<UIBaseWindow> _allWindowList = new List<UIBaseWindow>();

	private List<UIBaseWindow>[] _allLayerWindows;

	private Dictionary<Type, UIBaseWindow> _permanentPool = new Dictionary<Type, UIBaseWindow>();

	private Dictionary<UIBaseWindow, AutoResetUniTaskCompletionSource> _asyncLoading = new Dictionary<UIBaseWindow, AutoResetUniTaskCompletionSource>();

	private bool _cacheIsFullScreenShowing;

	private bool _isClosingAll;

	private float _lastEscapeTime;

	private const float EscapeCooldown = 0.3f;

	public Transform UIRoot => _uiRoot;

	public Canvas RootCanvas => _rootCanvas;

	public CanvasScaler UICanvasScaler => _uiCanvasScaler;

	public Camera UICamera => _uiCamera;

	public Camera MainCamera
	{
		get
		{
			if (_mainCam == null || !_mainCam.gameObject.activeInHierarchy)
			{
				_mainCam = Camera.main;
			}
			return _mainCam;
		}
	}

	public Vector2 BackgroundCullSize { get; private set; }

	public Vector2 MovieCullSize { get; private set; }

	public Vector2 BackgroundStretchSize { get; private set; }

	public float MatchWidthOrHeight { get; private set; }

	public float MaxNotchValue { get; set; } = 6f;

	public float notchLeftOrTop
	{
		get
		{
			return _notchLeftOrTop;
		}
		set
		{
			_notchLeftOrTop = Mathf.Clamp(value, 0f, MaxNotchValue);
		}
	}

	public float notchRightOrBottom
	{
		get
		{
			return _notchRightOrBottom;
		}
		set
		{
			_notchRightOrBottom = Mathf.Clamp(value, 0f, MaxNotchValue);
		}
	}

	public bool EnableScreenSizeChange { get; set; } = true;

	public Camera topMaskCamera { get; private set; }

	public Transform commonPoolRoot { get; private set; }

	public RectTransform loadingEfxRoot => _loadingEfxRoot;

	public event Action onScreenSizeChanged;

	public event UIShowHideCall onUIShowHide;

	public event Action onCloseAll;

	protected void SetRootLayoutNotch()
	{
		for (int i = 0; i < _uiLayoutLevelRoot.Length; i++)
		{
			RectTransform rectTransform = _uiLayoutLevelRoot[i];
			if (rectTransform != null)
			{
				SetNotchTransfrom(rectTransform);
			}
		}
	}

	public void SetNotchTransfrom(RectTransform rectTran)
	{
		float x = notchLeftOrTop / 100f;
		float num = notchRightOrBottom / 100f;
		Vector2 anchorMin = new Vector2(x, 0f);
		Vector2 anchorMax = new Vector2(1f - num, 1f);
		rectTran.anchorMin = anchorMin;
		rectTran.anchorMax = anchorMax;
	}

	private void ClearLoadingLock()
	{
		_lockReasons.Remove(0);
		if (_lockReasons.Count == 0)
		{
			_lockMask?.gameObject.SetActive(value: false);
		}
	}

	public void LockUIInput(int lockReason)
	{
		if (!_lockReasons.TryGetValue(lockReason, out var value))
		{
			_lockReasons.Add(lockReason, 1);
		}
		else
		{
			_lockReasons.set_Item(lockReason, value + 1);
		}
		_lockMask?.gameObject.SetActive(value: true);
	}

	public void UnlockUIInput(int lockReason)
	{
		if (!_lockReasons.TryGetValue(lockReason, out var value))
		{
			LogGame.LogWarning($"解锁失败，lockReason: {lockReason} 不存在。");
			return;
		}
		value--;
		if (value <= 0)
		{
			_lockReasons.Remove(lockReason);
		}
		else
		{
			_lockReasons.set_Item(lockReason, value);
		}
		if (_lockReasons.Count == 0)
		{
			_lockMask?.gameObject.SetActive(value: false);
		}
	}

	protected override void OnInit()
	{
		Type typeFromHandle = typeof(CanvasScaler);
		_methodCanvasUpdate = typeFromHandle.GetMethod("Update", BindingFlags.Instance | BindingFlags.NonPublic);
		_uiRoot = transform;
		_uiCamera = GameObject.Find("GameLaunch/UICamera").GetComponent<Camera>();
		_rootCanvas = _uiRoot.GetComponent<Canvas>();
		_rootCanvas.worldCamera = _uiCamera;
		_uiCanvasScaler = _uiRoot.GetComponent<CanvasScaler>();
		int num = 11;
		_uiLayoutLevelRoot = new RectTransform[num];
		_allLayerWindows = new List<UIBaseWindow>[num];
		for (int i = 0; i < num; i++)
		{
			_uiLayoutLevelRoot[i] = _uiRoot.GetChild(i) as RectTransform;
			_allLayerWindows[i] = new List<UIBaseWindow>();
		}
		_lastWidth = Screen.width;
		_lastHeight = Screen.height;
		notchLeftOrTop = UIAdaptation.GetDefaultNotchLeftOrTop();
		notchRightOrBottom = UIAdaptation.GetDefaultNotchRightOrBottom();
		CalcScreenAdapter();
		if (_lockMask == null)
		{
			_lockMask = _uiRoot.GetComponentInChildren<UINoDrawRaycast>(includeInactive: true);
		}
		if (_lockMask != null)
		{
			_lockMask.rectTransform.sizeDelta = BackgroundStretchSize;
			_lockMask.gameObject.SetActive(value: false);
		}
		_uiTransition = new UITransition(_fadeinEfx);
		topMaskCamera = _fadeinEfx.transform.Find("MaskCamera").GetComponent<Camera>();
		topMaskCamera.gameObject.SetActive(value: false);
		_uiTransition.onChangeVisible += OnUITransitionChangeVisible;
		commonPoolRoot = _uiRoot.Find("CommonPoolRoot");
		_uiPool = new UIWindowPool(_poolExpireTime);
		CompactLive2DManager.Instance.Initialize(ManagerCenter.UI.UICamera);
		FrameworkEntry.MonoDriver.updateEvent += OnUpdate;
		FrameworkEntry.MonoDriver.lateUpdateEvent += OnLateUpdate;
	}

	private void OnUITransitionChangeVisible(bool isVisible)
	{
		topMaskCamera.gameObject.SetActive(isVisible);
	}

	protected override void OnEnterGame()
	{
	}

	protected override void OnShutdown()
	{
		CompactLive2DManager.Instance.Shutdown();
		FrameworkEntry.MonoDriver.updateEvent -= OnUpdate;
		FrameworkEntry.MonoDriver.lateUpdateEvent -= OnLateUpdate;
	}

	private void OnUpdate(float deltaTime, float unscaleTime)
	{
		UpdateScreenSize();
		InvokeKeyEvent();
		OnUpdate4Windows(deltaTime, unscaleTime);
		_uiPool.Update(unscaleTime);
	}

	private void OnLateUpdate()
	{
		OnLateUpdate4Windows();
		OnLateUpdate4OptimizeFullScreen();
	}

	private void CalcScreenAdapter()
	{
		MatchWidthOrHeight = UIAdaptation.AdaptationCanvasScaler();
		Vector2 referenceResolution = UICanvasScaler.referenceResolution;
		AdaptationCanvasScaler(UICanvasScaler);
		BackgroundStretchSize = UIAdaptation.GenerateBackgroundStretchSize(referenceResolution);
		BackgroundCullSize = UIAdaptation.GenerateBackgroundCullSize(BackgroundStretchSize);
		MovieCullSize = UIAdaptation.GenerateMovieCullSize(BackgroundStretchSize);
		SetRootLayoutNotch();
	}

	public void AdaptationCanvasScaler(CanvasScaler canvasScaler, bool forceUpdate = false)
	{
		canvasScaler.matchWidthOrHeight = MatchWidthOrHeight;
		if (forceUpdate)
		{
			_methodCanvasUpdate?.Invoke(canvasScaler, null);
		}
	}

	private void UpdateScreenSize()
	{
		if (EnableScreenSizeChange)
		{
			int width = Screen.width;
			int height = Screen.height;
			if (width != _lastWidth || height != _lastHeight)
			{
				_lastWidth = width;
				_lastHeight = height;
				OnMutilWindowStateChanged();
			}
		}
	}

	public void OnMutilWindowStateChanged()
	{
		CalcScreenAdapter();
		onScreenSizeChanged?.Invoke();
	}

	public Vector2 World2UIPosition(Vector3 worldPosition, out bool inCamBack, RectTransform rect = null, Camera uiCam = null, Camera mainCam = null)
	{
		inCamBack = false;
		if (mainCam == null)
		{
			mainCam = GetAnyMainCamera();
		}
		if (mainCam == null)
		{
			return Vector2.zero;
		}
		Vector3 vector = mainCam.WorldToScreenPoint(worldPosition);
		Vector2 result = Screen2UIPosition(vector, rect, uiCam);
		if (vector.z < 0f)
		{
			inCamBack = true;
			result.x *= -1f;
			result.y *= -1f;
		}
		return result;
	}

	private Camera GetAnyMainCamera()
	{
		if (MainCamera != null)
		{
			return MainCamera;
		}
		Camera camera = null;
		Camera[] array = UnityEngine.Object.FindObjectsOfType<Camera>(includeInactive: true);
		Camera[] array2 = array;
		foreach (Camera camera2 in array2)
		{
			if (camera2.CompareTag("MainCamera"))
			{
				camera = camera2;
				break;
			}
		}
		if (camera == null && array.Length != 0)
		{
			camera = array[0];
		}
		if (camera != null)
		{
			LogGame.LogWarning("当前激活的主相机为空，尝试寻找未激活的主相机（找到的相机为：" + camera.transform.GetFullPath() + "），但由于相机未激活，通过该相机接口获取或计算的数据未必准确，甚至可能会有错误。");
			return camera;
		}
		LogGame.LogError("找不到任何主相机。");
		return null;
	}

	public Vector2 World2UIPosition(Vector3 worldPosition, RectTransform rect = null, Camera uiCam = null)
	{
		Camera anyMainCamera = GetAnyMainCamera();
		if (anyMainCamera == null)
		{
			return Vector2.zero;
		}
		Vector3 vector = anyMainCamera.WorldToScreenPoint(worldPosition);
		Vector2 result = Screen2UIPosition(vector, rect, uiCam);
		if (vector.z < 0f)
		{
			result.x *= -1f;
			result.y *= -1f;
		}
		return result;
	}

	public Vector2 World2UIPosition(Vector3 worldPosition, float keepInScreenPixelMarginX, float keepInScreenPixelMarginY, RectTransform rect = null, Camera uiCam = null)
	{
		Camera anyMainCamera = GetAnyMainCamera();
		if (anyMainCamera == null)
		{
			return Vector2.zero;
		}
		Vector3 vector = anyMainCamera.WorldToScreenPoint(worldPosition);
		int width = Screen.width;
		int height = Screen.height;
		if (vector.z > 0f)
		{
			vector.x = Mathf.Clamp(vector.x, keepInScreenPixelMarginX, (float)width - keepInScreenPixelMarginX);
			vector.y = Mathf.Clamp(vector.y, keepInScreenPixelMarginY, (float)height - keepInScreenPixelMarginY);
		}
		else
		{
			vector.x = Mathf.Clamp((float)width - vector.x, keepInScreenPixelMarginX, (float)width - keepInScreenPixelMarginX);
			vector.y = Mathf.Clamp((float)height - vector.y, keepInScreenPixelMarginY, (float)height - keepInScreenPixelMarginY);
		}
		return Screen2UIPosition(vector, rect, uiCam);
	}

	public Vector2 Screen2UIPosition(Vector2 screenPoint, RectTransform rect = null, Camera cam = null)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(rect ? rect : (UIRoot as RectTransform), screenPoint, cam ? cam : UICamera, out var localPoint);
		return localPoint;
	}

	public Vector3 Screen2WorldPosition(Vector2 screenPoint, RectTransform rect = null, Camera cam = null)
	{
		RectTransformUtility.ScreenPointToWorldPointInRectangle(rect ? rect : (UIRoot as RectTransform), screenPoint, cam ? cam : UICamera, out var worldPoint);
		return worldPoint;
	}

	private void AddAsyncLoading(UIBaseWindow window, AutoResetUniTaskCompletionSource ts)
	{
		window.isLoading = true;
		_asyncLoading.Add(window, ts);
		LockUIInput(0);
	}

	private bool RemoveAsyncLoading(UIBaseWindow window, bool isFailed = false)
	{
		window.isLoading = false;
		if (_asyncLoading.TryGetValue(window, out var value))
		{
			_asyncLoading.Remove(window);
			UnlockUIInput(0);
			if (isFailed)
			{
				value.TrySetCanceled();
			}
			else
			{
				value.TrySetResult();
			}
			return true;
		}
		return false;
	}

	private UIBaseWindow GetWindow(Type type)
	{
		if (_typeWindowsMap.TryGetValue(type, out var value) && value.Count > 0)
		{
			return value.get_Item(value.Count - 1);
		}
		return null;
	}

	private T GetWindow<T>() where T : UIBaseWindow
	{
		return GetWindow(typeof(T)) as T;
	}

	private void RemoveAndDispose(UIBaseWindow window)
	{
		if (!_allWindowList.Remove(window))
		{
			return;
		}
		window.openVersion++;
		int layer = (int)window.layer;
		_allLayerWindows[layer].Remove(window);
		if (_typeWindowsMap.TryGetValue(window.GetType(), out var value))
		{
			value.Remove(window);
		}
		if (window.gameObject != null)
		{
			bool isPreloadingBackground = window.isPreloadingBackground;
			window.isPreloadingBackground = false;
			window.Hide();
			if (isPreloadingBackground)
			{
				window.Dispose();
			}
			else if (window.permanent)
			{
				_permanentPool.Add(window.GetType(), window);
			}
			else
			{
				_uiPool.Recycle(window);
			}
		}
		else
		{
			window.CancelLoad();
		}
	}

	private void InitWindowBaseInfo(UIBaseWindow window, OverrideWinConfig overrideConfig)
	{
		window.InitBase(ResLoader.Create(), overrideConfig);
		int sortOrder = DistributeTopOrder(window.layer);
		window.sortOrder = sortOrder;
	}

	private int DistributeTopOrder(EUILayer layer)
	{
		int num = 0;
		List<UIBaseWindow> list = _allLayerWindows[(int)layer];
		if (list.Count > 0)
		{
			num = list.get_Item(list.Count - 1).sortOrder;
			if (num >= 32600)
			{
				num = 0;
				for (int i = 0; i < list.Count; i++)
				{
					list.get_Item(i).SetSortingOrder(num);
					num += 100;
				}
			}
			else
			{
				num += 100;
			}
		}
		if (num >= 32600)
		{
			LogGame.LogError("计算出的sortingOrder大于最大值，当前层级已没有空间。");
		}
		return num;
	}

	private void InitWindowAfterLoaded(UIBaseWindow window, GameObject prefab, EUILayer layer)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab, _uiLayoutLevelRoot[(int)layer]);
		gameObject.name = prefab.name;
		(gameObject.transform as RectTransform).ResetRectTransform();
		window.Init(gameObject);
		gameObject.SetActive(value: false);
	}

	private void RecalcFullScreenCover(UIBaseWindow targetWindow, bool isVisible)
	{
		if (!isVisible && !targetWindow.isFullScreen)
		{
			return;
		}
		if (isVisible)
		{
			bool flag = false;
			for (int num = _allLayerWindows.Length - 1; num >= 0; num--)
			{
				List<UIBaseWindow> list = _allLayerWindows[num];
				for (int num2 = list.Count - 1; num2 >= 0; num2--)
				{
					UIBaseWindow uIBaseWindow = list.get_Item(num2);
					if (uIBaseWindow.isActive)
					{
						if (flag)
						{
							uIBaseWindow.HideOnFullScreenOpen();
						}
						if (uIBaseWindow.isFullScreen)
						{
							flag = true;
						}
					}
				}
			}
			return;
		}
		bool flag2 = false;
		int num3 = _allLayerWindows.Length - 1;
		while (num3 >= 0)
		{
			List<UIBaseWindow> list2 = _allLayerWindows[num3];
			for (int num4 = list2.Count - 1; num4 >= 0; num4--)
			{
				UIBaseWindow uIBaseWindow2 = list2.get_Item(num4);
				if (uIBaseWindow2.isActive)
				{
					uIBaseWindow2.RecoverOnFullScreenClose();
					if (uIBaseWindow2.isFullScreen)
					{
						flag2 = true;
						break;
					}
				}
			}
			if (!flag2)
			{
				num3--;
				continue;
			}
			break;
		}
	}

	private void AddIntoCache(UIBaseWindow window)
	{
		_allWindowList.Add(window);
		_allLayerWindows[(int)window.layer].Add(window);
		Type type = window.GetType();
		if (!_typeWindowsMap.TryGetValue(type, out var value))
		{
			value = new List<UIBaseWindow>();
			_typeWindowsMap.Add(type, value);
		}
		value.Add(window);
	}

	private int GetVisualFullScreenCount()
	{
		int num = 0;
		foreach (UIBaseWindow allWindow in _allWindowList)
		{
			if (allWindow.isFullScreen)
			{
				num++;
			}
		}
		return num;
	}

	private bool LoadWindowSync(UIBaseWindow window)
	{
		if (window.createConfig.blurType != UIBlurType.None && window.createConfig.blurDownSampling > 0)
		{
			LogGame.LogWarning("同步加载不支持模糊背景!");
		}
		window.isLoading = true;
		GameObject gameObject = window.resLoader.LoadABAsset<GameObject>(window.createConfig.prefabPath);
		if (gameObject == null)
		{
			window.isLoading = false;
			LogGame.LogError("UIWindow load failed:" + window.GetType().FullName);
			return false;
		}
		window.isLoading = false;
		InitWindowAfterLoaded(window, gameObject, window.layer);
		return true;
	}

	[AsyncStateMachine(typeof(_003CLoadWindowAsync_003Ed__121))]
	private UniTask<bool> LoadWindowAsync(UIBaseWindow window, bool fromPool = false)
	{
		_003CLoadWindowAsync_003Ed__121 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.window = window;
		stateMachine.fromPool = fromPool;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private async UniTaskVoid StartLoadWindowTask(UIBaseWindow window, string prefabPath, AutoResetUniTaskCompletionSource ts, uint version, bool fromPool)
	{
		_ = 2;
		try
		{
			AddAsyncLoading(window, ts);
			UniTask uniTask = window.PrepareBlurRT();
			UniTask<GameObject> prefabTask = (fromPool ? UniTask.FromResult<GameObject>(null) : window.resLoader.LoadABAssetAwait<GameObject>(prefabPath));
			await uniTask;
			GameObject gameObject = await prefabTask;
			if (window.openVersion != version || !_asyncLoading.ContainsKey(window))
			{
				return;
			}
			if (!fromPool && gameObject == null)
			{
				RemoveAsyncLoading(window, isFailed: true);
				return;
			}
			if (!fromPool)
			{
				InitWindowAfterLoaded(window, gameObject, window.layer);
			}
			if (window.openVersion == version && _asyncLoading.ContainsKey(window))
			{
				window.ApplyBlurRT();
				window.isPreloadingBackground = true;
				await window.PreloadDynamicBackground();
				if (window.openVersion == version && _asyncLoading.ContainsKey(window))
				{
					window.isPreloadingBackground = false;
					RemoveAsyncLoading(window);
				}
			}
		}
		catch (Exception ex)
		{
			if (!(ex is OperationCanceledException))
			{
				LogGame.LogException(ex);
			}
			if (window.openVersion == version && _asyncLoading.ContainsKey(window))
			{
				RemoveAsyncLoading(window, isFailed: true);
			}
		}
	}

	private void InnerShowWindowSync(UIBaseWindow window, UIBaseData data = null, OverrideWinConfig uiCreateConfig = null)
	{
		if (LoadWindowSync(window))
		{
			window.PreloadDynamicBackground().Forget();
			window.Show(data);
			RecalcFullScreenCover(window, isVisible: true);
			onUIShowHide?.Invoke(window.GetType(), window.createConfig, isShow: true, GetVisualFullScreenCount());
		}
		else
		{
			RemoveAndDispose(window);
		}
	}

	[AsyncStateMachine(typeof(_003CInnerShowWindowAsync_003Ed__124))]
	private UniTask<bool> InnerShowWindowAsync(UIBaseWindow window, UIBaseData data, bool showOpenVfx, bool fromPool = false)
	{
		_003CInnerShowWindowAsync_003Ed__124 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.window = window;
		stateMachine.data = data;
		stateMachine.showOpenVfx = showOpenVfx;
		stateMachine.fromPool = fromPool;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void ShowFadeInEfx(bool skipStartPhase)
	{
		int phase = _uiTransition.phase;
		if ((phase != 1) & skipStartPhase)
		{
			_uiTransition.Loop();
		}
		else if (phase != 0 && phase != 1 && !skipStartPhase)
		{
			_uiTransition.Start();
		}
	}

	private void TryHideFadeInEfx(bool noFadeOut = false)
	{
		if (_asyncLoading.Count == 0 && _uiTransition.phase != -1)
		{
			if (noFadeOut)
			{
				_uiTransition.Hide();
			}
			else
			{
				_uiTransition.End();
			}
		}
	}

	public bool IsWindowShowing<T>() where T : UIBaseWindow
	{
		return GetWindow<T>()?.isActive ?? false;
	}

	public bool IsAnyWindowAboveLayer(EUILayer layer)
	{
		if (_allWindowList.Count <= 0)
		{
			return false;
		}
		for (int num = _allWindowList.Count - 1; num >= 0; num--)
		{
			UIBaseWindow uIBaseWindow = _allWindowList.get_Item(num);
			if (uIBaseWindow.isActive && uIBaseWindow.layer > layer)
			{
				return true;
			}
		}
		return false;
	}

	public T GetEntityUI<T>() where T : UIEntityWindow
	{
		return GetWindow<T>();
	}

	public T GetInteractTaskUI<T>() where T : UIBaseWindow
	{
		return GetWindow<T>();
	}

	private UIBaseWindow CreateWindow(Type winType, OverrideWinConfig overrideSetting = null)
	{
		UIBaseWindow uIBaseWindow = Activator.CreateInstance(winType) as UIBaseWindow;
		InitWindowBaseInfo(uIBaseWindow, overrideSetting);
		AddIntoCache(uIBaseWindow);
		return uIBaseWindow;
	}

	[AsyncStateMachine(typeof(_003CShowWindowAsync_003Ed__132<>))]
	public UniTask<bool> ShowWindowAsync<T>(UIBaseData data = null, OverrideWinConfig overrideSetting = null) where T : UIBaseWindow, new()
	{
		_003CShowWindowAsync_003Ed__132<T> stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.data = data;
		stateMachine.overrideSetting = overrideSetting;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowWindowAsync_003Ed__133))]
	public UniTask<bool> ShowWindowAsync(Type windowType, UIBaseData data = null, OverrideWinConfig overrideSetting = null)
	{
		_003CShowWindowAsync_003Ed__133 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<bool>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.windowType = windowType;
		stateMachine.data = data;
		stateMachine.overrideSetting = overrideSetting;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CShowWindowFromPoolAsync_003Ed__134))]
	private UniTask<(bool, bool)> ShowWindowFromPoolAsync(Type windowType, UIBaseData data, OverrideWinConfig overrideConfig)
	{
		_003CShowWindowFromPoolAsync_003Ed__134 stateMachine = default;
		stateMachine._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, bool)>.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.windowType = windowType;
		stateMachine.data = data;
		stateMachine.overrideConfig = overrideConfig;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private bool ShowWindowFromPoolSync(Type windowType, UIBaseData data, OverrideWinConfig overrideConfig)
	{
		if (PrepareWindowFromPool(windowType, overrideConfig, out var window))
		{
			window.PrepareAndApplyBlurSync();
			window.PreloadDynamicBackground().Forget();
			window.Show(data);
			RecalcFullScreenCover(window, isVisible: true);
			onUIShowHide?.Invoke(windowType, window.createConfig, isShow: true, GetVisualFullScreenCount());
			return true;
		}
		return false;
	}

	private bool PrepareWindowFromPool(Type windowType, OverrideWinConfig overrideConfig, out UIBaseWindow window)
	{
		if (!_permanentPool.Remove(windowType, out var value))
		{
			value = _uiPool.Obtain(windowType);
		}
		if (value != null)
		{
			value.SetOverrideConfigBeforeOnInit(overrideConfig);
			int sortingOrder = DistributeTopOrder(value.layer);
			value.SetSortingOrder(sortingOrder);
			AddIntoCache(value);
			window = value;
			return true;
		}
		window = null;
		return false;
	}

	public void ShowWindow<T>(UIBaseData data = null, OverrideWinConfig overrideConfig = null) where T : UIBaseWindow, new()
	{
		ShowWindowAsync<T>(data, overrideConfig).Forget();
	}

	public void ShowWindowSync<T>(UIBaseData data = null, OverrideWinConfig overrideConfig = null) where T : UIBaseWindow, new()
	{
		ShowWindowSync(typeof(T), data, overrideConfig);
	}

	public void ShowWindowSync(Type windowType, UIBaseData data = null, OverrideWinConfig overrideConfig = null)
	{
		if (!_isClosingAll)
		{
			UIBaseWindow window = GetWindow(windowType);
			if (window != null && !window.createConfig.allowMultiple)
			{
				CloseWindow(window);
			}
			if (!ShowWindowFromPoolSync(windowType, data, overrideConfig))
			{
				UIBaseWindow window2 = CreateWindow(windowType, overrideConfig);
				InnerShowWindowSync(window2, data, overrideConfig);
			}
		}
	}

	public void CloseWindow(UIBaseWindow window)
	{
		if (window == null)
		{
			LogGame.LogError("关闭UI出错，window is null.");
		}
		else
		{
			FinalCloseWindow(window);
		}
	}

	private void FinalCloseWindow(UIBaseWindow window)
	{
		if (_allWindowList.Contains(window))
		{
			if (!RemoveAsyncLoading(window, isFailed: true))
			{
				RemoveAndDispose(window);
				RecalcFullScreenCover(window, isVisible: false);
			}
			onUIShowHide?.Invoke(window.GetType(), window.createConfig, isShow: false, GetVisualFullScreenCount());
		}
	}

	public void CloseWindow<T>() where T : UIBaseWindow
	{
		CloseWindow(typeof(T));
	}

	public void CloseWindow(Type wintype)
	{
		if (_typeWindowsMap.TryGetValue(wintype, out var value))
		{
			for (int num = value.Count - 1; num >= 0; num--)
			{
				UIBaseWindow window = value.get_Item(num);
				CloseWindow(window);
			}
		}
	}

	public void GetWindowByBusinessType(int type, List<UIBaseWindow> result)
	{
		if (result == null || result.Count > 0)
		{
			LogGame.LogError("入参 result 只能是非空，长度为0的List。");
			return;
		}
		foreach (UIBaseWindow allWindow in _allWindowList)
		{
			if (allWindow.businessType == type)
			{
				result.Add(allWindow);
			}
		}
	}

	public void SetWindowOutOfScreen(List<UIBaseWindow> windows, bool outOfScreen)
	{
		if (windows == null)
		{
			LogGame.LogError("入参 windows 不能为null。");
			return;
		}
		foreach (UIBaseWindow window in windows)
		{
			if (window != null && !window.isDisposed && _allWindowList.Contains(window))
			{
				window.SetOutOfScreen(outOfScreen);
			}
		}
	}

	public void CloseAllWindow()
	{
		if (_isClosingAll)
		{
			return;
		}
		_isClosingAll = true;
		List<UIBaseWindow> list = ListPool<UIBaseWindow>.Get();
		try
		{
			list.AddRange(_allWindowList);
			foreach (UIBaseWindow item in list)
			{
				FinalCloseWindow(item);
			}
			ClearLoadingLock();
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
		}
		finally
		{
			ListPool<UIBaseWindow>.Put(list);
			_isClosingAll = false;
		}
		onCloseAll?.Invoke();
	}

	private void InvokeKeyEvent()
	{
		if (!Input.GetKeyUp(KeyCode.Escape) || Time.unscaledTime - _lastEscapeTime < 0.3f || _allLayerWindows[6].Count > 0 || (escapeBlockChecker != null && escapeBlockChecker()))
		{
			return;
		}
		_lastEscapeTime = Time.unscaledTime;
		bool flag = false;
		for (int num = _allLayerWindows.Length - 1; num >= 0; num--)
		{
			List<UIBaseWindow> list = _allLayerWindows[num];
			for (int num2 = list.Count - 1; num2 >= 0; num2--)
			{
				UIBaseWindow uIBaseWindow = list.get_Item(num2);
				if (uIBaseWindow.isActive && uIBaseWindow.EscapeBack())
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				break;
			}
		}
		if (!flag)
		{
			exitGame?.Invoke();
		}
	}

	private void OnUpdate4Windows(float deltaTime, float unscaledDeltaTime)
	{
		if (_allWindowList.Count <= 0)
		{
			return;
		}
		UIBaseWindow uIBaseWindow = null;
		for (int num = _allWindowList.Count - 1; num >= 0; num--)
		{
			uIBaseWindow = _allWindowList.get_Item(num);
			if (uIBaseWindow.isUpdate)
			{
				uIBaseWindow.Update(deltaTime, unscaledDeltaTime);
			}
		}
	}

	private void OnLateUpdate4Windows()
	{
		if (_allWindowList.Count <= 0)
		{
			return;
		}
		UIBaseWindow uIBaseWindow = null;
		for (int num = _allWindowList.Count - 1; num >= 0; num--)
		{
			uIBaseWindow = _allWindowList.get_Item(num);
			if (uIBaseWindow.isLateUpdate)
			{
				uIBaseWindow.LateUpdate();
			}
		}
	}

	private void OnLateUpdate4OptimizeFullScreen()
	{
		bool flag = false;
		foreach (UIBaseWindow allWindow in _allWindowList)
		{
			if (allWindow.isFullScreenCtrlRender)
			{
				flag = true;
				break;
			}
		}
		if (_cacheIsFullScreenShowing != flag)
		{
			_cacheIsFullScreenShowing = flag;
			GameRenderLOD.Instance.OnFullScreenUIEnabled(flag);
		}
	}

	public bool IsFullScreenShowing()
	{
		foreach (UIBaseWindow allWindow in _allWindowList)
		{
			if (allWindow.isActive && allWindow.isFullScreen && allWindow.isVisible)
			{
				return true;
			}
		}
		return false;
	}
}
