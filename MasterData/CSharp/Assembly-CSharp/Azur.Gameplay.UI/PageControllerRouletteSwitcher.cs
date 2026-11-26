using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.World.Proxy;
using Gameplay.Manager.UIManager;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.Guide;
using Lens.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using XLua;

namespace Azur.Gameplay.UI;

[CSPage("pageControllerRouletteSwitcher")]
public class PageControllerRouletteSwitcher : Page, IUpdateSystem, ICheckable, IEscSystem, IUISystem
{
	protected const string ON_CLICK_MASK = "onClick_mask";

	protected const string LIST_SHORTCUT_KEYS = "list_shortcutKeys";

	protected const string LIST_OPTIONS = "list_options";

	protected LButtonBinderWrap<UnityAction> m_onClickMask;

	protected LListBinderModuleWrap<CellShortcutKey> m_listShortcutKeys;

	protected LListBinderModuleWrap<CellRouletteSwitcherOption> m_listOptions;

	protected const string PAD_KEY_LOC_MIDDLE = "padKeyLoc_middle";

	protected const string TOGGLE_GROUP_OPTIONS = "toggleGroupOptions";

	protected RectTransform m_padKeyLocMiddle;

	protected LToggleGroup m_toggleGroupOptions;

	public const string NAME = "pageControllerRouletteSwitcher";

	private int m_currRouletteIdx = 1;

	private string m_currRoulettePageName;

	private bool m_isWaitForNextRoulette;

	public const string PAGE_MOUNT = "pageMountRoulette";

	public const string PAGE_CONTROLLER = "pageControllerQuickRoulette";

	public const string PAGE_SOCIAL = "pageSocialQuickRoulette";

	public const string PAGE_HOME = "pageControllerHomeRoulette";

	public const string PAGE_MULTIPLE = "PageMultipleQuickRoulette";

	private const string SOCIAL_ONLY = "socialOnly";

	private const string OPTION_KEY_MOUNT = "ui_roulette_switcher_option_mount";

	private const string OPTION_KEY_QUICK = "ui_roulette_switcher_option_quick";

	private const string OPTION_KEY_SOCIAL = "ui_roulette_switcher_option_social";

	private const string OPTION_KEY_HOME = "ui_roulette_switcher_option_home";

	private const string OPTION_KEY_MULTIPLE = "ui_roulette_switcher_option_multiple";

	private List<string> m_rouletteOptions;

	private readonly Dictionary<string, EControllerRouletteType> m_rouletteTypeDict = new Dictionary<string, EControllerRouletteType>
	{
		{
			"pageControllerQuickRoulette",
			EControllerRouletteType.Quick
		},
		{
			"pageControllerHomeRoulette",
			EControllerRouletteType.Home
		}
	};

	private readonly Dictionary<string, string> m_rouletteTextKeyDict = new Dictionary<string, string>
	{
		{ "pageMountRoulette", "ui_roulette_switcher_option_mount" },
		{ "pageControllerQuickRoulette", "ui_roulette_switcher_option_quick" },
		{ "pageSocialQuickRoulette", "ui_roulette_switcher_option_social" },
		{ "pageControllerHomeRoulette", "ui_roulette_switcher_option_home" },
		{ "PageMultipleQuickRoulette", "ui_roulette_switcher_option_multiple" }
	};

	private readonly List<string> m_editRouletteOptions = new List<string> { "pageMountEditRoulette", "pageSocialEditRoulette", "pageControllerEditQuickRoulette" };

	private bool m_socialOnly;

	private readonly List<EInputKeyType> m_currentKeys = new List<EInputKeyType>();

	private readonly Dictionary<EInputKeyType, string> m_keysConfig = new Dictionary<EInputKeyType, string>
	{
		{
			EInputKeyType.EPageControllerRouletteSwitcherEdit,
			"ui_controller_roulette_edit"
		},
		{
			EInputKeyType.EPageControllerRouletteSwitcherLeave,
			"ui_controller_roulette_leave"
		},
		{
			EInputKeyType.EBack,
			"ui_shortcut_text_close"
		}
	};

	private InputAction m_leaveAction;

	private AxisControl m_leaveAxisControl;

	private bool m_leaveCheck;

	private const float LEAVE_THRESHOLD = 0.2f;

	private const string LEAVE_ACTION = "GamepadUI/PageControllerRouletteSwitcher_Leave";

