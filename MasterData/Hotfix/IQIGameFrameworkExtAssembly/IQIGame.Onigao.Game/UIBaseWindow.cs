using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.GameAOT;
using UnityEngine;
using UnityEngine.EventSystems;

namespace IQIGame.Onigao.Game;

public abstract class UIBaseWindow : UIBaseNode
{
	protected ResLoader _resLoader;

	private UIBaseData _cacheShowParam;

	private OverrideWinConfig _overrideConfig;

	private bool _uiBgAdapterChecked;

	private UIBackgroundAdapter _blurBgAdapter;

	private ExImage _imgInternalUICover;

	private RenderTexture _tempBlurRt;

	private uint _blurRtDelayTimer;

	private PointerEventData _tempPointerEventData;

	public static readonly Vector3 InvisibleOffset = new Vector3(100000f, 0f, 0f);

	private bool _isInScreen = true;

	private bool _hasOutPosition;

	private Vector3 _outOfScreenPosition;

	protected List<UnityEngine.Object> _objectsDisabledByFullScreen = new List<UnityEngine.Object>();

	private HashSet<int> _canvasHideFlags = new HashSet<int>();

	private CanvasGroup _canvasHideGroup;

	public bool isVisible
	{
		get
		{
			if (_isInScreen)
			{
				return isActive;
			}
			return false;
		}
	}

	[Obsolete]
	protected UIBaseData _data => _cacheShowParam;

	internal bool isLoading { get; set; }

	internal uint openVersion { get; set; }

	internal bool isPreloadingBackground { get; set; }

	public abstract IUICreateConfig createConfig { get; }

	public int sortOrder { get; internal set; }

	public string sortLayerName { get; private set; }

	public ExCanvas canvasEx { get; private set; }

	public override ResLoader resLoader => _resLoader;

	public bool permanent => createConfig.permanent;

	public virtual bool isFullScreen => createConfig.isFullScreen;

	public virtual bool isFullScreenCtrlRender
	{
		get
		{
			if (isActive && isFullScreen)
			{
				return isVisible;
			}
			return false;
		}
	}

	public EUILayer layer
	{
		get
		{
			if (_overrideConfig == null)
			{
				return createConfig.layer;
			}
			return _overrideConfig.layer;
		}
	}

	public bool isHideByFullScreen { get; private set; }

	public int businessType => createConfig.businessType;

	protected bool isInitedDisplay => (object)gameObject != null;

	public UIBackgroundAdapter blurBgAdapter
	{
		get
		{
			if (gameObject == null)
			{
				return null;
			}
			if (!_uiBgAdapterChecked)
			{
				UIBackgroundAdapter[] componentsInChildren = gameObject.GetComponentsInChildren<UIBackgroundAdapter>(includeInactive: true);
				if (componentsInChildren.Length == 1)
				{
					_blurBgAdapter = componentsInChildren[0];
				}
				else if (componentsInChildren.Length != 0)
				{
					UIBackgroundAdapter[] array = componentsInChildren;
					foreach (UIBackgroundAdapter uIBackgroundAdapter in array)
					{
						if (uIBackgroundAdapter.specifiedAsBlur)
						{
							_blurBgAdapter = uIBackgroundAdapter;
							break;
						}
					}
				}
				_uiBgAdapterChecked = true;
			}
			return _blurBgAdapter;
		}
	}

	public void InitBase(ResLoader resloader, OverrideWinConfig overrideConfig)
	{
		_resLoader = resloader;
		SetOverrideConfigBeforeOnInit(overrideConfig);
		createConfig?.Init();
		if (createConfig == null)
		{
			LogGame.LogError("UI Window Create Setting is null:" + GetType().FullName);
		}
		else
		{
			sortLayerName = layer.ToString();
		}
	}

	public void SetOverrideConfigBeforeOnInit(OverrideWinConfig overrideConfig)
	{
		_overrideConfig = overrideConfig;
	}

	public virtual bool SetSortingOrder(int sortOrder)
	{
		int num = this.sortOrder;
		bool flag = sortOrder != num;
		if (flag)
		{
			this.sortOrder = sortOrder;
			canvasEx.SetSortOrder(sortLayerName, this.sortOrder);
		}
		return flag;
	}

