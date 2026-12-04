#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

namespace CSnap.UIFramework;

public abstract class AUIScreenController<TProps> : MonoBehaviour, IUIScreenController, ISerializationCallbackReceiver, IHudStateMaskInterface where TProps : IScreenProperties
{
	public enum UpdateFrequency
	{
		EveryFrame = 1,
		EveryTwoFrames,
		EveryThreeFrames,
		EveryFourFrames
	}

	[Header("Screen properties")]
	[Tooltip("This is the data payload and settings for this screen. You can rig this directly in a prefab and/or pass it when you show this screen")]
	[SerializeField]
	private TProps properties;

	private CanvasGroup _canvasGroup;

	private List<APanelController> childPanels = new List<APanelController>();

	private IUIScreenController parentUI;

	private Animation _anim;

	private bool isShow;

	private bool isFadeIn;

	private bool isFadeOut;

	private bool isDestroyed;

	private UILayer _curUILayer;

	[SerializeField]
	private string _animName_fadeIn;

	[SerializeField]
	private string _animName_fadeOut;

	private Coroutine _animCoroutine;

	[SerializeField]
	private string _animName_idle;

	[SerializeField]
	private Canvas _canvas;

	[Header("自定义SortingOrder")]
	[Tooltip("选了后对Canvas的SortingOrder配置才会生效， 建议1000以内")]
	public bool customSortingOrder;

	private int _sortingOrder;

	private int _updateFrame;

	private int _lateUpdateFrame;

	private UpdateFrequency updateFrequency = UpdateFrequency.EveryFrame;

	private UpdateFrequency lateUpdateFrequency = UpdateFrequency.EveryFrame;

	private Transform childPanelTrans;

	private bool _isOpenInHistory;

	private bool _isCloseToHistory;

	private int _closedChildNum;

	private bool isUpdate;

	private bool isLateUpdate;

	private bool isFixedUpdate;

	private Action _eventOnOpen;

	private Action<string> _eventOnShow;

	private TweenerCore<float, float, FloatOptions> _canvasAlphaTween;

	private bool _canvasShow = true;

	public bool IsShow => isShow;

	public bool IsFadeing
	{
		get
		{
			if (!isFadeIn)
			{
				return isFadeOut;
			}
			return true;
		}
	}

	public bool IsFadeIn => isFadeIn;

	public bool IsFadeOut => isFadeOut;

	public bool IsDestroyed => isDestroyed;

	protected Animation Anim
	{
		get
		{
			if (_anim == null)
			{
				_anim = transform.GetComponent<Animation>();
			}
			return _anim;
		}
	}

	protected string AnimName_fadeIn
	{
		get
		{
			return _animName_fadeIn;
		}
		set
		{
			_animName_fadeIn = value;
		}
	}

	protected string AnimName_fadeOut
	{
		get
		{
			if (string.IsNullOrEmpty(_animName_fadeOut))
			{
				_animName_fadeOut = $"Ani_{transform.name}_Out";
			}
			return _animName_fadeOut;
		}
		set
		{
			_animName_fadeOut = value;
		}
	}

	protected string AnimName_idle
	{
		get
		{
			if (string.IsNullOrEmpty(_animName_idle))
			{
				_animName_idle = $"Ani_{transform.name}_Idle";
			}
			return _animName_idle;
		}
		set
		{
			_animName_idle = value;
		}
	}

	public bool IsVisible { get; private set; }

	protected TProps Properties
	{
		get
		{
			return properties;
		}
		set
		{
			properties = value;
		}
	}

	public UIFrame UiFrame { get; set; }

	public bool IsInCache { get; set; }

	public string ScreenId { get; set; }

	public bool IsLanguageDirty { get; set; }

	public Canvas canvas => _canvas;

	public int layer { get; private set; }

	public int SortingOrder
	{
		get
		{
			if (!(_canvas == null))
			{
				return _canvas.sortingOrder;
			}
			return _sortingOrder;
		}
		set
		{
			_sortingOrder = value;
			if (_canvas != null)
			{
				_canvas.sortingOrder = value;
				onSortingOrderChanged?.Invoke(this, value);
			}
		}
	}

	public int ChildLayerOffset { get; set; }

	public int ChildPanelCount => childPanels.Count;

	public List<APanelController> ChildPanels => childPanels;

	public IUIScreenController ParentUI
	{
		get
		{
			return parentUI;
		}
		set
		{
			parentUI = value;
		}
	}

	public bool IsOpenInHistory => _isOpenInHistory;

