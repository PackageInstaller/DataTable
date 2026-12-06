using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public abstract class UIBase : MonoBehaviour
{
	protected const string UI_OPEN_STATE = "Open";

	public const string UI_CLOSE_STATE = "Close";

	protected const string UI_ANIM_PARAM = "SHOW";

	protected static readonly int TWEEN_PAGE_OFFSET_X = 480;

	protected static readonly float TWEEN_PAGE_OFFSET_DURATION = 0.33f;

	protected static readonly float _TIME_UI_SCENE_FADE = 0.1f;

	private static readonly int _PAGE_COUNT_MAX = 5;

	private static readonly int _UI_UPDATE_INTERVAL = 6;

	public GameObject uiObj_UIContent;

	public UIPageBase[] arrUIPage = new UIPageBase[_PAGE_COUNT_MAX];

	public GameObject select;

	public GameObject[] arrObj_lock = new GameObject[_PAGE_COUNT_MAX];

	public GameObject[] arrObj_unlock = new GameObject[_PAGE_COUNT_MAX];

	public UIType UIType = UIType.Window;

	public bool DisableTrigger;

	public bool PurgeWhenClosed = true;

	public bool UseBlur;

	public int BlurDownSample = 2;

	[HideInInspector]
	public int DepthModifyNumber;

	[SerializeField]
	protected UIAnchorPosition _anchorPositon = UIAnchorPosition.MiddleCenter;

	protected string _prefabName = string.Empty;

	protected bool _isVisible;

	protected Action lockEvent;

	private List<byte> _listPage = new List<byte>();

	private Dictionary<string, Delegate> _dictCmdDelegate = new Dictionary<string, Delegate>();

	private static Dictionary<string, string> _dictCmdUiPair = new Dictionary<string, string>();

	private bool _axisReset = true;

	private Vector2 _lastAxis = Vector2.zero;

	private Animator _animator;

	private byte _currentPage = byte.MaxValue;

	protected float _showBeginTime;

	public UIAnchorPosition AnchorPositon
	{
		get
		{
			return _anchorPositon;
		}
		set
		{
			_anchorPositon = value;
		}
	}

	public string PrefabName => _prefabName;

	public bool IsVisible => _isVisible;

	public List<byte> PageList => _listPage;

	public byte CurrentPage => _currentPage;

	public bool InAnim { get; private set; }

	private void Awake()
	{
		_animator = fetchAnimator();
	}

	private void Update()
	{
		if (Time.frameCount % _UI_UPDATE_INTERVAL == 0)
		{
			UIUpdate();
		}
	}

	protected abstract void setupDelegateCmd();

	protected abstract void callBack_Release_A(int in_index);

	protected abstract void callBack_Release_B(int in_index);

	protected virtual void callBack_Release_X(int in_index)
	{
	}

	protected virtual void callBack_Release_Y(int in_index)
	{
	}

	protected virtual void callBack_Axis_up(int in_index)
	{
	}

	protected virtual void callBack_Axis_down(int in_index)
	{
	}

	protected virtual void callBack_Axis_left(int in_index)
	{
	}

	protected virtual void callBack_Axis_right(int in_index)
	{
	}

	protected bool PlayAnim(string anim, int layer)
	{
		if (_animator == null)
		{
			return false;
		}
		return PlayAnimSequence(anim, layer);
	}

	protected bool PlayAnim(string anim)
	{
		if (_animator == null)
		{
			return false;
		}
		return PlayAnimSequence(anim, 0);
	}

	protected bool PlayAnim(string anim, string layerName)
	{
		if (_animator == null)
		{
			return false;
		}
		int layer = 0;
		if (!string.IsNullOrEmpty(layerName))
		{
			layer = _animator.GetLayerIndex(layerName);
		}
		return PlayAnimSequence(anim, layer);
	}

	private bool PlayAnimSequence(string name, int layer)
	{
		if (_animator == null)
		{
			return false;
		}
		AnimationClip[] animationClips = _animator.runtimeAnimatorController.animationClips;
		bool flag = false;
		for (int i = 0; i < animationClips.Length; i++)
		{
			if (animationClips[i].name == name)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_animator.Play(name, layer, 0f);
			return true;
		}
		return false;
	}

	protected bool SetAnimState(string param, bool val)
	{
		if (_animator == null)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < _animator.parameters.Length; i++)
		{
			if (_animator.parameters[i].name == param)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_animator.SetBool(param, val);
			return true;
		}
		return false;
	}

	protected bool SetAnimState(string param, int val)
	{
		if (_animator == null)
		{
			return false;
		}
		bool flag = false;
		for (int i = 0; i < _animator.parameters.Length; i++)
		{
			if (_animator.parameters[i].name == param)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			_animator.SetInteger(param, val);
			return true;
		}
		return false;
	}

	protected void DelayInvoke(float delay, Action finish)
	{
		if (delay > 0f)
		{
			GameTimer.Create(PrefabName, delay, null, finish);
		}
		else
		{
			finish?.Invoke();
		}
	}

	protected void DelayInvokeOnce(float delay, Action<float, float> updateAction, Action finish)
	{
		if (delay > 0f)
		{
			GameTimer.CreateOnce(PrefabName, delay, updateAction, finish);
		}
		else
		{
			finish?.Invoke();
		}
	}

	protected void DelayInvokeOnce(float delay, Action finish)
	{
		if (delay > 0f)
		{
			GameTimer.CreateOnce(PrefabName, delay, null, finish);
		}
		else
		{
			finish?.Invoke();
		}
	}

	protected void DelayInvoke(float delay, Action<float, float> update, Action finish)
	{
		if (delay > 0f)
		{
			GameTimer.Create(PrefabName, delay, update, finish);
		}
		else
		{
			finish?.Invoke();
		}
	}

	protected void ClearDelayFunc()
	{
		GameTimer.Clear(PrefabName, ignoreAction: true);
		GameTimer.ClearOnce(PrefabName, ignoreAction: true);
	}

	protected void ClearOnceDelayFunc()
	{
		GameTimer.ClearOnce(PrefabName, ignoreAction: true);
	}

	protected virtual void UIUpdate()
	{
	}

	public virtual void Init()
	{
		TransformAnchor[] componentsInChildren = gameObject.GetComponentsInChildren<TransformAnchor>(includeInactive: true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].SetPositionAccordingToAnchor();
		}
		SafeAreaAlign[] componentsInChildren2 = gameObject.GetComponentsInChildren<SafeAreaAlign>(includeInactive: true);
		for (int j = 0; j < componentsInChildren2.Length; j++)
		{
			componentsInChildren2[j].SetSafeAreaAlign();
		}
		HideUIContent();
		for (int k = 0; k < arrUIPage.Length; k++)
		{
			if (!(arrUIPage[k] == null))
			{
				arrUIPage[k].main = this;
				_listPage.Add(arrUIPage[k].UniqueID);
			}
		}
		OnInitPage();
		if (_prefabName == string.Empty)
		{
			_prefabName = gameObject.name.Replace("(Clone)", string.Empty);
		}
		_isVisible = false;
		_axisReset = true;
		_lastAxis = Vector2.zero;
		uninstallDelegateCmd();
		setupDelegateCmd();
		_showBeginTime = Time.realtimeSinceStartup;
	}

	public virtual void ParseOptions(string[] options)
	{
	}

	public virtual void OpenAnimStart()
	{
		InAnim = true;
		if (UIType != UIType.Overlay && UIType != UIType.MostTop)
		{
			MonoSingleton<UIMgr>.Get().RetainProhibit();
		}
	}

	public virtual void PlayContentAnim()
	{
	}

	public virtual void OpenAnimCompleted()
	{
		InAnim = false;
		if (UIType != UIType.Overlay && UIType != UIType.MostTop)
		{
			MonoSingleton<UIMgr>.Get().ReleaseProhibit();
		}
	}

	public virtual void CloseAnimStart()
	{
		InAnim = true;
		if (UIType != UIType.Overlay && UIType != UIType.MostTop)
		{
			MonoSingleton<UIMgr>.Get().RetainProhibit();
		}
		if (UIType == UIType.MajorPopup || UIType == UIType.MinorPopup)
		{
			MonoSingleton<UIMgr>.Get().PlayBlurEffect();
		}
	}

	public virtual void CloseAnimCompleted()
	{
		InAnim = false;
		if (UIType != UIType.Overlay && UIType != UIType.MostTop && MonoSingleton<UIMgr>.Valid())
		{
			MonoSingleton<UIMgr>.Get().ReleaseProhibit();
		}
	}

	public virtual void RequestData()
	{
	}

	public void InitPage()
	{
		for (int i = 0; i < _listPage.Count; i++)
		{
			if (!(arrUIPage[_listPage.get_Item(i)] == null))
			{
				arrUIPage[_listPage.get_Item(i)].Init();
			}
		}
	}

	public void Show()
	{
		if (!_isVisible)
		{
			_isVisible = true;
		}
	}

	public void ShowBegin(bool withAnim, bool invisible = false, Action finish = null)
	{
		showBeginProcess(withAnim, invisible, () =>
		{
			finish?.Invoke();
			MonoSingleton<UIMgr>.Get().UIOpenCompleted();
		});
	}

	public virtual void ShowUIContent()
	{
		setEffectVisibility(visible: true);
		if (UseBlur)
		{
			Misc.SetLayer(gameObject, 7);
		}
		else
		{
			Misc.SetLayer(gameObject, 8);
		}
	}

	public virtual void Rouse()
	{
	}

	protected virtual void showBeginProcess(bool withAnim, bool invisible, Action finish)
	{
		if (!invisible)
		{
			ShowUIContent();
		}
		ShowOverlay();
		if (InAnim)
		{
			GameTimer.ClearOnce(PrefabName + "Open", ignoreAction: true);
			OpenAnimCompleted();
		}
		if (withAnim)
		{
			if (PlayBeginUIAnimation(out var duration))
			{
				OpenAnimStart();
				GameTimer.CreateOnce(PrefabName + "Open", duration, null, () =>
				{
					OpenAnimCompleted();
					finish?.Invoke();
				});
			}
			else
			{
				finish?.Invoke();
			}
		}
		else
		{
			SetAnimState("SHOW", val: true);
			finish?.Invoke();
		}
	}

	protected void HideCutPage(byte uniId)
	{
		if (_listPage.Contains(uniId))
		{
			_listPage.Remove(uniId);
		}
	}

	public void Hide()
	{
		if (_isVisible)
		{
			_isVisible = false;
		}
	}

	public void ShowEnd(bool withAnim, bool clear, Action animEnd = null)
	{
		HideOverlay(withAnim);
		showEndProcess(withAnim, () =>
		{
			HideUIContent();
			animEnd?.Invoke();
			if (clear && MonoSingleton<UIMgr>.Valid())
			{
				MonoSingleton<UIMgr>.Get().UICloseCompleted(this, withAnim);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UICloseComplete>(new object[1] { PrefabName });
			}
		});
	}

	public virtual void HideUIContent()
	{
		setEffectVisibility(visible: false);
		if (this != null && gameObject != null)
		{
			Misc.SetLayer(gameObject, 31);
		}
	}

	public virtual void AttachSlide()
	{
	}

	public virtual void DiscardSlide()
	{
	}

	private void ShowOverlay()
	{
		if (UIType == UIType.Root || UIType == UIType.Window)
		{
			ShowOverlayProcess();
		}
	}

	protected virtual void ShowOverlayProcess()
	{
	}

	private void HideOverlay(bool withAnim)
	{
		if (UIType == UIType.Root || UIType == UIType.Window)
		{
			MonoSingleton<UIMgr>.Get().HideAttachedOverlay(this, withAnim);
		}
	}

	public virtual void BackRefreshUI()
	{
		if (_currentPage < arrUIPage.Length)
		{
			arrUIPage[_currentPage]?.CutBack();
		}
	}

	protected virtual void showEndProcess(bool withAnim, Action finish)
	{
		if (withAnim)
		{
			if (_currentPage < arrUIPage.Length)
			{
				arrUIPage[_currentPage]?.PlayUICloseAnim();
			}
			if (InAnim)
			{
				GameTimer.ClearOnce(PrefabName + "Open", ignoreAction: true);
				OpenAnimCompleted();
			}
			if (PlayEndUIAnimation(out var duration))
			{
				CloseAnimStart();
				GameTimer.CreateOnce(PrefabName + "Close", duration, null, () =>
				{
					CloseAnimCompleted();
					finish?.Invoke();
				});
			}
			else
			{
				finish?.Invoke();
			}
		}
		else
		{
			finish?.Invoke();
		}
	}

	protected void CutInPage(byte uniId)
	{
		if (!_listPage.Contains(uniId) || _currentPage == uniId)
		{
			return;
		}
		for (int num = arrUIPage.Length - 1; num >= 0; num--)
		{
			if (!(arrUIPage[num] == null))
			{
				if (arrUIPage[num].UniqueID == uniId)
				{
					GLMisc.SetActive(arrUIPage[num].gameObject, in_enable: false);
					arrUIPage[num].CutIn();
				}
				else if (arrUIPage[num].UniqueID == _currentPage)
				{
					GLMisc.SetActive(arrUIPage[num].gameObject, in_enable: true);
					arrUIPage[num].CutOut();
				}
				else
				{
					GLMisc.SetActive(arrUIPage[num].gameObject, in_enable: false);
				}
			}
		}
		OnCutPage(_currentPage, uniId);
		_currentPage = uniId;
	}

	protected virtual void OnCutPage(int ori, int current)
	{
		if (ori == current)
		{
			return;
		}
		if (ori < current)
		{
			if (ori >= 0 && ori < arrUIPage.Length && arrUIPage[ori]?.TweenAlpha != null)
			{
				Vector3 localPosition = arrUIPage[ori].TweenAlpha.gameObject.transform.localPosition;
				localPosition.x -= TWEEN_PAGE_OFFSET_X;
				TweenPosition.Begin(arrUIPage[ori].TweenAlpha.gameObject, TWEEN_PAGE_OFFSET_DURATION, localPosition);
				arrUIPage[ori].TweenAlpha.PlayReverse();
			}
			if (current >= 0 && current < arrUIPage.Length && arrUIPage[current]?.TweenAlpha != null)
			{
				Vector3 localPosition2 = arrUIPage[current].TweenAlpha.gameObject.transform.localPosition;
				localPosition2.x = TWEEN_PAGE_OFFSET_X;
				arrUIPage[current].TweenAlpha.gameObject.transform.localPosition = localPosition2;
				TweenPosition.Begin(arrUIPage[current].TweenAlpha.gameObject, TWEEN_PAGE_OFFSET_DURATION, new Vector3(localPosition2.x - (float)TWEEN_PAGE_OFFSET_X, 0f, 0f));
				arrUIPage[current].TweenAlpha.PlayForward();
			}
		}
		else
		{
			if (ori >= 0 && ori < arrUIPage.Length && arrUIPage[ori]?.TweenAlpha != null)
			{
				Vector3 localPosition3 = arrUIPage[ori].TweenAlpha.gameObject.transform.localPosition;
				localPosition3.x += TWEEN_PAGE_OFFSET_X;
				TweenPosition.Begin(arrUIPage[ori].TweenAlpha.gameObject, TWEEN_PAGE_OFFSET_DURATION, localPosition3);
				arrUIPage[ori].TweenAlpha.PlayReverse();
			}
			if (current >= 0 && current < arrUIPage.Length && arrUIPage[current]?.TweenAlpha != null)
			{
				Vector3 localPosition4 = arrUIPage[current].TweenAlpha.gameObject.transform.localPosition;
				localPosition4.x = -TWEEN_PAGE_OFFSET_X;
				arrUIPage[current].TweenAlpha.gameObject.transform.localPosition = localPosition4;
				TweenPosition.Begin(arrUIPage[current].TweenAlpha.gameObject, TWEEN_PAGE_OFFSET_DURATION, new Vector3(localPosition4.x + (float)TWEEN_PAGE_OFFSET_X, 0f, 0f));
				arrUIPage[current].TweenAlpha.PlayForward();
			}
		}
	}

	public virtual void Term()
	{
		ClearDelayFunc();
		uninstallDelegateCmd();
		GLMisc.ClearUIEffect(transform);
		releaseComponentPoolItem();
		releaseModel();
		if (UseBlur && PurgeWhenClosed && true && MonoSingleton<VGMain>.Valid())
		{
			MonoSingleton<VGMain>.Get().Purge(unloadUnusedResources: true, null);
		}
	}

	public virtual void LastViewClose()
	{
	}

	public bool IsUIContentShow()
	{
		if (_isVisible)
		{
			if (!uiObj_UIContent.activeSelf)
			{
				return gameObject.layer != 31;
			}
			return true;
		}
		return false;
	}

	public void HandleKey(int in_index, string in_keyStr)
	{
		if (!MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_ColliderBlock))
		{
			if (in_keyStr == ControlButton.A.ToString())
			{
				callBack_Release_A(in_index);
			}
			else if (in_keyStr == ControlButton.B.ToString())
			{
				callBack_Release_B(in_index);
			}
			else if (in_keyStr == ControlButton.X.ToString())
			{
				callBack_Release_X(in_index);
			}
			else if (in_keyStr == ControlButton.Y.ToString())
			{
				callBack_Release_Y(in_index);
			}
		}
	}

	public void HandleAxis(int in_index, Vector2 in_axis)
	{
		if (in_axis.x == 0f && in_axis.y == 0f)
		{
			_axisReset = true;
			return;
		}
		_lastAxis = in_axis;
		if (!_axisReset && (in_axis.x * _lastAxis.x < 0f || in_axis.y * _lastAxis.y < 0f))
		{
			_axisReset = true;
		}
		if (_axisReset)
		{
			_axisReset = false;
			if (Mathf.Abs(in_axis.x) > Mathf.Abs(in_axis.y))
			{
				in_axis.y = 0f;
			}
			else
			{
				in_axis.x = 0f;
			}
			if (in_axis.x < 0f)
			{
				callBack_Axis_right(in_index);
			}
			else if (in_axis.x > 0f)
			{
				callBack_Axis_left(in_index);
			}
			else if (in_axis.y > 0f)
			{
				callBack_Axis_up(in_index);
			}
			else if (in_axis.y < 0f)
			{
				callBack_Axis_down(in_index);
			}
		}
	}

	public static string GetDelegateFuncUI(string in_funcName)
	{
		if (_dictCmdUiPair.ContainsKey(in_funcName))
		{
			return _dictCmdUiPair.get_Item(in_funcName);
		}
		return string.Empty;
	}

	public Delegate GetDelegateFunc(string in_funcName)
	{
		if (_dictCmdDelegate.ContainsKey(in_funcName))
		{
			return _dictCmdDelegate.get_Item(in_funcName);
		}
		return null;
	}

	public void SystemNotOpenTip()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
		{
			Name_FloatText.SystemNotOpen,
			string.Empty
		});
	}

	protected void registerDelegateFunc(Delegate in_delegateFunc)
	{
		string key = in_delegateFunc.GetType().Name;
		if (!_dictCmdDelegate.ContainsKey(key))
		{
			_dictCmdDelegate.Add(key, in_delegateFunc);
		}
		else
		{
			_dictCmdDelegate.set_Item(key, in_delegateFunc);
		}
		if (!_dictCmdUiPair.ContainsKey(key))
		{
			_dictCmdUiPair.Add(key, PrefabName);
		}
		else
		{
			_dictCmdUiPair.set_Item(key, PrefabName);
		}
	}

	protected void closeMe()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { PrefabName });
	}

	private void uninstallDelegateCmd()
	{
		_dictCmdDelegate.Clear();
	}

	private void releaseComponentPoolItem()
	{
		UIComponentBase[] componentsInChildren = GetComponentsInChildren<UIComponentBase>(includeInactive: true);
		List<UIComponentBase> list = new List<UIComponentBase>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			if (componentsInChildren[i].PrefabName != string.Empty)
			{
				list.Add(componentsInChildren[i]);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			GLMisc.ReleaseUIComponent(list.get_Item(j));
		}
	}

	private void releaseModel()
	{
		if (PrefabName != Name_UI.UI_Character || !MonoSingleton<ModelMgr>.Valid())
		{
			return;
		}
		CommonModel[] componentsInChildren = GetComponentsInChildren<CommonModel>();
		foreach (CommonModel commonModel in componentsInChildren)
		{
			if (commonModel != null)
			{
				MonoSingleton<ModelMgr>.Get().Terminate(commonModel);
			}
		}
	}

	private Animator fetchAnimator()
	{
		Animator component = GetComponent<Animator>();
		if (component != null && component.runtimeAnimatorController != null)
		{
			return component;
		}
		return null;
	}

	public bool PlayBeginUIAnimation(out float duration)
	{
		bool result = false;
		duration = 0f;
		if (_animator != null)
		{
			_animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			if (SetAnimState("SHOW", val: true))
			{
				duration = GetCurrentDuration();
				result = true;
			}
		}
		return result;
	}

	public bool PlayEndUIAnimation(out float duration)
	{
		bool result = false;
		duration = 0f;
		if (_animator != null && UIType != UIType.Window)
		{
			_animator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			if (SetAnimState("SHOW", val: false))
			{
				AnimationClip[] animationClips = _animator.runtimeAnimatorController.animationClips;
				foreach (AnimationClip animationClip in animationClips)
				{
					if (animationClip.name == "Close")
					{
						duration = animationClip.length;
					}
				}
				result = true;
			}
		}
		return result;
	}

	private float GetCurrentDuration()
	{
		float result = 0f;
		AnimatorStateInfo currentAnimatorStateInfo = _animator.GetCurrentAnimatorStateInfo(0);
		if (currentAnimatorStateInfo.normalizedTime >= 0f && currentAnimatorStateInfo.normalizedTime <= 1f)
		{
			result = Mathf.Min(currentAnimatorStateInfo.length * (1f - currentAnimatorStateInfo.normalizedTime), 0.6f);
		}
		return result;
	}

	protected void setEffectVisibility(bool visible)
	{
		if (this != null && gameObject != null)
		{
			CommonEffect[] componentsInChildren = GetComponentsInChildren<CommonEffect>(includeInactive: true);
			foreach (CommonEffect commonEffect in componentsInChildren)
			{
				int layer = (visible ? commonEffect.Body.parent.gameObject.layer : 31);
				Misc.SetLayer(commonEffect.gameObject, layer);
			}
		}
	}

	protected virtual void OnInitPage()
	{
		for (int i = 0; i < _PAGE_COUNT_MAX; i++)
		{
			if (PageList.Contains((byte)i))
			{
				if (arrObj_unlock[i] != null)
				{
					GLMisc.SetActive(arrObj_unlock[i], in_enable: true);
				}
				if (arrObj_lock[i] != null)
				{
					GLMisc.SetActive(arrObj_lock[i], in_enable: false);
				}
			}
			else
			{
				if (arrObj_unlock[i] != null)
				{
					GLMisc.SetActive(arrObj_unlock[i], in_enable: false);
				}
				if (arrObj_lock[i] != null)
				{
					GLMisc.SetActive(arrObj_lock[i], in_enable: true);
				}
			}
		}
	}

	protected void RefreshBtnPageLock(bool[] isLock)
	{
		for (int i = 0; i < _PAGE_COUNT_MAX; i++)
		{
			if (i < isLock.Length && arrObj_unlock[i] != null)
			{
				GLMisc.SetActive(arrObj_unlock[i], !isLock[i]);
			}
			if (i < isLock.Length && arrObj_lock[i] != null)
			{
				GLMisc.SetActive(arrObj_lock[i], isLock[i]);
			}
		}
	}

	public virtual void CB_BottomBack()
	{
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { PrefabName });
	}

	public virtual void CB_BottomHome()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_Main_SetPage>()?.Invoke(UI_Main.PageLabel.Club);
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_BackHome>(Array.Empty<object>());
		MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseOtherPop>(new object[1] { "" });
	}
}