	private LuaTable m_guideTable;

	private LuaTable m_guideInputContext;

	private bool m_managedGuideView;

	private int m_guideViewEpoch;

	private bool m_guideViewReady;

	private string m_guideSwitchName;

	private bool m_guideOnlyGamepad;

	private bool m_lastGamepadEnabled;

	private Coroutine m_guideCloseCoroutine;

	private int m_guideIndex;

	private const string GUIDE_TABLE = "guideTb";

	private const string GUIDE_TARGET_INDEX = "guideTargetIndex";

	private const string GUIDE_ROULETTE_ID = "guideRouletteId";

	private const string GUIDE_CLOSE_EVENT = "GuideGamepadRouletteClose";

	private const string GUIDE_UPDATE_EVENT = "GuideGamepadRouletteUpdate";

	private const string GUIDE_SWITCH_NAME = "guideSwitchName";

	private const string GUIDE_ONLY_GAMEPAD = "guideOnlyGamepad";

	public override void BindComponent()
	{
		base.BindComponent();
		m_padKeyLocMiddle = bind.GetComponent<RectTransform>("padKeyLoc_middle");
		m_toggleGroupOptions = bind.GetComponent<LToggleGroup>("toggleGroupOptions");
		m_onClickMask = new LButtonBinderWrap<UnityAction>("onClick_mask", bind);
		m_listShortcutKeys = new LListBinderModuleWrap<CellShortcutKey>("list_shortcutKeys", bind, this);
		m_listOptions = new LListBinderModuleWrap<CellRouletteSwitcherOption>("list_options", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listShortcutKeys.Dispose();
		m_listOptions.Dispose();
	}

	public override void Created()
	{
		m_onClickMask.Add = OnMaskClickBack;
		m_listShortcutKeys.SetOnAddAction(OnShortcutKeysAdd);
		m_listOptions.SetOnAddAction(OnRouletteOptionAdd);
		m_leaveAction = InputManager.GetAction("GamepadUI/PageControllerRouletteSwitcher_Leave");
		m_leaveAxisControl = ((m_leaveAction != null && m_leaveAction.controls.Count > 0) ? (m_leaveAction.controls.get_Item(0) as AxisControl) : null);
	}

	public bool Check(UIOptions options)
	{
		if (AzurWorld.QuickItemMgr.isShowQuickItemBar)
		{
			return false;
		}
		if (options is LuaUIOptions luaUIOptions && luaUIOptions.Get<bool>("socialOnly") && !AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(174))
		{
			return false;
		}
		if (AzurWorld.IntegrateMgr.SystemUnlockModule.CheckIsDisableSystem(1, noTip: true))
		{
			AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.Get("notice_task_disablesystemfunction", TDWordsTable.GetValue("ui_roulette_switcher_option_quick")));
			return false;
		}
		if (AzurWorld.proxyCenter.curWorldType == EWorldType.Interim)
		{
			return AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(5);
		}
		return true;
	}