	public bool IsCloseToHistory => _isCloseToHistory;

	public Action<IUIScreenController> InTransitionBegin { get; set; }

	public Action<IUIScreenController> OutTransitionBegin { get; set; }

	public Action<IUIScreenController> InTransitionFinished { get; set; }

	public Action<IUIScreenController> OutTransitionFinished { get; set; }

	public Action<IUIScreenController> CloseRequest { get; set; }

	public Action<IUIScreenController> ScreenDestroyed { get; set; }

	public Action<IHUDUpdateWithWorld> OnBattleScreenRegister { get; set; }

	public Action<IHUDUpdateWithWorld> OnBattleScreenUnRegister { get; set; }

	public Action<IHUDUpdateWithWorld, bool> ECSWorldCompleted { get; set; }

	public bool IsDirtyByHudStateChange { get; set; }

	public event Action<IUIScreenController, int> onSortingOrderChanged;

	public event Action EventOnOpen
	{
		add
		{
			_eventOnOpen = (Action)Delegate.Combine(_eventOnOpen, value);
			if (IsVisible)
			{
				value();
			}
		}
		remove
		{
			_eventOnOpen = (Action)Delegate.Remove(_eventOnOpen, value);
		}
	}

	public event Action EventDoClose;

	public event Action EventOnClose;

	public event Action<string> EventOnShow
	{
		add
		{
			_eventOnShow = (Action<string>)Delegate.Combine(_eventOnShow, value);
			if (IsShow)
			{
				value(ScreenId);
			}
		}
		remove
		{
			_eventOnShow = (Action<string>)Delegate.Remove(_eventOnShow, value);
		}
	}

	public event Action<string> EventOnHide;

	public IUIScreenController GetParentUI()
	{
		return parentUI;
	}

	public void OnBeforeSerialize()
	{
		if (this != null)
		{
			TryGetComponent<Canvas>(out _canvas);
		}
	}

	public void OnAfterDeserialize()
	{
	}

	private void Awake()
	{
		Init();
	}

	private void Init()
	{
		isDestroyed = false;
		IsLanguageDirty = true;
		_canvasGroup = transform.GetComponent<CanvasGroup>();
		if (_canvas != null)
		{
			_canvas.overrideSorting = true;
			_canvas.sortingLayerName = "UI";
		}
		isUpdate = false;
		isLateUpdate = false;
		isFixedUpdate = false;
		_anim = transform.GetComponent<Animation>();
		AddMonoData();
		AddListeners();
		OnInit();
	}

	protected virtual bool CheckCanOpen()
	{
		return true;
	}

	public void OpenInHistory(bool playAnim = false, IScreenProperties props = null)
	{
		_isOpenInHistory = true;
		if (!playAnim && Anim != null && _anim.get_Item(AnimName_fadeIn) != null)
		{
			float length = _anim.GetClip(AnimName_fadeIn).length;
			_anim.Play(AnimName_fadeIn);
			_anim.get_Item(AnimName_fadeIn).time = length;
			_anim.get_Item(AnimName_fadeIn).speed = 0f;
			_anim.Sample();
			_anim.Stop();
			_anim.get_Item(AnimName_fadeIn).speed = 1f;
		}
		Open(playAnim, props);
	}

	public void Open(bool playAnim = false, IScreenProperties props = null)
	{
		if (!CheckCanOpen())
		{
			Debug.LogError("CheckCanOpen false! (" + (props?.GetType())?.ToString() + " instead of " + typeof(TProps)?.ToString() + ")");
			return;
		}
		if (props != null)
		{
			if (!(props is TProps))
			{
				Debug.LogError("Properties passed have wrong type! (" + props.GetType()?.ToString() + " instead of " + typeof(TProps)?.ToString() + ")");
				return;
			}
			SetProperties((TProps)props);
		}
		UiFrame.ReparentScreen(this, transform);
		HierarchyFixOnShow();
		OnPropertiesSet();
		ResetLayer();
		_isCloseToHistory = false;
		_closedChildNum = 0;
		OnOpen();
		IsVisible = true;
		_eventOnOpen?.Invoke();
		DoAnimation(playAnim, OnTransitionInFinished, isFadeIn: true);
		if (childPanels.Count > 0)
		{
			List<APanelController> list = new List<APanelController>();
			foreach (APanelController childPanel in childPanels)
			{
				list.Add(childPanel);
				if (childPanel.ParentUI != null && childPanel.ParentUI != this)
				{
					if (childPanel.isFadeOut)
					{
						childPanel.Close();
					}
					childPanel.ParentUI = null;
				}
				childPanel.ParentUI = this;
			}
			foreach (APanelController item in list)
			{
				if (_isOpenInHistory)
				{
					item.OpenInHistory(playAnim, item.properties);
				}
				else
				{
					item.Open(playAnim, item.properties);
				}
				item.transform.SetParent(childPanelTrans, worldPositionStays: false);
			}
		}
		IsLanguageDirty = false;
		Reset();
	}

