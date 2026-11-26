using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI.Util;
using MJUnionSDK;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI.Option;

[CSPage("pageOption")]
public class PageOption : Page, IEscSystem, IUISystem, IUpdateSystem
{
	protected const string GO_DEFAULT_BTN = "goDefaultBtn";

	protected const string GO_VIEW = "goView";

	protected const string GO_LANGUAGE_BTN = "goLanguageBtn";

	protected const string GO_UI_SET = "goUISet";

	protected const string GO_BOARD = "goBoard";

	protected const string GROUP_SELECT_ID = "groupSelectId";

	protected const string TITLE_LIST = "titleList";

	protected const string VIEW = "view";

	protected const string ON_CLICK_TOGGLE_GROUP = "onClick_toggleGroup";

	protected const string ON_CLICK_DEFAULT_BTN = "onClick_defaultBtn";

	protected const string ON_CLICK_LANGUAGE_BTN = "onClick_languageBtn";

	protected const string KEY_MASK = "keyMask";

	protected const string ON_CLICK_CLOSE_PAGE = "onClickClosePage";

	protected const string MODULE_COMMON_BOTTOM_TAB = "moduleCommonBottomTab";

	protected const string ON_CLICK_RETURN = "onClickReturn";

	protected const string GO_RETURN = "goReturn";

	protected const string GO_CLOSE = "goClose";

	protected GameObjectBinderWrapBool m_goDefaultBtn;

	protected GameObjectBinderWrapBool m_goView;

	protected GameObjectBinderWrapBool m_goLanguageBtn;

	protected GameObjectBinderWrapBool m_goUISet;

	protected GameObjectBinderWrapBool m_goBoard;

	protected LTabGroupBinderWrapInt m_groupSelectId;

	protected LListBinderModuleWrap<CellOptionToggle> m_titleList;

	protected UIBindingBinderWrap<ModuleOptionView> m_view;

	protected LTabGroupBinderWrap<UnityAction<int>> m_onClickToggleGroup;

	protected LButtonBinderWrap<UnityAction> m_onClickDefaultBtn;

	protected LButtonBinderWrap<UnityAction> m_onClickLanguageBtn;

	protected UIBindingBinderWrap<ModuleOptionMask> m_keyMask;

	protected LButtonBinderWrap<UnityAction> m_onClickClosePage;

	protected UIBindingBinderWrap<ModuleCommonBottomTab> m_moduleCommonBottomTab;

	protected LButtonBinderWrap<UnityAction> m_onClickReturn;

	protected GameObjectBinderWrapBool m_goReturn;

	protected GameObjectBinderWrapBool m_goClose;

	protected const string TABLE_VIEW = "tableView";

	protected LTableView m_tableView;

	private SortedDictionary<int, SortedDictionary<int, List<TDOptionData>>> optionTdDict = new SortedDictionary<int, SortedDictionary<int, List<TDOptionData>>>();

	public int curClassType;

	public static bool deviceLoadDirty;

	private UINavigationBinding m_navigationBinding;

	private List<SettingType> onlyForPlayStation = new List<SettingType> { SettingType.GamepadSound };