	public virtual bool EscapeBack()
	{
		if (gameObject == null)
		{
			return false;
		}
		ExButtonBack[] componentsInChildren = gameObject.GetComponentsInChildren<ExButtonBack>(includeInactive: false);
		bool flag = false;
		int num = componentsInChildren.Length - 1;
		while (num >= 0)
		{
			ExButtonBack exButtonBack = componentsInChildren[num];
			bool flag2 = exButtonBack != null && exButtonBack.gameObject.activeSelf;
			if (flag2)
			{
				EventSystem current = EventSystem.current;
				_tempPointerEventData = _tempPointerEventData ?? new PointerEventData(current);
				_tempPointerEventData.Reset();
				RectTransform rectTransform = (RectTransform)exButtonBack.transform;
				Vector3 position = rectTransform.TransformPoint(rectTransform.rect.center);
				_tempPointerEventData.position = ManagerCenter.UI.UICamera.WorldToScreenPoint(position);
				List<RaycastResult> list = new List<RaycastResult>();
				current.RaycastAll(_tempPointerEventData, list);
				foreach (RaycastResult item in list)
				{
					if (item.gameObject.GetComponentInParent<ExButtonBack>() == exButtonBack)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					num--;
					continue;
				}
				_tempPointerEventData.Reset();
				ExecuteEvents.Execute(exButtonBack.gameObject, _tempPointerEventData, ExecuteEvents.submitHandler);
			}
			return flag2;
		}
		return false;
	}

	public void Init(GameObject gameObject)
	{
		Init(gameObject, this);
	}

	protected override void InitDisplay(GameObject gameObject)
	{
		base.InitDisplay(gameObject);
		if (gameObject.TryGetComponent<CanvasGroup>(out _canvasHideGroup))
		{
			LogGame.LogError("窗口 " + gameObject.name + " 根节点上不允许有CanvasGroup，请将业务 CanvasGroup 及其动画绑定移到二级节点。");
		}
		else
		{
			_canvasHideGroup = gameObject.AddComponent<CanvasGroup>();
		}
		_canvasHideGroup.enabled = false;
		_canvasHideGroup.alpha = 0f;
		_canvasHideGroup.interactable = false;
		_canvasHideGroup.blocksRaycasts = false;
		canvasEx = base.gameObject.GetComponent<ExCanvas>();
		if (canvasEx == null)
		{
			canvasEx = base.gameObject.AddComponent<ExCanvas>();
			ExCanvas[] componentsInChildren = base.gameObject.GetComponentsInChildren<ExCanvas>();
			foreach (ExCanvas exCanvas in componentsInChildren)
			{
				if (exCanvas != canvasEx)
				{
					exCanvas.SetParentCanvas(canvasEx);
				}
			}
		}
		canvasEx.currCav.overrideSorting = true;
		canvasEx.SetSortOrder(sortLayerName, sortOrder);
		if (isHideByFullScreen)
		{
			HideOnFullScreenOpen(isForce: true);
		}
	}

	public UniTask PrepareBlurRT()
	{
		CancelBlurRtRelay();
		if (_tempBlurRt != null)
		{
			RenderBlurUtil.ReleaseBlurRT(createConfig.prefabName);
			_tempBlurRt = null;
		}
		if (createConfig.blurType != UIBlurType.None && createConfig.blurDownSampling > 0)
		{
			_tempBlurRt = RenderBlurUtil.GetBlurTexAsyncReadBackNoWait(createConfig.prefabName, createConfig.blurType == UIBlurType.All, createConfig.blurDownSampling);
		}
		_blurRtDelayTimer = ManagerCenter.Timer.StartOneTimer(2f, TimerType.Frame);
		return _blurRtDelayTimer.AwaitTimer();
	}

	public void CancelBlurRtRelay()
	{
		if (_blurRtDelayTimer != 0)
		{
			uint blurRtDelayTimer = _blurRtDelayTimer;
			_blurRtDelayTimer = 0u;
			blurRtDelayTimer.StopTimer();
		}
	}

