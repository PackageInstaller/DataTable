using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.InputSystem;
using XLua;

namespace Lens.Gameplay.UI;

[CSPage("pageGuideCombinedTip")]
public class PageGuideCombinedTip : Page, IUpdateSystem
{
	protected const string TIP_TEXT = "tipText";

	protected const string PROGRESS_LEFT = "progressLeft";

	protected const string PROGRESS_RIGHT = "progressRight";

	protected const string BOARD_ALPHA = "boardAlpha";

	protected const string FORCE_NODE_ALPHA = "forceNodeAlpha";

	protected const string MASK_BLOCK = "maskBlock";

	protected GameObjectBinderWrapBool m_tipText;

	protected LImageBinderWrapFloat m_progressLeft;

	protected LImageBinderWrapFloat m_progressRight;

	protected CanvasGroupBinderWrapFloat m_boardAlpha;

	protected CanvasGroupBinderWrapFloat m_forceNodeAlpha;

	protected CanvasGroupBinderWrapBool m_maskBlock;

	protected const string TIP_TEXT1 = "tipText1";

	protected const string KEY_GAMEPAD_RECT = "keyGamepadRect";

	protected const string TIP_ANIMATION = "tipAnimation";

	protected LShortcutRichText m_tipText1;

	protected RectTransform m_keyGamepadRect;

	protected Animation m_tipAnimation;

	public const string Name = "pageGuideCombinedTip";

	private const string ANIM_IN = "anim_guide_tipspanel_in";

	private const string ANIM_DONE = "anim_guide_tipspanel_done";

	private const string ANIM_OUT = "anim_guide_tipspanel_out";

	private const string TIMER_AUTO_CLOSE = "autoClose";

	private const string TIMER_CLOSE_DELAY = "closeDelay";

	private const float DONE_CLOSE_DELAY = 0.833f;

	private const float OUT_CLOSE_DELAY = 0.167f;

	private LuaUIOptions m_luaOptions;

	private LuaTable m_guideInputContext;

	private bool m_managedGuideView;

	private int m_guideViewEpoch;

	private bool m_guideAreaReady;

	private bool m_guideBindingInitialized;

	private bool m_guideReady;

	private bool m_rejectedGuideOptions;

	private bool m_pendingGuideOptions;

	private bool m_hasAppliedGuideOptions;

	private bool m_invalidGuideViewStopped;

	private UIOptions m_appliedGuideOptions;

	private TableComponent<CellShortcutKey> m_keyModuleTable;

	private TimerComponent m_timer;

	private int m_tipsKey;

	private readonly List<string> m_showKeys = new List<string>();

	private string m_longPressKey;

	private float m_longPressTime;

	private float m_showTime;

	private bool m_isForce;

	private float m_delayTime;

	private bool m_skipDetect;

	private string m_showPageName;

	private string m_gamepadKey;

	private readonly List<string> m_validPages = new List<string>();

	private readonly List<string> m_inputActions = new List<string>();

	private bool m_gamepadIsPushArea;

	private bool m_checkControlSchemeChange;

	private float m_progress;

	private readonly List<InputAction> m_registeredActions = new List<InputAction>();

	private readonly HashSet<string> m_triggeredKeys = new HashSet<string>();

	private InputAction m_longPressAction;

	private float m_longPressStartTime;

	private bool m_isLongPressing;

	private bool m_inputCompleted;

	private bool m_isClosing;

	private bool m_waitDelay;

	private readonly List<string> m_checkPages = new List<string>();

	private bool m_lastIsShow = true;