	public void Show()
	{
		if (_canvasGroup != null)
		{
			_canvasGroup.alpha = 1f;
			if (!properties.IgnoreRaycasts)
			{
				_canvasGroup.blocksRaycasts = true;
			}
		}
		if (!isShow)
		{
			isShow = true;
			OnShow();
			_eventOnShow?.Invoke(ScreenId);
		}
	}

	public void Reset()
	{
		OnReset();
	}

	public void UIUpdate()
	{
		if (updateFrequency == UpdateFrequency.EveryFrame)
		{
			OnUpdate();
			return;
		}
		_updateFrame++;
		if (_updateFrame % (int)updateFrequency == 0)
		{
			_updateFrame = 0;
			OnUpdate();
		}
	}

	public void UILateUpdate()
	{
		if (lateUpdateFrequency == UpdateFrequency.EveryFrame)
		{
			OnLateUpdate();
			return;
		}
		_lateUpdateFrame++;
		if (_lateUpdateFrame % (int)lateUpdateFrequency == 0)
		{
			_lateUpdateFrame = 0;
			OnLateUpdate();
		}
	}

	public void UIFixedUpdate()
	{
		OnFixedUpdate();
	}

	public void Hide()
	{
		if (!isShow)
		{
			return;
		}
		isShow = false;
		_updateFrame = 0;
		_lateUpdateFrame = 0;
		if (_canvasGroup != null)
		{
			_canvasGroup.alpha = 0f;
			if (!properties.IgnoreRaycasts)
			{
				_canvasGroup.blocksRaycasts = false;
			}
		}
		OnHide();
		EventOnHide?.Invoke(ScreenId);
	}

	public void SetCanvasGroup(float value)
	{
		if (_canvasGroup != null)
		{
			_canvasGroup.alpha = value;
		}
	}

	public void SetCanvasGroup(float value, bool clickable = true)
	{
		if (_canvasGroup != null)
		{
			_canvasGroup.alpha = value;
			_canvasGroup.blocksRaycasts = clickable;
		}
	}

	public void SetCanvasRaycasts(bool clickable)
	{
		if (_canvasGroup != null)
		{
			_canvasGroup.blocksRaycasts = clickable;
		}
	}

	public void SetCanvasGroup(bool show, float time = 0f)
	{
		if (!_canvasGroup)
		{
			return;
		}
		_canvasGroup.blocksRaycasts = show;
		if (show != _canvasShow)
		{
			if (_canvasAlphaTween != null)
			{
				_canvasAlphaTween.Kill();
				_canvasAlphaTween = null;
			}
			_canvasShow = show;
			int num = (show ? 1 : 0);
			_canvasAlphaTween = DOTween.To(() => _canvasGroup.alpha, (float value) =>
			{
				_canvasGroup.alpha = value;
			}, num, time).SetEase(Ease.InQuad);
		}
	}

	public void CloseToHistory(bool animate = false)
	{
		_isCloseToHistory = true;
		Close(animate);
	}

	public void Close(bool animate = false)
	{
		if (isUpdate)
		{
			RemoveUpdate();
		}
		if (isLateUpdate)
		{
			RemoveLateUpdate();
		}
		if (isFixedUpdate)
		{
			RemoveFixedUpdate();
		}
		isUpdate = false;
		isLateUpdate = false;
		isFixedUpdate = false;
		_isOpenInHistory = false;
		_ = APanelController.OpenUIPanelDebug;
		if (_canvasAlphaTween != null)
		{
			_canvasAlphaTween.Kill();
			_canvasAlphaTween = null;
			_canvasGroup.alpha = 1f;
			_canvasShow = true;
		}
		if (_canvasGroup != null)
		{
			_canvasGroup.blocksRaycasts = false;
		}
		ReduceLayer();
		EventDoClose?.Invoke();
		DoAnimation(animate, OnTransitionOutFinished, isFadeIn: false);
		List<APanelController> list = new List<APanelController>();
		foreach (APanelController childPanel in childPanels)
		{
			list.Add(childPanel);
		}
		for (int i = 0; i < list.Count; i++)
		{
			APanelController aPanelController = list.get_Item(i);
			if (!aPanelController.IsFadeOut)
			{
				if (_isCloseToHistory)
				{
					aPanelController.CloseToHistory(animate);
				}
				else
				{
					aPanelController.Close(animate);
				}
			}
		}
	}