	public void ApplyBlurRT()
	{
		if (_tempBlurRt != null)
		{
			if (blurBgAdapter == null)
			{
				LogGame.LogError("UI Config里开启了模糊背景，但UI上找不到挂载了UIBackgroundAdapter组件的背景图片节点");
			}
			else
			{
				blurBgAdapter.SetBlurRT(_tempBlurRt, createConfig.prefabName);
			}
			_tempBlurRt = null;
		}
	}

	public void PrepareAndApplyBlurSync()
	{
		if (_tempBlurRt != null)
		{
			RenderBlurUtil.ReleaseBlurRT(createConfig.prefabName);
			_tempBlurRt = null;
		}
		if (createConfig.blurType != UIBlurType.None && createConfig.blurDownSampling > 0)
		{
			_tempBlurRt = RenderBlurUtil.GetBlurTexSync(createConfig.prefabName, createConfig.blurType == UIBlurType.All, createConfig.blurDownSampling);
		}
		ApplyBlurRT();
	}

	[Obsolete]
	protected virtual UIBaseData OnGetLeaveData()
	{
		return null;
	}

	public virtual UniTask PreloadDynamicBackground()
	{
		return UniTask.CompletedTask;
	}

	public void Show(UIBaseData data)
	{
		Show();
		ClearShowParam();
		_cacheShowParam = data;
		OnShow(data);
		ApplyOutOfScreen();
	}

	internal void SetOutOfScreen(bool visible)
	{
		if (!isDisposed)
		{
			_isInScreen = visible;
			ApplyOutOfScreen();
		}
	}

	private void ApplyOutOfScreen()
	{
		if (transform == null)
		{
			return;
		}
		bool hasOutPosition = _hasOutPosition;
		if (_isInScreen)
		{
			if (_hasOutPosition)
			{
				transform.anchoredPosition3D = _outOfScreenPosition;
				_hasOutPosition = false;
			}
		}
		else if (isActive && !_hasOutPosition)
		{
			_outOfScreenPosition = transform.anchoredPosition3D;
			_hasOutPosition = true;
			transform.anchoredPosition3D = _outOfScreenPosition + InvisibleOffset;
		}
		if (isActive && hasOutPosition != _hasOutPosition)
		{
			OnOutOfScreen(_hasOutPosition);
		}
	}

	private void ResetVisibility()
	{
		_isInScreen = true;
		ApplyOutOfScreen();
		_hasOutPosition = false;
		_outOfScreenPosition = default;
	}

	protected override void OnShow()
	{
	}

	protected abstract void OnShow(UIBaseData data);

	public override void Hide()
	{
		CancelBlurRtRelay();
		RecoverOnFullScreenClose();
		base.Hide();
		ResetVisibility();
		ClearShowParam();
		_overrideConfig = null;
		blurBgAdapter?.ReleaseRt();
		if (_tempBlurRt != null)
		{
			RenderBlurUtil.ReleaseBlurRT(createConfig.prefabName);
			_tempBlurRt = null;
		}
		RecoverCanvasHide();
	}

	public void HideOnFullScreenOpen(bool isForce = false)
	{
		if (isHideByFullScreen && !isForce)
		{
			return;
		}
		isHideByFullScreen = true;
		if (!isInitedDisplay)
		{
			return;
		}
		HideCanvas(isHide: true, 0);
		List<Renderer> list = ListPool<Renderer>.Get();
		gameObject.GetComponentsInChildren(includeInactive: true, list);
		foreach (Renderer item in list)
		{
			if (item.enabled && item.gameObject.activeInHierarchy)
			{
				item.enabled = false;
				_objectsDisabledByFullScreen.Add(item);
			}
		}
		ListPool<Renderer>.Put(list);
		List<Camera> list2 = ListPool<Camera>.Get();
		gameObject.GetComponentsInChildren(includeInactive: true, list2);
		foreach (Camera item2 in list2)
		{
			if (item2.enabled && item2.gameObject.activeInHierarchy)
			{
				item2.enabled = false;
				_objectsDisabledByFullScreen.Add(item2);
			}
		}
		ListPool<Camera>.Put(list2);
		List<IUIPausable> list3 = ListPool<IUIPausable>.Get();
		gameObject.GetComponentsInChildren(includeInactive: true, list3);
		foreach (IUIPausable item3 in list3)
		{
			if (item3 is Behaviour { enabled: not false } behaviour && behaviour.gameObject.activeInHierarchy)
			{
				item3.Pause();
				_objectsDisabledByFullScreen.Add(behaviour);
			}
		}
		ListPool<IUIPausable>.Put(list3);
		OnOccluded();
	}