	public override void BindComponent()
	{
		base.BindComponent();
		m_tipText1 = bind.GetComponent<LShortcutRichText>("tipText1");
		m_keyGamepadRect = bind.GetComponent<RectTransform>("keyGamepadRect");
		m_tipAnimation = bind.GetComponent<Animation>("tipAnimation");
		m_tipText = new GameObjectBinderWrapBool("tipText", bind);
		m_progressLeft = new LImageBinderWrapFloat("progressLeft", bind);
		m_progressRight = new LImageBinderWrapFloat("progressRight", bind);
		m_boardAlpha = new CanvasGroupBinderWrapFloat("boardAlpha", bind);
		m_forceNodeAlpha = new CanvasGroupBinderWrapFloat("forceNodeAlpha", bind);
		m_maskBlock = new CanvasGroupBinderWrapBool("maskBlock", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
		m_keyModuleTable = AddComponent<TableComponent<CellShortcutKey>>();
		m_tipText1?.SetKeyModuleTable(m_keyModuleTable);
		TrackGuideBindingInitialization();
	}

	private void RegisterEvents()
	{
		if (m_checkControlSchemeChange)
		{
			ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		}
		UIManager.RegisterEvent(EUIStatus.Opened, OnPageStatusChanged);
		UIManager.RegisterEvent(EUIStatus.Closed, OnPageStatusChanged);
	}

	private void UnRegisterEvents()
	{
		if (m_checkControlSchemeChange)
		{
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		}
		UIManager.UnregisterEvent(EUIStatus.Opened, OnPageStatusChanged);
		UIManager.UnregisterEvent(EUIStatus.Closed, OnPageStatusChanged);
	}

	public override void SetOptions(UIOptions options)
	{
		TrackGuideBindingInitialization();
		LuaUIOptions luaUIOptions = options as LuaUIOptions;
		LuaTable luaTable = luaUIOptions?.Get<LuaTable>("guideInputContext");
		if (luaTable != null && !IsGuideContextLive(luaTable))
		{
			RejectGuideOptions(options, luaTable);
			return;
		}
		if (luaTable != null && luaTable != m_guideInputContext)
		{
			luaTable.Dispose();
		}
		base.SetOptions(options);
		m_luaOptions = luaUIOptions;
		m_rejectedGuideOptions = false;
		m_pendingGuideOptions = true;
	}

	public override void OnOpen()
	{
		base.OnOpen();
		if (!ApplyOptions())
		{
			StopInvalidGuideView();
			return;
		}
		RegisterEvents();
		m_tipAnimation?.Play("anim_guide_tipspanel_in");
	}

	public override void RefreshPagePanel()
	{
		if (!ApplyOptions())
		{
			StopInvalidGuideView();
		}
	}

	private bool ApplyOptions()
	{
		if (m_rejectedGuideOptions)
		{
			return false;
		}
		LuaTable luaTable = m_luaOptions?.Get<LuaTable>("guideInputContext");
		if (luaTable != null && !IsGuideContextLive(luaTable))
		{
			RejectGuideOptions(options, luaTable);
			return false;
		}
		ReadOptions();
		BindGuideInputContext(luaTable);
		m_pendingGuideOptions = false;
		m_hasAppliedGuideOptions = true;
		m_invalidGuideViewStopped = false;
		m_appliedGuideOptions = options;
		m_inputCompleted = false;
		m_isClosing = false;
		m_isLongPressing = false;
		m_waitDelay = false;
		m_lastIsShow = true;
		m_triggeredKeys.Clear();
		m_forceNodeAlpha.Value = (m_isForce ? 1f : 0f);
		m_maskBlock.Value = m_isForce;
		m_boardAlpha.Value = 1f;
		m_progress = 0f;
		m_progressLeft.Value = 0f;
		m_progressRight.Value = 0f;
		Refresh();
		RefreshGamepadFlag();
		CheckUIShow();
		UnregisterInputListeners();
		if (!m_skipDetect)
		{
			RegisterInputListeners();
		}
		m_timer?.ClearTimer();
		LuaTable guideContext = m_guideInputContext;
		int guideEpoch = m_guideViewEpoch;
		if (m_showTime > 0f)
		{
			m_timer.AddTimerOnce("autoClose", (float _) =>
			{
				if (IsGuideViewCurrent(guideContext, guideEpoch))
				{
					DoClose();
				}
			}, m_showTime);
		}
		if (m_delayTime > 0f)
		{
			m_waitDelay = true;
			m_timer.AddTimerOnce("delayTimer", (float _) =>
			{
				if (IsGuideViewCurrent(guideContext, guideEpoch))
				{
					m_waitDelay = false;
				}
			}, m_delayTime);
		}
		TrackGuideBindingInitialization();
		if (inputActionBinding != null && m_guideBindingInitialized)
		{
			OnUIInputActionBindingInitFinished();
		}
		return true;
	}

	public override void OnClose()
	{
		NotifyGuideContext(m_guideInputContext, "closing");
		m_guideViewEpoch++;
		m_hasAppliedGuideOptions = false;
		m_pendingGuideOptions = false;
		m_appliedGuideOptions = null;
		m_guideBindingInitialized = false;
		if (inputActionBinding != null)
		{
			inputActionBinding.OnInitFinished -= OnUIInputActionBindingInitFinished;
		}
		base.OnClose();
		m_timer?.ClearTimer();
		UnRegisterEvents();
		UnregisterInputListeners();
		DisableInputControl();
		ClearGamepadFlag();
		m_tipText1?.SetText(null);
		m_triggeredKeys.Clear();
		m_showKeys.Clear();
		m_validPages.Clear();
		m_inputActions.Clear();
		m_checkPages.Clear();
		m_luaOptions = null;
	}

	private void ReadOptions()
	{
		m_tipsKey = 0;
		m_longPressKey = null;
		m_longPressTime = 0f;
		m_showTime = 0f;
		m_isForce = false;
		m_delayTime = 0f;
		m_skipDetect = false;
		m_showPageName = null;
		m_gamepadKey = null;
		m_showKeys.Clear();
		m_validPages.Clear();
		m_inputActions.Clear();
		m_checkPages.Clear();
		if (m_luaOptions?.table == null)
		{
			return;
		}
		m_tipsKey = m_luaOptions.Get<int>("tipsKey");
		m_longPressKey = m_luaOptions.Get<string>("longPressKey");
		m_longPressTime = m_luaOptions.Get<float>("longPressTime");
		m_showTime = m_luaOptions.Get<float>("showTime");
		m_isForce = m_luaOptions.Get<bool>("isForce");
		m_delayTime = m_luaOptions.Get<float>("delayTime");
		m_skipDetect = m_luaOptions.Get<bool>("skipDetect");
		m_showPageName = m_luaOptions.Get<string>("showPageName");
		m_gamepadKey = m_luaOptions.Get<string>("gamepadKey");
		m_gamepadIsPushArea = m_luaOptions.Get<bool>("gamepadIsPushArea");
		m_checkControlSchemeChange = m_luaOptions.Get<bool>("checkControlSchemeChange");
		LuaTable luaTable = m_luaOptions.Get<LuaTable>("showKeys");
		if (luaTable != null)
		{
			int num = 1;
			while (true)
			{
				string text = luaTable.Get<int, string>(num);
				if (string.IsNullOrEmpty(text))
				{
					break;
				}
				m_showKeys.Add(text);
				num++;
			}
			luaTable.Dispose();
		}
		LuaTable luaTable2 = m_luaOptions.Get<LuaTable>("validPages");
		if (luaTable2 != null)
		{
			int num2 = 1;
			while (true)
			{
				string text2 = luaTable2.Get<int, string>(num2);
				if (string.IsNullOrEmpty(text2))
				{
					break;
				}
				m_validPages.Add(text2);
				num2++;
			}
			luaTable2.Dispose();
		}
		string text3 = m_luaOptions.Get<string>("inputActions");
		if (!string.IsNullOrEmpty(text3))
		{
			string[] array = text3.Split('|');
			foreach (string text4 in array)
			{
				if (!string.IsNullOrEmpty(text4))
				{
					m_inputActions.Add(text4);
				}
			}
		}
		m_checkPages.AddRange(m_validPages);
		if (!string.IsNullOrEmpty(m_showPageName))
		{
			m_checkPages.Add(m_showPageName);
		}
	}

	private void Refresh()
	{
		if (m_tipText1 == null)
		{
			MJLog.LogError("[PageGuideCombinedTip] tipText1 未绑定 LShortcutRichText，按键提示无法显示", ELogModule.UIMgr);
			return;
		}
		string text = string.Empty;
		TDGuideWords data = TDBaseTable<TDGuideWordsTable, TDGuideWords, int>.GetData(m_tipsKey);
		if (data != null)
		{
			if (InputManager.IsEnableGamePad)
			{
				text = data.cWords?.value;
			}
			else if (AppConfigManager.IsPcPlatformForUI)
			{
				text = data.words?.value;
			}
			else if (AppConfigManager.IsMobilePlatformForUI)
			{
				text = data.mWords?.value;
			}
		}
		if (string.IsNullOrEmpty(text))
		{
			m_tipText1.SetText(null);
			return;
		}
		text = text.Replace("{highlight}", "#91fff9");
		if (m_longPressTime > 0f)
		{
			m_tipText1.defaultHoldDuration = m_longPressTime;
		}
		m_tipText1.SetText(text);
	}

	private void RegisterInputListeners()
	{
		UnregisterInputListeners();
		if (!string.IsNullOrEmpty(m_longPressKey) && m_longPressTime > 0f)
		{
			m_longPressAction = InputManager.GetAction(GetBareActionName(m_longPressKey));
			if (m_longPressAction != null)
			{
				m_longPressAction.started += OnLongPressStarted;
				m_longPressAction.canceled += OnLongPressCanceled;
			}
			else
			{
				MJLog.LogError("[PageGuideCombinedTip] 找不到长按 action：{0}，长按检测不会生效", m_longPressKey, ELogModule.UIMgr);
			}
		}
		foreach (string showKey in m_showKeys)
		{
			if (!string.IsNullOrEmpty(showKey) && (m_longPressAction == null || !(GetBareActionName(showKey) == GetBareActionName(m_longPressKey))))
			{
				InputAction action = InputManager.GetAction(GetBareActionName(showKey));
				if (action == null)
				{
					MJLog.LogError("[PageGuideCombinedTip] 找不到按键 action：{0}，按键检测不会生效", showKey, ELogModule.UIMgr);
					continue;
				}
				action.performed += OnKeyPerformed;
				m_registeredActions.Add(action);
			}
		}
	}

	private static string GetBareActionName(string actionName)
	{
		if (string.IsNullOrEmpty(actionName))
		{
			return actionName;
		}
		int num = actionName.LastIndexOf('/');
		if (num < 0)
		{
			return actionName;
		}
		return actionName.Substring(num + 1);
	}

	private void UnregisterInputListeners()
	{
		foreach (InputAction registeredAction in m_registeredActions)
		{
			if (registeredAction != null)
			{
				registeredAction.performed -= OnKeyPerformed;
			}
		}
		m_registeredActions.Clear();
		if (m_longPressAction != null)
		{
			m_longPressAction.started -= OnLongPressStarted;
			m_longPressAction.canceled -= OnLongPressCanceled;
			m_longPressAction = null;
		}
	}

	private void OnKeyPerformed(InputAction.CallbackContext context)
	{
		if (m_inputCompleted || m_isClosing || m_waitDelay || !CanGuideInput(context.action) || m_registeredActions.Count == 0)
		{
			return;
		}
		m_triggeredKeys.Add(context.action.name);
		foreach (InputAction registeredAction in m_registeredActions)
		{
			if (registeredAction != null && !m_triggeredKeys.Contains(registeredAction.name))
			{
				return;
			}
		}
		OnInputChecked();
	}

	private void OnLongPressStarted(InputAction.CallbackContext context)
	{
		if (!m_waitDelay && CanGuideInput(context.action))
		{
			m_isLongPressing = true;
			m_longPressStartTime = Time.time;
		}
	}

	private void OnLongPressCanceled(InputAction.CallbackContext context)
	{
		if (m_isLongPressing)
		{
			m_isLongPressing = false;
			if (!m_inputCompleted && !m_isClosing && !m_waitDelay && CanGuideInput(context.action) && Time.time - m_longPressStartTime >= m_longPressTime)
			{
				OnInputChecked();
			}
		}
	}

	private void OnInputChecked()
	{
		if ((m_managedGuideView && (!IsGuideContextLive(m_guideInputContext) || !GuideContextBoolean(m_guideInputContext, "accept", new object[1]))) || m_inputCompleted)
		{
			return;
		}
		m_inputCompleted = true;
		m_timer.RemoveTimer("autoClose");
		NotifyGuideContext(m_guideInputContext, "closing");
		m_tipAnimation?.Play("anim_guide_tipspanel_done");
		if (!m_managedGuideView)
		{
			ExternalManager.DispatchEvent(EExternalEventType.GuideInputChecked, new GuideInputCheckedEventArgs());
		}
		LuaTable guideContext = m_guideInputContext;
		int guideEpoch = m_guideViewEpoch;
		string closeDiagIdentity = CaptureCloseDiagIdentity(guideContext, guideEpoch);
		LogCloseDiag(closeDiagIdentity, "timerScheduled", $"timer=done delay={0.833f}");
		m_timer.AddTimerOnce("closeDelay", (float _) =>
		{
			if (CheckCloseTimerGuard(guideContext, guideEpoch, requirePageOpen: true, closeDiagIdentity, "done"))
			{
				UIManager.Close("pageGuideCombinedTip");
			}
		}, 0.833f);
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_pendingGuideOptions)
		{
			return;
		}
		if ((m_rejectedGuideOptions || (m_managedGuideView && !IsGuideContextLive(m_guideInputContext))) && !HasCurrentGuideView())
		{
			StopInvalidGuideView();
			if (m_rejectedGuideOptions && m_invalidGuideViewStopped && status == EUIStatus.Showed && UIManager.GetPage("pageGuideCombinedTip") == this)
			{
				UIManager.Close("pageGuideCombinedTip");
			}
			return;
		}
		TryGuideReady();
		if (!m_managedGuideView || IsGuideContextLive(m_guideInputContext))
		{
			UpdateLongPress();
			UpdateProgress(deltaTime);
		}
	}