	public override void OnShow()
	{
		base.OnShow();
		SetOtherUIActive(active: false);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		InitData();
		UIManager.RegisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.RegisterEvent(EUIStatus.Hide, OnPageHide);
		InputManager.AddKeyListener(EInputKeyType.EPageControllerRouletteSwitcherSwitch, OnKeyEventSwitch);
		if (GuideConst.InputKey2ActionMap.TryGetValue(EInputKeyType.EPageControllerRouletteSwitcherSwitch, out var value))
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, value, 5, m_padKeyLocMiddle, new Vector2(0f, 0f), LuaCallMode.Self);
		}
		SwitchToNextRoulette(m_currRouletteIdx);
	}

	public override void OnHide()
	{
		base.OnHide();
		SetOtherUIActive(active: true);
		m_leaveCheck = false;
	}

	public override void OnClose()
	{
		NotifyGuideContext(m_guideInputContext, "closing");
		m_guideViewEpoch++;
		base.OnClose();
		m_onClickMask.Remove = OnMaskClickBack;
		UIManager.UnregisterEvent(EUIStatus.Showed, OnPageShowed);
		UIManager.UnregisterEvent(EUIStatus.Hide, OnPageHide);
		InputManager.RemoveKeyListener(EInputKeyType.EPageControllerRouletteSwitcherSwitch, OnKeyEventSwitch);
		InputManager.RemoveKeyListener(EInputKeyType.EBack, OnKeyEventBack);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		OnCloseCallback();
		if (m_guideTable != null)
		{
			if (m_managedGuideView)
			{
				LuaShitManager.GuideManager.DoMgrRemoveListenerFunc<LuaTable>("GuideGamepadRouletteClose", OnGuideCloseRequest);
			}
			else
			{
				LuaShitManager.GuideManager.DoMgrRemoveListenerFunc("GuideGamepadRouletteClose", OnClickBack);
			}
			LuaShitManager.GuideManager.DoMgrRemoveListenerFunc<LuaTable>("GuideGamepadRouletteUpdate", OnGuideRouletteOptionUpdate);
			ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
			if (TryGetGuideSwitchIndex(out var _))
			{
				if (!m_guideOnlyGamepad)
				{
					UIManager.UnregisterEvent(EUIStatus.Closed, OnPageClose);
				}
				UIBinding uIBinding = bind?.uiBinding;
				if (uIBinding != null)
				{
					if (m_guideCloseCoroutine != null)
					{
						uIBinding.StopCoroutine(m_guideCloseCoroutine);
					}
					m_guideCloseCoroutine = null;
				}
			}
		}
		m_guideTable = null;
	}

	public void OnEsc()
	{
	}

	public void OnUpdate(float time)
	{
		if (m_managedGuideView && !GuideContextBoolean(m_guideInputContext, "isLive"))
		{
			UIManager.Close(name);
			return;
		}
		TryGuideReady();
		if (m_guideTable == null && m_leaveCheck && m_leaveAxisControl != null && m_leaveAxisControl.ReadValue() < 0.2f)
		{
			OnClickBack();
		}
	}

	private void InitData()
	{
		BindGuideInputContext(null);
		if (options is RouletteSwitcherParams { RouletteOptions: not null } rouletteSwitcherParams && rouletteSwitcherParams.RouletteOptions.Count > 0)
		{
			m_rouletteOptions = rouletteSwitcherParams.RouletteOptions.Keys.ToList();
			m_currRouletteIdx = rouletteSwitcherParams.SelectedRouletteIdx;
		}
		else
		{
			List<string> rouletteOptions;
			switch (AzurWorld.proxyCenter.curWorldType)
			{
			case EWorldType.Home:
			case EWorldType.HomeBase:
			case EWorldType.HomeDorm:
				rouletteOptions = new List<string> { "pageSocialQuickRoulette", "pageControllerQuickRoulette", "pageControllerHomeRoulette" };
				break;
			case EWorldType.Interim:
				rouletteOptions = new List<string> { "pageControllerQuickRoulette" };
				break;
			default:
				rouletteOptions = ((!AzurWorld.MultiPlayerCityMgr.IsInMultiPlayerCity() && (AzurWorld.MultiPlayerCityMgr.CalcCurPosAreaId() <= 0 || MountUtil.CheckSceneCanMount())) ? new List<string> { "pageSocialQuickRoulette", "pageControllerQuickRoulette", "pageMountRoulette" } : new List<string> { "pageSocialQuickRoulette", "pageControllerQuickRoulette" });
				break;
			}
			m_rouletteOptions = rouletteOptions;
			m_currRouletteIdx = Math.Clamp(m_currRouletteIdx, 0, m_rouletteOptions.Count - 1);
		}
		if (options is LuaUIOptions luaUIOptions)
		{
			m_guideTable = luaUIOptions.Get<LuaTable>("guideTb");
			if (m_guideTable != null)
			{
				BindGuideInputContext(m_guideTable.Get<LuaTable>("guideInputContext"));
				m_lastGamepadEnabled = InputManager.IsEnableGamePad;
				ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
				m_guideSwitchName = m_guideTable.SafeGet<string>("guideSwitchName");
				m_guideOnlyGamepad = m_guideTable.SafeGet<bool>("guideOnlyGamepad");
				m_guideIndex = m_guideTable.SafeGet<int>("guideTargetIndex");
				if (m_managedGuideView)
				{
					LuaShitManager.GuideManager.DoMgrAddListenerFunc<LuaTable>("GuideGamepadRouletteClose", OnGuideCloseRequest);
				}
				else
				{
					LuaShitManager.GuideManager.DoMgrAddListenerFunc("GuideGamepadRouletteClose", OnClickBack);
				}
				LuaShitManager.GuideManager.DoMgrAddListenerFunc<LuaTable>("GuideGamepadRouletteUpdate", OnGuideRouletteOptionUpdate);
				if (TryGetGuideSwitchIndex(out var index))
				{
					if (index != m_currRouletteIdx)
					{
						int num = RestrictIdx(m_currRouletteIdx + 1);
						if (num != index)
						{
							List<string> rouletteOptions2 = m_rouletteOptions;
							int index2 = index;
							List<string> rouletteOptions = m_rouletteOptions;
							int index3 = num;
							string text = m_rouletteOptions.get_Item(num);
							string text2 = m_rouletteOptions.get_Item(index);
							string text3;
							rouletteOptions2.set_Item(index2, text3 = text);
							rouletteOptions.set_Item(index3, text3 = text2);
						}
						if (UIManager.IsPageShowed(m_guideSwitchName))
						{
							m_currRouletteIdx = num;
						}
					}
					if (!m_guideOnlyGamepad)
					{
						UIManager.RegisterEvent(EUIStatus.Closed, OnPageClose);
					}
					SetupGuideOptions(m_guideIndex);
				}
			}
			else
			{
				m_socialOnly = luaUIOptions.Get<bool>("socialOnly");
				if (m_socialOnly)
				{
					m_currRouletteIdx = m_rouletteOptions.IndexOf("pageSocialQuickRoulette");
				}
				else
				{
					m_currRouletteIdx = m_rouletteOptions.IndexOf("pageControllerQuickRoulette");
				}
			}
		}
		m_listOptions.Count = m_rouletteOptions.Count;
		RefreshShortcutKeys();
	}

	private void OnPageShowed(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (string.Equals(text, name))
		{
			m_leaveCheck = true;
			if (options is RouletteSwitcherParams { LeaveType: ERouletteSwitcherLeaveType.CommonBack })
			{
				m_leaveCheck = false;
				InputManager.AddKeyListener(EInputKeyType.EBack, OnKeyEventBack);
			}
		}
		if (m_editRouletteOptions.Contains(text))
		{
			OnClickBack();
		}
		else if (m_rouletteOptions.Contains(text))
		{
			if (!m_managedGuideView)
			{
				InputManager.SetGamepadUIInputMap("pageControllerRouletteSwitcher", isEnable: true);
			}
			m_isWaitForNextRoulette = false;
		}
	}

	private void OnPageHide(EUIStatus id, VarList args)
	{
		string item = args.GetString(0);
		if (m_rouletteOptions.Contains(item))
		{
			if (!m_managedGuideView)
			{
				InputManager.SetGamepadUIInputMap("pageControllerRouletteSwitcher", isEnable: false);
			}
			if (!m_isWaitForNextRoulette)
			{
				OnClickBack();
			}
		}
	}

	private void OnPageClose(EUIStatus id, VarList args)
	{
		string b = args.GetString(0);
		if (!string.Equals(m_guideSwitchName, b, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		UIBinding uIBinding = bind?.uiBinding;
		if (uIBinding != null)
		{
			if (m_guideCloseCoroutine != null)
			{
				uIBinding.StopCoroutine(m_guideCloseCoroutine);
			}
			m_guideCloseCoroutine = uIBinding.StartCoroutine(DelayClosePage());
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		bool isEnableGamePad = InputManager.IsEnableGamePad;
		if (m_lastGamepadEnabled != isEnableGamePad)
		{
			m_lastGamepadEnabled = isEnableGamePad;
			OnClickBack();
		}
	}

	private void OnGuideCloseRequest(LuaTable data)
	{
		using LuaTable luaTable = data?.Get<LuaTable>("guideInputContext");
		if (luaTable != null && m_guideInputContext != null && GuideContextBoolean(luaTable, "isLive") && luaTable.Get<int>("runId") == m_guideInputContext.Get<int>("runId") && luaTable.Get<int>("phaseId") == m_guideInputContext.Get<int>("phaseId"))
		{
			OnClickBack();
		}
	}

	private void OnMaskClickBack()
	{
		if (CanGuideInput("UI/Click"))
		{
			OnClickBack();
		}
	}

	private void OnClickBack()
	{
		if (m_managedGuideView && !GuideContextBoolean(m_guideInputContext, "isLive"))
		{
			return;
		}
		if (!string.IsNullOrEmpty(m_guideSwitchName) && !m_guideOnlyGamepad && (m_isWaitForNextRoulette || UIManager.IsPageShowed(m_guideSwitchName)))
		{
			UIManager.ShowOrHide(name, InputManager.IsEnableGamePad);
			return;
		}
		NotifyGuideContext(m_guideInputContext, "closing");
		foreach (string rouletteOption in m_rouletteOptions)
		{
			UIManager.Close(rouletteOption);
		}
		UIManager.Close(name);
	}

	private int RestrictIdx(int newIdx)
	{
		return (int)Mathf.Repeat(newIdx, m_rouletteOptions.Count);
	}

	private static bool CanOpenMountRoulette()
	{
		if (Macro.NotAllowMountRoulette)
		{
			return false;
		}
		return AzurWorld.PlayableUnitMgr.IsPlayableAllowMount();
	}

	private bool IsRouletteUnlocked(string rouletteName)
	{
		return rouletteName switch
		{
			"pageMountRoulette" => AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(10) && AzurWorld.IntegrateMgr.SystemUnlockModule.getSystemIsOpen(101) && CanOpenMountRoulette() && !m_socialOnly, 
			"pageControllerQuickRoulette" => !m_socialOnly, 
			"pageSocialQuickRoulette" => AzurWorld.IntegrateMgr.SystemUnlockModule.Check(174), 
			"pageControllerHomeRoulette" => !m_socialOnly, 
			"PageMultipleQuickRoulette" => !m_socialOnly, 
			_ => false, 
		};
	}

	private bool IsRouletteEditable(string rouletteName)
	{
		return rouletteName switch
		{
			"pageMountRoulette" => true, 
			"pageControllerQuickRoulette" => ControllerRouletteCommon.IsControllerRouletteEditable(), 
			"pageSocialQuickRoulette" => true, 
			_ => false, 
		};
	}

	private void OnKeyEventSwitch(bool isPress)
	{
		if (m_managedGuideView && (!isPress || !CanGuideInput(GuideActionName(EInputKeyType.EPageControllerRouletteSwitcherSwitch))))
		{
			return;
		}
		int num = 0;
		int num2 = m_currRouletteIdx;
		while (num++ < m_rouletteOptions.Count)
		{
			if (m_guideTable != null)
			{
				if (TryGetGuideSwitchIndex(out var index))
				{
					num2 = index;
				}
			}
			else
			{
				num2 = RestrictIdx(num2 + 1);
			}
			if (num2 == m_currRouletteIdx || num2 < 0 || num2 >= m_rouletteOptions.Count)
			{
				break;
			}
			if (IsRouletteUnlocked(m_rouletteOptions.get_Item(num2)))
			{
				SwitchToNextRoulette(num2);
				break;
			}
		}
	}

	private void OnKeyEventLeave(bool isPress)
	{
		if (!m_managedGuideView || (isPress && CanGuideInput("GamepadUI/PageControllerRouletteSwitcher_Leave")))
		{
			OnClickBack();
		}
	}

	private void OnKeyEventBack(bool isPress)
	{
		if (!m_managedGuideView || (isPress && CanGuideInput(GuideActionName(EInputKeyType.EBack))))
		{
			OnClickBack();
		}
	}

	private void SwitchToNextRoulette(int newIdx)
	{
		if (newIdx < 0 || newIdx >= m_rouletteOptions.Count)
		{
			return;
		}
		string text = m_rouletteOptions.get_Item(newIdx);
		if ((!(text == "pageMountRoulette") || CanOpenMountRoulette()) && !(text == m_currRoulettePageName) && (!(text == "pageSocialQuickRoulette") || AzurWorld.IntegrateMgr.SystemUnlockModule.CheckAndTip(174)))
		{
			m_isWaitForNextRoulette = true;
			if (!string.IsNullOrEmpty(m_currRoulettePageName))
			{
				UIManager.Close(m_currRoulettePageName);
			}
			m_currRoulettePageName = text;
			CommonUIOptions<int, bool, int, UIOptions> commonUIOptions = ClassManager.Get<CommonUIOptions<int, bool, int, UIOptions>>();
			commonUIOptions.value2 = false;
			if (m_guideTable != null)
			{
				int num = m_guideTable.SafeGet<int>("guideRouletteId");
				commonUIOptions.value2 = num > 0;
				commonUIOptions.value3 = ((num > 0) ? num : m_guideIndex);
			}
			if (m_rouletteTypeDict.TryGetValue(text, out var value))
			{
				commonUIOptions.value1 = (int)value;
			}
			if (options is RouletteSwitcherParams rouletteSwitcherParams && rouletteSwitcherParams.RouletteOptions.TryGetValue(text, out var value2))
			{
				commonUIOptions.value4 = value2;
			}
			UIManager.Open(text, commonUIOptions);
			m_toggleGroupOptions.selected = newIdx;
			m_currRouletteIdx = newIdx;
			RefreshShortcutKeys();
		}
	}

	private void RefreshShortcutKeys()
	{
		m_currentKeys.Clear();
		if (m_currRouletteIdx >= 0 && m_currRouletteIdx < m_rouletteOptions.Count && IsRouletteEditable(m_rouletteOptions.get_Item(m_currRouletteIdx)))
		{
			m_currentKeys.Add(EInputKeyType.EPageControllerRouletteSwitcherEdit);
		}
		if (options is RouletteSwitcherParams { LeaveType: var leaveType })
		{
			switch (leaveType)
			{
			case ERouletteSwitcherLeaveType.ReleaseKey:
				m_currentKeys.Add(EInputKeyType.EPageControllerRouletteSwitcherLeave);
				break;
			case ERouletteSwitcherLeaveType.CommonBack:
				m_currentKeys.Add(EInputKeyType.EBack);
				break;
			}
		}
		else
		{
			m_currentKeys.Add(EInputKeyType.EPageControllerRouletteSwitcherLeave);
		}
		m_listShortcutKeys.Count = m_currentKeys.Count;
	}

	private void OnShortcutKeysAdd(GameObject go, int index, bool isReload, CellShortcutKey key)
	{
		if (index >= m_currentKeys.Count)
		{
			return;
		}
		EInputKeyType eInputKeyType = m_currentKeys.get_Item(index);
		if (m_keysConfig.TryGetValue(eInputKeyType, out var value))
		{
			ConstructSingleShortcutParams(eInputKeyType, value, out var param);
			if (param != null)
			{
				key?.DealWithShortcutAndTxtGamepad(param);
			}
		}
	}

	private void ConstructSingleShortcutParams(EInputKeyType keyType, string textKey, out SingleShortcutParams param)
	{
		param = null;
		if (!GuideConst.InputKey2ActionMap.TryGetValue(keyType, out var value))
		{
			return;
		}
		InputAction action = InputManager.GetAction(value);
		if (action != null)
		{
			string actionName = InputManager.GetActionName(action);
			TDWords data = TDWordsTable.GetData(textKey);
			string text = ((!(data != null)) ? textKey : data.words?.value);
			if (text != null && actionName != null)
			{
				param = new SingleShortcutParams
				{
					keyDesc = actionName,
					keyCode = text
				};
			}
		}
	}

	private void OnRouletteOptionAdd(GameObject go, int index, bool isReload, CellRouletteSwitcherOption rouletteOption)
	{
		if (index < m_rouletteOptions.Count && rouletteOption != null)
		{
			string text = m_rouletteOptions.get_Item(index);
			rouletteOption.SetIsUnlocked(IsRouletteUnlocked(text));
			if (m_rouletteTextKeyDict.TryGetValue(text, out var value))
			{
				TDWords data = TDWordsTable.GetData(value);
				string optionName = ((!(data != null)) ? value : data.words?.value);
				rouletteOption.SetOptionName(optionName);
			}
		}
	}

	private void SetOtherUIActive(bool active)
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.OnOperationBtnShow, VarList.Get() > active);
		if (!(UIManager.GetPage(UIPageName.pageMainCity) is PageMainCity pageMainCity))
		{
			return;
		}
		if (active)
		{
			if (UIManager.IsPageInStackTop(UIPageName.pageMainCity))
			{
				pageMainCity.gameObject.transform.localScale = Vector3.one;
			}
		}
		else
		{
			pageMainCity.gameObject.transform.localScale = new Vector3(0f, 1f, 1f);
		}
	}

	private bool TryGetGuideSwitchIndex(out int index)
	{
		index = -1;
		if (!string.IsNullOrEmpty(m_guideSwitchName))
		{
			index = m_rouletteOptions.IndexOf(m_guideSwitchName);
			if (index >= 0)
			{
				return true;
			}
		}
		return false;
	}

	private IEnumerator DelayClosePage()
	{
		LuaTable context = m_guideInputContext;
		int epoch = m_guideViewEpoch;
		string switchName = m_guideSwitchName;
		yield return null;
		if (epoch == m_guideViewEpoch && (context == null || (context == m_guideInputContext && GuideContextBoolean(context, "isLive"))))
		{
			NotifyGuideContext(context, "closing");
			if (!string.IsNullOrEmpty(switchName))
			{
				UIManager.Close(switchName);
			}
			UIManager.Close(name);
		}
	}

	private void OnGuideRouletteOptionUpdate(LuaTable table)
	{
		if (table == null)
		{
			return;
		}
		LuaTable luaTable = table.Get<LuaTable>("guideInputContext");
		if (m_managedGuideView && luaTable == null)
		{
			return;
		}
		if (luaTable != null)
		{
			if (!GuideContextBoolean(luaTable, "isLive") || (m_managedGuideView && GuideContextBoolean(m_guideInputContext, "isLive") && (luaTable.Get<int>("runId") != m_guideInputContext.Get<int>("runId") || luaTable.Get<int>("phaseId") != m_guideInputContext.Get<int>("phaseId"))))
			{
				luaTable.Dispose();
				return;
			}
			if (!m_managedGuideView)
			{
				LuaShitManager.GuideManager.DoMgrRemoveListenerFunc("GuideGamepadRouletteClose", OnClickBack);
				LuaShitManager.GuideManager.DoMgrAddListenerFunc<LuaTable>("GuideGamepadRouletteClose", OnGuideCloseRequest);
			}
			BindGuideInputContext(luaTable);
		}
		m_guideIndex = table.SafeGet<int>("guideTargetIndex");
		SetupGuideOptions(m_guideIndex);
	}

	private static string GuideActionName(EInputKeyType key)
	{
		if (!GuideConst.InputKey2ActionMap.TryGetValue(key, out var value))
		{
			return "UI/Cancel";
		}
		return value;
	}

	private void BindGuideInputContext(LuaTable context)
	{
		if (m_guideInputContext != null)
		{
			NotifyGuideContext(m_guideInputContext, "closed");
			m_guideInputContext.Dispose();
		}
		m_guideInputContext = context;
		m_managedGuideView = context != null;
		m_guideViewEpoch++;
		m_guideViewReady = false;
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

	private bool CanGuideInput(string action)
	{
		if (m_managedGuideView)
		{
			if (GuideContextBoolean(m_guideInputContext, "isLive"))
			{
				return GuideContextBoolean(m_guideInputContext, "canInput", action, null);
			}
			return false;
		}
		return true;
	}

	private void TryGuideReady()
	{
		if (m_managedGuideView && !m_guideViewReady && UIManager.IsPageShowed(name) && !string.IsNullOrEmpty(m_currRoulettePageName) && UIManager.IsPageShowed(m_currRoulettePageName) && GuideContextBoolean(m_guideInputContext, "isLive"))
		{
			m_guideViewReady = true;
			NotifyGuideContext(m_guideInputContext, "ready", name);
		}
	}

	private void OnGuideViewClosed(EUIStatus status, VarList args)
	{
		if (!(args.GetString(0) != name))
		{
			UIManager.UnregisterEvent(EUIStatus.Closed, OnGuideViewClosed);
			LuaTable guideInputContext = m_guideInputContext;
			m_guideInputContext = null;
			NotifyGuideContext(guideInputContext, "closed");
			guideInputContext?.Dispose();
		}
	}

	private void SetupGuideOptions(int index)
	{
		if (UIManager.IsPageShowed(m_guideSwitchName))
		{
			Page page = UIManager.GetPage(m_guideSwitchName);
			CommonUIOptions<int, bool, int, UIOptions> commonUIOptions = ClassManager.Get<CommonUIOptions<int, bool, int, UIOptions>>();
			int num = m_guideTable.SafeGet<int>("guideRouletteId");
			commonUIOptions.value2 = num > 0;
			commonUIOptions.value3 = ((num > 0) ? num : index);
			if (m_rouletteTypeDict.TryGetValue(m_guideSwitchName, out var value))
			{
				commonUIOptions.value1 = (int)value;
			}
			page.SetOptions(commonUIOptions);
		}
	}
}