	private Dictionary<SettingType, string> changeKeySnapShot = new Dictionary<SettingType, string>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_tableView = bind.GetComponent<LTableView>("tableView");
		m_goDefaultBtn = new GameObjectBinderWrapBool("goDefaultBtn", bind);
		m_goView = new GameObjectBinderWrapBool("goView", bind);
		m_goLanguageBtn = new GameObjectBinderWrapBool("goLanguageBtn", bind);
		m_goUISet = new GameObjectBinderWrapBool("goUISet", bind);
		m_goBoard = new GameObjectBinderWrapBool("goBoard", bind);
		m_groupSelectId = new LTabGroupBinderWrapInt("groupSelectId", bind);
		m_titleList = new LListBinderModuleWrap<CellOptionToggle>("titleList", bind, this);
		m_view = new UIBindingBinderWrap<ModuleOptionView>("view", bind, this);
		m_onClickToggleGroup = new LTabGroupBinderWrap<UnityAction<int>>("onClick_toggleGroup", bind);
		m_onClickDefaultBtn = new LButtonBinderWrap<UnityAction>("onClick_defaultBtn", bind);
		m_onClickLanguageBtn = new LButtonBinderWrap<UnityAction>("onClick_languageBtn", bind);
		m_keyMask = new UIBindingBinderWrap<ModuleOptionMask>("keyMask", bind, this);
		m_onClickClosePage = new LButtonBinderWrap<UnityAction>("onClickClosePage", bind);
		m_moduleCommonBottomTab = new UIBindingBinderWrap<ModuleCommonBottomTab>("moduleCommonBottomTab", bind, this);
		m_onClickReturn = new LButtonBinderWrap<UnityAction>("onClickReturn", bind);
		m_goReturn = new GameObjectBinderWrapBool("goReturn", bind);
		m_goClose = new GameObjectBinderWrapBool("goClose", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_titleList.Dispose();
		m_view.Dispose();
		m_keyMask.Dispose();
		m_moduleCommonBottomTab.Dispose();
	}