	private void UpdateLongPress()
	{
		if (m_isLongPressing && !(m_longPressTime <= 0f) && !m_inputCompleted && !m_isClosing && CanGuideInput(m_longPressAction) && Time.time - m_longPressStartTime >= m_longPressTime)
		{
			m_isLongPressing = false;
			OnInputChecked();
		}
	}

	private void UpdateProgress(float deltaTime)
	{
		if (!(m_showTime <= 0f) && !m_inputCompleted && !m_isClosing)
		{
			m_progress = Mathf.Min(m_progress + deltaTime / m_showTime, 1f);
			m_progressLeft.Value = m_progress;
			m_progressRight.Value = m_progress;
		}
	}

	private void RefreshGamepadFlag()
	{
		ClearGamepadFlag();
		if (!string.IsNullOrEmpty(m_gamepadKey) && !(m_keyGamepadRect == null))
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, m_gamepadKey, 5, m_keyGamepadRect, Vector3.zero, 1f, LuaCallMode.Self);
		}
	}

	private void ClearGamepadFlag()
	{
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void OnPageStatusChanged(EUIStatus status, VarList args)
	{
		if (m_checkPages.Count != 0)
		{
			CheckUIShow();
			TryGuideReady();
		}
	}

	private void CheckUIShow()
	{
		if (m_checkPages.Count == 0)
		{
			return;
		}
		using LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
		for (int i = 0; i < m_checkPages.Count; i++)
		{
			luaTable.Set(i + 1, m_checkPages.get_Item(i));
		}
		LuaTable guideManager = LuaShitManager.GuideManager;
		using LuaFunction luaFunction = guideManager.Get<LuaFunction>("checkCurrentAllPages");
		bool flag = luaFunction.Func<LuaTable, LuaTable, bool>(guideManager, luaTable);
		if (m_lastIsShow != flag)
		{
			m_lastIsShow = flag;
			SetInputControl(flag);
			SyncBoardAlpha(flag);
		}
	}

	private void SetInputControl(bool isControl)
	{
		if (!m_managedGuideView && m_isForce && m_inputActions.Count != 0)
		{
			if (isControl)
			{
				InputManager.EnableHighLevelControl(m_inputActions.ToArray(), null);
			}
			else
			{
				InputManager.DisableHighLevelControl();
			}
		}
	}

	private void DisableInputControl()
	{
		if (!m_managedGuideView && m_isForce && m_inputActions.Count > 0)
		{
			InputManager.DisableHighLevelControl();
		}
	}

	private void SyncBoardAlpha(bool isShow)
	{
		SetBoardAlpha(isShow ? 1f : 0f);
	}

	public void SetBoardAlpha(float alpha)
	{
		m_boardAlpha.Value = alpha;
	}

	public void DoClose()
	{
		string closeDiagIdentity = CaptureCloseDiagIdentity(m_guideInputContext, m_guideViewEpoch);
		LogCloseDiag(closeDiagIdentity, "doCloseEnter", "");
		if (m_isClosing)
		{
			LogCloseDiag(closeDiagIdentity, "doCloseReturn", "reason=isClosing");
			return;
		}
		if (m_inputCompleted)
		{
			LogCloseDiag(closeDiagIdentity, "doCloseReturn", "reason=inputCompleted");
			return;
		}
		if (m_managedGuideView)
		{
			bool flag = IsGuideContextLive(m_guideInputContext);
			bool? flag2 = null;
			if (flag)
			{
				flag2 = GuideContextBoolean(m_guideInputContext, "accept", new object[1]);
			}
			LogCloseDiag(closeDiagIdentity, "doCloseGuard", $"live={flag} accept={CloseDiagResult(flag2)}");
			if (!flag || flag2 != true)
			{
				LogCloseDiag(closeDiagIdentity, "doCloseReturn", flag ? "reason=acceptRejected" : "reason=notLive");
				return;
			}
		}
		NotifyGuideContext(m_guideInputContext, "closing");
		m_isClosing = true;
		m_timer?.ClearTimer();
		if (m_boardAlpha.Value <= 0f)
		{
			LogCloseDiag(closeDiagIdentity, "closeIssued", "branch=invisible");
			UIManager.Close("pageGuideCombinedTip");
			return;
		}
		m_tipAnimation?.Play("anim_guide_tipspanel_out");
		LuaTable guideContext = m_guideInputContext;
		int guideEpoch = m_guideViewEpoch;
		closeDiagIdentity = CaptureCloseDiagIdentity(guideContext, guideEpoch);
		LogCloseDiag(closeDiagIdentity, "timerScheduled", $"timer=out delay={0.167f}");
		m_timer.AddTimerOnce("closeDelay", (float _) =>
		{
			if (CheckCloseTimerGuard(guideContext, guideEpoch, requirePageOpen: false, closeDiagIdentity, "out"))
			{
				UIManager.Close("pageGuideCombinedTip");
			}
		}, 0.167f);
	}

	private void OnControlSchemeChange(BaseEventArgs arg)
	{
		if (!m_managedGuideView || IsGuideContextLive(m_guideInputContext))
		{
			Refresh();
			RefreshGamepadFlag();
			if (!m_skipDetect)
			{
				RegisterInputListeners();
			}
		}
	}

	private void RejectGuideOptions(UIOptions incomingOptions, LuaTable context)
	{
		int num;
		if (m_pendingGuideOptions)
		{
			num = ((incomingOptions != options) ? 1 : 0);
			if (num != 0)
			{
				goto IL_0028;
			}
		}
		else
		{
			num = 0;
		}
		m_rejectedGuideOptions = true;
		m_pendingGuideOptions = false;
		goto IL_0028;
		IL_0028:
		if (num == 0 && HasCurrentGuideView())
		{
			base.SetOptions(m_appliedGuideOptions);
			m_luaOptions = m_appliedGuideOptions as LuaUIOptions;
		}
		NotifyGuideContext(context, "closed");
		if (context != m_guideInputContext)
		{
			context.Dispose();
		}
		if (incomingOptions != null && incomingOptions != options && incomingOptions.objIndex != 0)
		{
			ClassManager.Free(incomingOptions);
		}
	}

	private bool HasCurrentGuideView()
	{
		if (m_hasAppliedGuideOptions)
		{
			if (m_managedGuideView)
			{
				return IsGuideContextLive(m_guideInputContext);
			}
			return true;
		}
		return false;
	}

	private void StopInvalidGuideView()
	{
		if (!HasCurrentGuideView() && !m_invalidGuideViewStopped)
		{
			if (m_hasAppliedGuideOptions && m_guideInputContext != null && m_managedGuideView && (m_inputCompleted || m_isClosing))
			{
				m_maskBlock.Value = false;
				return;
			}
			m_invalidGuideViewStopped = true;
			m_rejectedGuideOptions = true;
			m_hasAppliedGuideOptions = false;
			m_guideViewEpoch++;
			m_guideReady = false;
			m_isClosing = true;
			m_isLongPressing = false;
			m_waitDelay = false;
			m_timer?.ClearTimer();
			UnRegisterEvents();
			UnregisterInputListeners();
			m_maskBlock.Value = false;
			m_forceNodeAlpha.Value = 0f;
			m_boardAlpha.Value = 0f;
			ClearGamepadFlag();
			UIManager.UnregisterEvent(EUIStatus.Closed, OnGuideViewClosed);
			LuaTable guideInputContext = m_guideInputContext;
			m_guideInputContext = null;
			NotifyGuideContext(guideInputContext, "closed");
			guideInputContext?.Dispose();
		}
	}

	private void BindGuideInputContext(LuaTable context)
	{
		if (context != null && m_guideInputContext != null && context.Get<int>("runId") == m_guideInputContext.Get<int>("runId") && context.Get<int>("phaseId") == m_guideInputContext.Get<int>("phaseId") && context.Get<int>("nodeId") == m_guideInputContext.Get<int>("nodeId") && context.Get<int>("viewId") == m_guideInputContext.Get<int>("viewId"))
		{
			if (context != m_guideInputContext)
			{
				context.Dispose();
			}
		}
		else
		{
			NotifyGuideContext(m_guideInputContext, "closed");
			m_guideInputContext?.Dispose();
			m_guideInputContext = context;
		}
		m_managedGuideView = m_guideInputContext != null;
		m_guideViewEpoch++;
		m_guideReady = false;
		m_guideAreaReady = !m_gamepadIsPushArea || !InputManager.IsEnableGamePad || m_guideBindingInitialized;
		UIManager.UnregisterEvent(EUIStatus.Closed, OnGuideViewClosed);
		if (m_managedGuideView)
		{
			UIManager.RegisterEvent(EUIStatus.Closed, OnGuideViewClosed);
		}
	}

	private static bool GuideContextBoolean(LuaTable context, string method, params object[] args)
	{
		if (context == null)
		{
			return false;
		}
		using LuaFunction luaFunction = context.Get<LuaFunction>(method);
		object[] array = luaFunction?.Call(args);
		bool flag = default;
		int num;
		if (array != null && array.Length != 0)
		{
			object obj = array[0];
			if (obj is bool)
			{
				flag = (bool)obj;
				num = 1;
			}
			else
			{
				num = 0;
			}
		}
		else
		{
			num = 0;
		}
		return (byte)((uint)num & (flag ? 1u : 0u)) != 0;
	}

	private static void NotifyGuideContext(LuaTable context, string method, params object[] args)
	{
		if (context == null)
		{
			return;
		}
		using LuaFunction luaFunction = context.Get<LuaFunction>(method);
		luaFunction?.Call(args);
	}

	private static bool IsGuideContextLive(LuaTable context)
	{
		return GuideContextBoolean(context, "isLive");
	}

	private bool IsGuideViewCurrent(LuaTable context, int epoch)
	{
		if (epoch == m_guideViewEpoch)
		{
			if (context != null)
			{
				if (context == m_guideInputContext)
				{
					return IsGuideContextLive(context);
				}
				return false;
			}
			return !m_managedGuideView;
		}
		return false;
	}

	private string CaptureCloseDiagIdentity(LuaTable context, int epoch)
	{
		if (!m_managedGuideView || !MJLog.IsGuideInfoEnabled())
		{
			return null;
		}
		return string.Format("runId={0} phaseId={1} ", context?.Get<int>("runId") ?? 0, context?.Get<int>("phaseId") ?? 0) + string.Format("tokenId={0} viewId={1} ", context?.Get<int>("nodeId") ?? 0, context?.Get<int>("viewId") ?? 0) + $"epoch={epoch} managed={m_managedGuideView} alpha={m_boardAlpha.Value}";
	}

	private void LogCloseDiag(string identity, string eventName, string details)
	{
		if (identity != null)
		{
			MJLog.IsGuideInfoEnabled();
		}
	}

	private static string CloseDiagResult(bool? value)
	{
		if (!value.HasValue)
		{
			return "skipped";
		}
		return value.Value.ToString();
	}

	private bool CheckCloseTimerGuard(LuaTable context, int epoch, bool requirePageOpen, string identity, string timerName)
	{
		bool flag = epoch == m_guideViewEpoch;
		bool? value = null;
		bool? value2 = null;
		bool flag2 = m_isClosing || m_inputCompleted;
		bool? value3 = null;
		bool flag3 = false;
		string arg = "epochMismatch";
		if (flag)
		{
			if (context == null)
			{
				value = !m_managedGuideView;
				flag3 = value.Value;
				arg = (flag3 ? "allowed" : "managedWithoutContext");
			}
			else
			{
				value = context == m_guideInputContext;
				arg = "contextMismatch";
				if (value.Value)
				{
					flag3 = flag2;
					arg = (flag3 ? "allowed" : "closeNotStarted");
				}
			}
		}
		if (flag3)
		{
			value2 = UIManager.GetPage("pageGuideCombinedTip") == this;
			flag3 = value2.Value;
			arg = (flag3 ? "allowed" : "pageInstanceMismatch");
		}
		if (flag3 & requirePageOpen)
		{
			value3 = UIManager.IsPageOpeningOrOpened("pageGuideCombinedTip");
			flag3 = value3.Value;
			arg = (flag3 ? "allowed" : "pageNotOpen");
		}
		LogCloseDiag(identity, "timerCallback", $"timer={timerName} allowed={flag3} reason={arg} " + $"epochMatch={flag} contextMatch={CloseDiagResult(value)} " + "instanceMatch=" + CloseDiagResult(value2) + " " + $"closeStarted={flag2} pageOpen={CloseDiagResult(value3)} pageOpenRequired={requirePageOpen}");
		return flag3;
	}

	private bool CanGuideInput(InputAction action)
	{
		if (m_invalidGuideViewStopped)
		{
			return false;
		}
		if (!m_managedGuideView)
		{
			return true;
		}
		string text;
		if (action == null)
		{
			text = null;
		}
		else
		{
			text = ((action.actionMap == null) ? action.name : (action.actionMap.name + "/" + action.name));
		}
		if (IsGuideContextLive(m_guideInputContext))
		{
			return GuideContextBoolean(m_guideInputContext, "canInput", text, null);
		}
		return false;
	}

	private void TryGuideReady()
	{
		if (m_managedGuideView && !m_guideReady && !m_waitDelay && !m_isClosing && m_lastIsShow && m_guideAreaReady && UIManager.IsPageShowed("pageGuideCombinedTip") && UIManager.GetPage("pageGuideCombinedTip") == this && IsGuideContextLive(m_guideInputContext))
		{
			m_guideReady = true;
			NotifyGuideContext(m_guideInputContext, "ready", "pageGuideCombinedTip");
		}
	}

	private void OnGuideViewClosed(EUIStatus status, VarList args)
	{
		if (!(args.GetString(0) != "pageGuideCombinedTip") && base.status == EUIStatus.Closed)
		{
			UIManager.UnregisterEvent(EUIStatus.Closed, OnGuideViewClosed);
			LuaTable guideInputContext = m_guideInputContext;
			string identity = CaptureCloseDiagIdentity(guideInputContext, m_guideViewEpoch);
			m_guideInputContext = null;
			LogCloseDiag(identity, "viewClosedNotifyBefore", "contextCleared=true");
			NotifyGuideContext(guideInputContext, "closed");
			LogCloseDiag(identity, "viewClosedNotifyAfter", "contextCleared=true");
			guideInputContext?.Dispose();
		}
	}

	private void TrackGuideBindingInitialization()
	{
		if (!(inputActionBinding == null))
		{
			inputActionBinding.OnInitFinished -= OnUIInputActionBindingInitFinished;
			inputActionBinding.OnInitFinished += OnUIInputActionBindingInitFinished;
		}
	}

	private void OnUIInputActionBindingInitFinished()
	{
		m_guideBindingInitialized = true;
		if (!m_invalidGuideViewStopped && !m_pendingGuideOptions && m_hasAppliedGuideOptions && UIManager.GetPage("pageGuideCombinedTip") == this && (!m_managedGuideView || IsGuideContextLive(m_guideInputContext)))
		{
			if (m_gamepadIsPushArea)
			{
				UIPageAreaStateMachine.instance.PushArea(name, "Default");
			}
			m_guideAreaReady = true;
			TryGuideReady();
		}
	}
}