	public void Clear()
	{
		if (gameObject != null)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
	}

	private void OnDestroy()
	{
		if (_anim != null)
		{
			_anim.Stop();
		}
		if (isUpdate)
		{
			RemoveUpdate();
		}
		if (isLateUpdate)
		{
			RemoveLateUpdate();
		}
		if (isFixedUpdate)
		{
			RemoveFixedUpdate();
		}
		isUpdate = false;
		isLateUpdate = false;
		isFixedUpdate = false;
		OnClear();
		if (ScreenDestroyed != null)
		{
			ScreenDestroyed(this);
		}
		InTransitionBegin = null;
		OutTransitionBegin = null;
		InTransitionFinished = null;
		OutTransitionFinished = null;
		CloseRequest = null;
		ScreenDestroyed = null;
		childPanelTrans = null;
		RemoveListeners();
		_animCoroutine = null;
		StopAllCoroutines();
		isDestroyed = true;
	}

	public void CloseUI()
	{
		CloseRequest(this);
	}

	protected void AddUpdate(int tick = 0)
	{
		isUpdate = true;
		UiFrame.AddUpdate(this, tick);
	}

	protected void AddLateUpdate(int tick = 0)
	{
		isLateUpdate = true;
		UiFrame.AddLateUpdate(this, tick);
	}

	protected void AddFixedUpdate(int tick = 0)
	{
		isFixedUpdate = true;
		UiFrame.AddFixedUpdate(this, tick);
	}

	protected void RemoveUpdate()
	{
		UiFrame.RemoveUpdate(this);
	}

	protected void RemoveLateUpdate()
	{
		UiFrame.RemoveLateUpdate(this);
	}

	protected void RemoveFixedUpdate()
	{
		UiFrame.RemoveFixedUpdate(this);
	}

	public void SetChildPanelTransForce(Transform trans)
	{
		if (childPanelTrans == null && trans != null)
		{
			childPanelTrans = trans;
			childPanelTrans.name += "(ChildPanels)";
		}
	}

	public void SetChildPanelTrans(Transform trans)
	{
		if (childPanelTrans == null)
		{
			childPanelTrans = UnityEngine.Object.Instantiate(trans);
			childPanelTrans.name = "ChildPanels";
			childPanelTrans.SetParent(transform, worldPositionStays: false);
			childPanelTrans.transform.SetAsLastSibling();
		}
	}

	public virtual void AddChildPanel(IUIScreenController childCtl)
	{
		if (childPanelTrans == null)
		{
			SetChildPanelTrans(UiFrame.ChildPanelsTrans);
		}
		APanelController aPanelController = (APanelController)childCtl;
		if (aPanelController != null)
		{
			aPanelController.transform.SetParent(childPanelTrans, worldPositionStays: false);
			childCtl.HierarchyFixOnShow();
			if (aPanelController.ParentUI == null)
			{
				aPanelController.ParentUI = this;
			}
			childPanels.Add(aPanelController);
		}
	}

	public void ClearChildPanel(IUIScreenController childCtl, bool toHistory)
	{
		if (_isCloseToHistory)
		{
			_closedChildNum++;
		}
		if (!toHistory)
		{
			APanelController aPanelController = (APanelController)childCtl;
			if (aPanelController != null)
			{
				childPanels.Remove(aPanelController);
			}
		}
	}

	public void ClearAllChildPanel()
	{
		List<APanelController> list = new List<APanelController>();
		foreach (APanelController childPanel in childPanels)
		{
			list.Add(childPanel);
		}
		for (int i = 0; i < list.Count; i++)
		{
			APanelController aPanelController = list.get_Item(i);
			if (!aPanelController.IsFadeOut)
			{
				aPanelController.CloseUI();
			}
		}
	}

	public void ClearChildDic()
	{
		childPanels.Clear();
	}

	public void OnClearChildPanel()
	{
		ReparentScreenToCache();
	}

	protected virtual void AddMonoData()
	{
	}

	protected virtual void AddListeners()
	{
	}

	protected virtual void RemoveListeners()
	{
	}