	public void RecoverOnFullScreenClose()
	{
		if (!isHideByFullScreen)
		{
			return;
		}
		isHideByFullScreen = false;
		if (!isInitedDisplay)
		{
			return;
		}
		HideCanvas(isHide: false, 0);
		foreach (UnityEngine.Object item in _objectsDisabledByFullScreen)
		{
			if (!(item != null))
			{
				continue;
			}
			if (item is Renderer)
			{
				(item as Renderer).enabled = true;
			}
			else if (item is Behaviour)
			{
				if (item is IUIPausable)
				{
					(item as IUIPausable).Resume();
				}
				else
				{
					(item as Behaviour).enabled = true;
				}
			}
		}
		_objectsDisabledByFullScreen.Clear();
		OnRevealed();
	}

	protected void HideCanvas(bool isHide, int hideFlag)
	{
		if (isHide)
		{
			_canvasHideFlags.Add(hideFlag);
		}
		else
		{
			_canvasHideFlags.Remove(hideFlag);
		}
		_canvasHideGroup.enabled = _canvasHideFlags.Count != 0;
	}

	protected void RecoverCanvasHide()
	{
		_canvasHideFlags.Clear();
		if (_canvasHideGroup != null)
		{
			_canvasHideGroup.enabled = false;
		}
	}

	protected virtual void OnOutOfScreen(bool isOutOfScreen)
	{
	}

	protected virtual void OnOccluded()
	{
	}

	protected virtual void OnRevealed()
	{
	}

	private void ClearShowParam()
	{
		if (_cacheShowParam != null)
		{
			ClassPool.PutAutoType(_cacheShowParam);
			_cacheShowParam = null;
		}
	}

	public override void Dispose()
	{
		_canvasHideGroup = null;
		canvasEx = null;
		_uiBgAdapterChecked = false;
		_blurBgAdapter = null;
		_tempPointerEventData = null;
		ResLoader resLoader = _resLoader;
		_resLoader = null;
		base.Dispose();
		ResetVisibility();
		CancelBlurRtRelay();
		resLoader?.Put2Pool();
	}

	public void CancelLoad()
	{
		ResetVisibility();
		CancelBlurRtRelay();
		if (_tempBlurRt != null)
		{
			RenderBlurUtil.ReleaseBlurRT(createConfig.prefabName);
			_tempBlurRt = null;
		}
		ResLoader resLoader = _resLoader;
		_resLoader = null;
		resLoader?.Put2Pool();
	}

	public void SetInternalUICover(bool isActive)
	{
		if (!(_imgInternalUICover == null) || isActive)
		{
			if (_imgInternalUICover == null)
			{
				GameObject gameObject = new GameObject("InternalUICover", typeof(ExImage));
				Transform transform = gameObject.transform;
				transform.SetParent(base.transform, worldPositionStays: false);
				RectTransform obj = transform as RectTransform;
				Vector2 anchorMax = (obj.anchorMin = Vector2.one * 0.5f);
				obj.anchorMax = anchorMax;
				obj.localPosition = Vector2.zero;
				obj.sizeDelta = ManagerCenter.UI.BackgroundStretchSize;
				_imgInternalUICover = gameObject.GetOrAddComponent<ExImage>();
				_imgInternalUICover.color = new Color(0f, 0f, 0f, 1f / 255f);
			}
			_imgInternalUICover.transform.SetAsLastSibling();
			_imgInternalUICover.SetActive(isActive);
		}
	}

	public virtual void Close()
	{
		ManagerCenter.UI.CloseWindow(this);
	}
}