	public override void Created()
	{
		m_onClickDefaultBtn.Add = OnClickDefault;
		m_onClickLanguageBtn.Add = OnClickLanguage;
		if (AzurWorld.Instance.inGame)
		{
			AzurWorld.SettingManager.RegisterEvent(ESettingEvent.RefreshOption, OnRefreshOption);
		}
		InitOptionTD();
		m_onClickClosePage.Add = OnEsc;
		m_onClickReturn.Add = OnEsc;
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		m_goClose.Value = !InputManager.IsEnableGamePad;
		GameSettingManager.RefreshVolatileSetting();
		InitTitleList();
		CreateChangeKeySnapShot();
		GameSettingManager.Instance.CreateSnapshot();
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_L1, OnPrevTab);
		UIPageAreaStateMachine.instance.AddKeyListener(name, "Default", EInputKeyType.EGamepadUI_R1, OnNextTab);
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		if (inputActionBinding != null)
		{
			inputActionBinding.enableRStickScroll = false;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		if (AzurWorld.Instance.inGame)
		{
			AzurWorld.SettingManager.UnregisterEvent(ESettingEvent.RefreshOption, OnRefreshOption);
		}
		GameSettingManager.ApplyAllTemp();
		GameSettingManager.TrySaveKeyJson();
		HashSet<SettingType> hashSet = GameSettingManager.Instance.DiffSnapshot();
		GameSettingManager.TrySaveServerSettings(hashSet);
		GameSettingManager.Instance.PointLog(hashSet);
		GameSettingManager.Instance.PointKeyLog(changeKeySnapShot);
		changeKeySnapShot.Clear();
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_L1, OnPrevTab);
		UIPageAreaStateMachine.instance.RemoveKeyListener(name, "Default", EInputKeyType.EGamepadUI_R1, OnNextTab);
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		if (inputActionBinding != null)
		{
			inputActionBinding.enableRStickScroll = true;
		}
	}

	private void OnPrevTab(bool isPress)
	{
		m_moduleCommonBottomTab.Value.SwitchToPrevTab();
		if ((bool)m_navigationBinding)
		{
			m_navigationBinding.ResetCurrentArea();
		}
	}

	private void OnNextTab(bool isPress)
	{
		m_moduleCommonBottomTab.Value.SwitchToNextTab();
		if ((bool)m_navigationBinding)
		{
			m_navigationBinding.ResetCurrentArea();
		}
	}

	public override bool GamepadEsc()
	{
		Page page = UIManager.GetPage("pageCommonWeb");
		if (page != null && page.isShowed)
		{
			UIManager.Close("pageCommonWeb");
			return true;
		}
		return base.GamepadEsc();
	}

	protected void InitOptionTD()
	{
		optionTdDict.Clear();
		foreach (KeyValuePair<int, TDOptionDataClass> item2 in TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetInstance())
		{
			TDOptionDataClass value = item2.Value;
			int id = value.id;
			int num = (AppConfigManager.IsPcPlatformForUI ? 2 : 3);
			if (value.displayFilters == 1 || value.displayFilters == num)
			{
				EOptionFication eOptionFication = (EOptionFication)id;
				if ((AzurWorld.Instance.inGame || eOptionFication == EOptionFication.Image || eOptionFication == EOptionFication.Account || eOptionFication == EOptionFication.Voice || eOptionFication == EOptionFication.Language) && (MJSDKManager.isLogin || eOptionFication != EOptionFication.Account) && (eOptionFication != EOptionFication.Image || !RuntimeConfigurationManager.IsCloudGame) && !optionTdDict.ContainsKey(id))
				{
					optionTdDict.set_Item(id, new SortedDictionary<int, List<TDOptionData>>());
				}
			}
		}
		foreach (KeyValuePair<int, TDOptionData> item3 in TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetInstance())
		{
			TDOptionData value2 = item3.Value;
			if (TDOptionDataTable.isActive(value2) == 0 || TDOptionDataTable.IsShow(value2) == 0)
			{
				continue;
			}
			if (!AzurWorld.Instance.inGame)
			{
				SettingType id2 = (SettingType)value2.id;
				if (id2 == SettingType.OutStuck || id2 == SettingType.LogoutCurAccount)
				{
					continue;
				}
			}
			List<int> clientType = value2.clientType;
			int item = (AppConfigManager.IsPcPlatformForUI ? 1 : 2);
			if (!clientType.Contains(item))
			{
				continue;
			}
			int optionclassification = value2.optionclassification1;
			int optionclassification2 = value2.optionclassification2;
			if (Enum.IsDefined(typeof(SettingType), value2.id))
			{
				SettingType id3 = (SettingType)value2.id;
				if (RuntimeConfigurationManager.IsRuntimePolicyActive() && GameSettingManager.IsSettingHiddenByPolicy(id3))
				{
					continue;
				}
			}
			SortedDictionary<int, List<TDOptionData>> sortedDictionary = null;
			if (optionTdDict.ContainsKey(optionclassification))
			{
				sortedDictionary = optionTdDict.get_Item(optionclassification);
				if (!sortedDictionary.ContainsKey(optionclassification2))
				{
					sortedDictionary.set_Item(optionclassification2, new List<TDOptionData>());
				}
				sortedDictionary.get_Item(optionclassification2).Add(value2);
			}
		}
		foreach (KeyValuePair<int, SortedDictionary<int, List<TDOptionData>>> item4 in optionTdDict)
		{
			foreach (KeyValuePair<int, List<TDOptionData>> item5 in item4.Value)
			{
				item5.Value.Sort((TDOptionData a, TDOptionData b) => (a.orderId != b.orderId) ? a.orderId.CompareTo(b.orderId) : a.id.CompareTo(b.id));
			}
		}
		List<int> list = optionTdDict.Keys.ToList();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			int key = list.get_Item(num2);
			if (optionTdDict.get_Item(key).Count == 0)
			{
				optionTdDict.Remove(key);
			}
		}
	}

	protected void InitTitleList()
	{
		RefreshTabList();
	}

	private void RefreshTabList()
	{
		List<int> list = optionTdDict.Keys.ToList();
		CommonBottomTabParam commonBottomTabParam = ClassManager.Get<CommonBottomTabParam>();
		foreach (int item in list)
		{
			if (!AppConfigManager.IsMobilePlatformForUI || InputManager.IsEnableGamePad || item != 2)
			{
				TDOptionDataClass data = TDBaseTable<TDOptionDataClassTable, TDOptionDataClass, int>.GetData(item);
				string value = data.optionclassName.value;
				string icon = data.icon[0];
				string reddot = $"Setting_Tab{data.id}";
				commonBottomTabParam.tabs.Add(new CommonBottomTabItemData
				{
					icon = icon,
					title = value,
					tabId = item,
					reddot = reddot
				});
			}
		}
		commonBottomTabParam.style = CommonBottomTabParam.Style.Dark;
		commonBottomTabParam.defaultSelectIndex = 0;
		commonBottomTabParam.onTabSelected = OnClickTab;
		m_moduleCommonBottomTab.Value.SetData(commonBottomTabParam);
	}

	protected void OnClickTab(int index, CommonBottomTabItemData data)
	{
		int tabId = data.tabId;
		SortedDictionary<int, List<TDOptionData>> optionDataBySection = optionTdDict.get_Item(tabId);
		m_view.Value.SetType(tabId, optionDataBySection);
		curClassType = tabId;
		m_goDefaultBtn.Value = tabId != 7;
		m_goLanguageBtn.Value = false;
		m_tableView.verticalNormalizedPosition = 1f;
	}

	private void OnClickTitleToggle(int type)
	{
		SortedDictionary<int, List<TDOptionData>> optionDataBySection = optionTdDict.get_Item(type);
		m_view.Value.SetType(type, optionDataBySection);
		curClassType = type;
		m_goDefaultBtn.Value = type != 7;
		m_goLanguageBtn.Value = false;
		m_tableView.verticalNormalizedPosition = 1f;
	}

	protected void OnClickDefault()
	{
		int classType = curClassType;
		bool isGamepad = InputManager.IsEnableGamePad;
		EventAdapter<ESetItemEvent>.GetInstance().DispatchEvent(ESetItemEvent.CloseDropDown);
		GameUtil.ShowCommonTip(new PageCommonTipParams
		{
			txtTitle = TDWordsTable.GetValue("notice_default_settings_title"),
			txtContent = TDWordsTable.GetValue("notice_default_settings_content"),
			confirmCallback = () =>
			{
				DealDefault(classType, isGamepad);
			}
		});
	}

	protected void DealDefault(int classType, bool isGamepad)
	{
		List<ISettingValueItem> list = new List<ISettingValueItem>();
		bool flag = false;
		bool flag2 = false;
		foreach (KeyValuePair<SettingType, SettingItemBase> item2 in GameSettingManager.Instance.AllSetting)
		{
			SettingItemBase value = item2.Value;
			if (value is ISettingValueItem item && value.Config.optionclassification1 == classType && !ModuleOptionView.ShouldHideSectionForControlScheme(classType, value.Config.optionclassification2, isGamepad))
			{
				list.Add(item);
			}
		}
		foreach (ISettingValueItem item3 in list)
		{
			if (item3 is ISettingItem settingItem)
			{
				if (SettingConst.ignoreDefault.Contains(settingItem.settingType) || settingItem.settingType == SettingType.Image || (classType == 3 && TDOptionDataTotalTable.Contains(settingItem.settingType)))
				{
					continue;
				}
				if (GameSettingManager.IsCameraReportSetting(settingItem.settingType))
				{
					flag = true;
				}
				if (GameSettingManager.IsImageReportSetting(settingItem.settingType))
				{
					flag2 = true;
				}
			}
			item3.RevertToDefault(isUI: true);
		}
		if (classType == 3)
		{
			GameSettingManager.GetSettingData<SettingItem_Image>(SettingType.Image).RevertToDefault(isUI: true);
			flag2 = true;
		}
		GameSettingManager.GetSettingData<SettingItem_AntiAliasing>(SettingType.AntiAliasing)?.RefreshValueWithEngine();
		GameSettingManager.ApplySetting(SettingType.AntiAliasing);
		GameSettingManager.GetSettingData<SettingItem_Frame>(SettingType.Frame)?.RefreshValueWithEngine();
		GameSettingManager.ApplySetting(SettingType.Frame);
		if (classType == 2)
		{
			InputManager.ResetBindingOverrides(isGamepad);
			if (isGamepad)
			{
				foreach (KeyValuePair<SettingType, SettingType> item4 in SettingKeyMap.GamepadKeyMap)
				{
					GameSettingManager.RefreshUI(item4.Key);
				}
				GameSettingManager.RefreshUI(SettingType.PadDisplay);
				GameSettingManager.RefreshUI(SettingType.PadSubmitCancelSwitch);
			}
			else
			{
				foreach (KeyValuePair<SettingType, SettingKeyInfo> item5 in SettingKeyMap.Map)
				{
					GameSettingManager.RefreshUI(item5.Key);
				}
			}
			GameSettingManager.keyDirty = true;
		}
		if (flag)
		{
			GameSettingManager.Instance.PointCameraDefaultLog();
		}
		if (flag2)
		{
			GameSettingManager.Instance.PointImageDefaultLog();
		}
		if (AzurWorld.Instance.inGame)
		{
			WorldAdapter.ShowFlyMsg(TDWordsTable.GetValue("notice_optionData_tips01"));
		}
	}

	protected void OnClickLanguage()
	{
		GameUtil.OpenPageLanguagePack(() =>
		{
			GameSettingManager.RefreshUI(SettingType.Language);
		});
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public void OnEsc()
	{
		if (m_keyMask.Value.isEnable())
		{
			m_keyMask.Value.FinishRebind();
		}
		else
		{
			UIManager.Close<PageOption>();
		}
	}

	public void OnHome()
	{
		if (m_keyMask.Value.isEnable())
		{
			m_keyMask.Value.FinishRebind();
		}
		else
		{
			UIManager.BackToRoot();
		}
	}

	private void CreateChangeKeySnapShot()
	{
		if (!AzurWorld.Instance.inGame)
		{
			return;
		}
		changeKeySnapShot.Clear();
		foreach (KeyValuePair<SettingType, SettingKeyInfo> item in SettingKeyMap.Map)
		{
			SettingType key = item.Key;
			TDOptionData data = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData((int)key);
			if (!(data == null) && TDOptionDataTable.isActive(data) != 0 && TDOptionDataTable.IsShow(data) != 0)
			{
				SettingKeyInfo value = item.Value;
				InputAction action = InputManager.GetAction(value.Action);
				if (action != null)
				{
					string keyEffectiveName = InputManager.GetKeyEffectiveName(action, value.Index);
					changeKeySnapShot.set_Item(key, keyEffectiveName);
				}
			}
		}
	}

	public void OnUpdate(float time)
	{
		if (!deviceLoadDirty)
		{
			return;
		}
		deviceLoadDirty = false;
		GameSettingManager.RefreshUI(SettingType.DeviceLoad);
		if (AzurWorld.Instance.inGame)
		{
			SettingItem_DeviceLoad settingData = GameSettingManager.GetSettingData<SettingItem_DeviceLoad>(SettingType.DeviceLoad);
			if (settingData != null && settingData.GetFillValue(out var _, out var _, out var _) > 0.9f)
			{
				AzurWorld.FlymsgManager.ShowNormalMsgByKey("notice_option_Load");
			}
		}
	}

	private void OnRefreshOption(ESettingEvent id, VarList args)
	{
		m_moduleCommonBottomTab.Value.SelectTabById(curClassType, notify: true, force: true);
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		m_goClose.Value = !InputManager.IsEnableGamePad;
		RefreshOnlyForPlayStation();
		if (InputManager.WasEnableGamePad == InputManager.IsEnableGamePad)
		{
			return;
		}
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			int num = curClassType;
			RefreshTabList();
			if (!InputManager.IsEnableGamePad && num != 2)
			{
				m_moduleCommonBottomTab.Value.SelectTabById(num, notify: true, force: true);
			}
			if (UIPageAreaStateMachine.instance.CurrentState is PageAreaState pageAreaState && pageAreaState.pageName == name && pageAreaState.areaName != "Default")
			{
				UIPageAreaStateMachine.instance.Pop();
			}
		}
		else if (curClassType == 1 || curClassType == 2)
		{
			m_moduleCommonBottomTab.Value.SelectTabById(curClassType, notify: true, force: true);
			navigationBinding.ResetCurrentArea();
		}
	}

	private void RefreshOnlyForPlayStation()
	{
		foreach (SettingType item in onlyForPlayStation)
		{
			GameSettingManager.RefreshUI(item);
		}
	}
}