	protected virtual void OnPropertiesSet()
	{
	}

	protected virtual void SetProperties(TProps props)
	{
		properties = props;
	}

	protected virtual void HierarchyFixOnShow()
	{
		transform.SetAsLastSibling();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnOpen()
	{
		_ = APanelController.OpenUIPanelDebug;
	}

	protected virtual void OnShow()
	{
		_ = APanelController.OpenUIPanelDebug;
	}

	protected virtual void OnReset()
	{
	}

	protected virtual void OnUpdate()
	{
	}

	protected virtual void OnLateUpdate()
	{
	}

	protected virtual void OnFixedUpdate()
	{
	}

	protected virtual void OnHide()
	{
		_ = APanelController.OpenUIPanelDebug;
	}

	protected virtual void OnClose()
	{
		_ = APanelController.OpenUIPanelDebug;
	}

	protected virtual void OnClear()
	{
	}

	private void DoAnimation(bool animate, Action callWhenFinished, bool isFadeIn)
	{
		if (_animCoroutine != null)
		{
			StopCoroutine(_animCoroutine);
		}
		if (animate && ((isFadeIn && HasOpenAnim()) || (!isFadeIn && HasCloseAnim())))
		{
			if (isFadeIn)
			{
				Show();
				_animCoroutine = StartCoroutine(PlayOpenAnim(callWhenFinished));
			}
			else
			{
				_animCoroutine = StartCoroutine(PlayCloseAnim(callWhenFinished));
			}
			return;
		}
		_animCoroutine = null;
		if (isFadeIn)
		{
			Show();
			if (InTransitionBegin != null)
			{
				InTransitionBegin(this);
			}
		}
		else if (OutTransitionBegin != null)
		{
			OutTransitionBegin(this);
		}
		callWhenFinished?.Invoke();
	}

	public void OnlyDoAnim(bool isFadeIn, Action callWhenFinished = null)
	{
		if (_animCoroutine != null)
		{
			StopCoroutine(_animCoroutine);
		}
		if (isFadeIn)
		{
			if (HasOpenAnim())
			{
				_animCoroutine = StartCoroutine(PlayOpenAnim(callWhenFinished));
			}
		}
		else if (HasCloseAnim())
		{
			_animCoroutine = StartCoroutine(PlayCloseAnim(callWhenFinished));
		}
	}

	private IEnumerator PlayOpenAnim(Action callWhenFinished = null)
	{
		isFadeIn = true;
		isFadeOut = false;
		AnimationState state = _anim.get_Item(AnimName_fadeIn);
		if (InTransitionBegin != null)
		{
			InTransitionBegin(this);
		}
		if (state != null && _anim.Play(AnimName_fadeIn, PlayMode.StopAll))
		{
			state.enabled = true;
			state.time = 0f;
			_anim.Sample();
			state.enabled = false;
			yield return null;
			state.enabled = true;
			yield return new WaitForSeconds(state.length);
		}
		isFadeIn = false;
		callWhenFinished?.Invoke();
	}

	public IEnumerator PlayCloseAnim(Action callWhenFinished = null)
	{
		isFadeIn = false;
		isFadeOut = true;
		AnimationState animationState = _anim.get_Item(AnimName_fadeOut);
		if (OutTransitionBegin != null)
		{
			OutTransitionBegin(this);
		}
		if (animationState != null && _anim.Play(AnimName_fadeOut, PlayMode.StopAll))
		{
			yield return new WaitForSeconds(animationState.length);
		}
		isFadeOut = false;
		callWhenFinished?.Invoke();
	}

	private void OnTransitionInFinished()
	{
		isFadeIn = false;
		isFadeOut = false;
		if (InTransitionFinished != null)
		{
			InTransitionFinished(this);
		}
		if (HasIdleAnim())
		{
			_anim.Play(AnimName_idle, PlayMode.StopAll);
		}
		OnMonitoredHudStateChange();
	}

	private void OnTransitionOutFinished()
	{
		isFadeIn = false;
		isFadeOut = false;
		properties.Data = null;
		if (!customSortingOrder && _curUILayer > UILayer.None)
		{
			UiFrame.ReleaseOrder(_curUILayer, SortingOrder);
		}
		OnClose();
		EventOnClose?.Invoke();
		Hide();
		IsVisible = false;
		if (OutTransitionFinished != null)
		{
			OutTransitionFinished(this);
		}
		if (ParentUI != null)
		{
			ParentUI.ClearChildPanel(this, _isCloseToHistory);
			ParentUI.OnClearChildPanel();
			if (!_isCloseToHistory)
			{
				ParentUI = null;
			}
		}
		ReparentScreenToCache();
	}

	private void ReparentScreenToCache()
	{
		if (IsVisible)
		{
			return;
		}
		if (_isCloseToHistory)
		{
			if (childPanels == null || _closedChildNum >= childPanels.Count)
			{
				UiFrame.ReparentScreenToCache(this, transform);
			}
		}
		else if (childPanels == null || childPanels.Count <= 0)
		{
			UiFrame.ReparentScreenToCache(this, transform);
		}
	}

	public bool HasOpenAnim()
	{
		if (_anim == null)
		{
			return false;
		}
		AnimationState animationState = _anim.get_Item(AnimName_fadeIn);
		if (!(animationState == null))
		{
			return animationState.length > 0f;
		}
		return false;
	}

	public bool HasCloseAnim()
	{
		if (_anim == null)
		{
			return false;
		}
		AnimationState animationState = _anim.get_Item(AnimName_fadeOut);
		if (!(animationState == null))
		{
			return animationState.length > 0f;
		}
		return false;
	}

	public bool HasIdleAnim()
	{
		if (_anim == null)
		{
			return false;
		}
		AnimationState animationState = _anim.get_Item(AnimName_idle);
		if (!(animationState == null))
		{
			return animationState.length >= 0f;
		}
		return false;
	}

	public void ForceClose()
	{
		_anim?.Stop();
		_animCoroutine = null;
		StopAllCoroutines();
		List<APanelController> list = new List<APanelController>();
		foreach (APanelController childPanel in childPanels)
		{
			if (childPanel.IsFadeOut)
			{
				list.Add(childPanel);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			list.get_Item(i).ForceClose();
		}
		OnTransitionOutFinished();
	}

	public IEnumerator WaitForFadeIn(float timeout = 5f)
	{
		if (IsFadeIn)
		{
			float startTime = Time.time;
			yield return new WaitUntil(() => !IsFadeIn || Time.time - startTime >= timeout);
			if (IsFadeIn)
			{
				CSnapLogInstance.Error("FadeIn animation timed out!");
			}
		}
	}

	public IEnumerator WaitForFadeOut(float timeout = 5f)
	{
		if (IsFadeOut)
		{
			float startTime = Time.time;
			yield return new WaitUntil(() => !IsFadeOut || Time.time - startTime >= timeout);
			if (IsFadeOut)
			{
				CSnapLogInstance.Error("FadeOut animation timed out!");
			}
		}
	}

	protected void ResetLayer()
	{
		ChildLayerOffset = 0;
		if (parentUI != null)
		{
			if (!customSortingOrder)
			{
				parentUI.ChildLayerOffset++;
				int num = 0;
				if (this is APanelController aPanelController)
				{
					num = (int)aPanelController.Priority * 100;
				}
				SortingOrder = parentUI.SortingOrder + parentUI.ChildLayerOffset * 10 + num;
			}
			return;
		}
		_curUILayer = UILayer.None;
		if (this is IWindowController windowController)
		{
			_curUILayer = (windowController.IsPopup ? UILayer.PopWindow : UILayer.Window);
		}
		else if (this is IPanelController panelController)
		{
			switch (panelController.Priority)
			{
			case PanelPriority.None:
				_curUILayer = UILayer.Panel;
				break;
			case PanelPriority.Prioritary:
				_curUILayer = UILayer.PopPanel;
				break;
			case PanelPriority.Compulsion:
				_curUILayer = UILayer.CompulsionPanel;
				break;
			case PanelPriority.Tips:
				_curUILayer = UILayer.TipsPanel;
				break;
			case PanelPriority.Tutorial:
				_curUILayer = UILayer.TutorialPanel;
				break;
			case PanelPriority.System:
				_curUILayer = UILayer.SystemPanel;
				break;
			}
		}
		if (!customSortingOrder)
		{
			SortingOrder = UiFrame.GetOrderByLayer(_curUILayer);
		}
	}

	protected void ReduceLayer()
	{
		if (!customSortingOrder)
		{
			UILayer uILayer = UILayer.Window;
			if (this is IWindowController { IsPopup: false } && !customSortingOrder)
			{
				int num = (int)Mathf.Log((float)uILayer, 2f);
				SortingOrder = num * 1000 + 100;
			}
		}
	}

	public virtual void OnMonitoredHudStateChange()
	{
	}
}
