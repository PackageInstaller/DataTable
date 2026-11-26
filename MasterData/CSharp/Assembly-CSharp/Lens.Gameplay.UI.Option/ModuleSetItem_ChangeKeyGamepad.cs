using System;
using System.Collections;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.GameCoroutine;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_ChangeKeyGamepad : ModuleSetItemBase
{
	protected const string DROPDOWN_CANVAS_ORDER = "dropdownCanvasOrder";

	protected const string GRID_DROP_CANVAS_ORDER = "grid_dropCanvasOrder";

	protected const string DROPDOWN_TOGGLE = "dropdownToggle";

	protected const string DROPDOWN = "dropdown";

	protected const string CELL_CHOICE_ITEM_LIST = "cellChoiceItemList";

	protected const string DROPDOWN_VALUE_CHANGED = "dropdownValueChanged";

	protected CanvasBinderWrapInt m_dropdownCanvasOrder;

	protected CanvasBinderWrapInt m_gridDropCanvasOrder;

	protected LToggleBinderWrapBool m_dropdownToggle;

	protected GameObjectBinderWrapBool m_dropdown;

	protected LGridViewBinderModuleWrap<CellSetGamepadKeyItem> m_cellChoiceItemList;

	protected LToggleBinderWrap<UnityAction<bool>> m_dropdownValueChanged;

	protected const string NONE_RECT = "noneRect";

	protected const string CURRENT_ITEM_RECT = "currentItemRect";

	protected const string DROP_VIEW_PORT = "dropViewPort";

	protected const string DROP_RECT = "dropRect";

	protected const string GRID_DROP = "grid_drop";

	protected RectTransform m_noneRect;

	protected RectTransform m_currentItemRect;

	protected RectTransform m_dropViewPort;

	protected RectTransform m_dropRect;

	protected RectTransform m_gridDrop;

	private SettingItemOptionInt settingItemOption;

	private List<SettingUIOption> optionList = new List<SettingUIOption>();

	private CellSetGamepadKeyItem m_currentKeyItem;

	private bool m_isOnDropdownContent;

	private const string NAV_AREA_DROPDOWN = "Drop";

	private const string ACTION_SUBMIT = "UI/Submit";

	private const string ACTION_CANCEL = "UI/Cancel";

	private const string ACTION_COMMON_CONFIRM = "GamepadUI/Common_Confirm";

	private const string ACTION_COMMON_CANCEL = "GamepadUI/Common_Cancel";

	private const string TEXT_KEY_SUBMIT = "menu_common_ok";

	private const string TEXT_KEY_CANCEL = "menu_common_cancel";

	private const int OPTION_COUNT_SUBMIT_CANCEL = 2;

	private const int MAX_OPTION_COUNT = 7;

	private const int VERTICAL_SINGLE_SPACE = 60;

	private const int VERTICAL_OFFSET = 5;

	private static readonly List<InputAction> s_linkedActions = new List<InputAction>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_noneRect = bind.GetComponent<RectTransform>("noneRect");
		m_currentItemRect = bind.GetComponent<RectTransform>("currentItemRect");
		m_dropViewPort = bind.GetComponent<RectTransform>("dropViewPort");
		m_dropRect = bind.GetComponent<RectTransform>("dropRect");
		m_gridDrop = bind.GetComponent<RectTransform>("grid_drop");
		m_dropdownCanvasOrder = new CanvasBinderWrapInt("dropdownCanvasOrder", bind);
		m_gridDropCanvasOrder = new CanvasBinderWrapInt("grid_dropCanvasOrder", bind);
		m_dropdownToggle = new LToggleBinderWrapBool("dropdownToggle", bind);
		m_dropdown = new GameObjectBinderWrapBool("dropdown", bind);
		m_cellChoiceItemList = new LGridViewBinderModuleWrap<CellSetGamepadKeyItem>("cellChoiceItemList", bind, this);
		m_dropdownValueChanged = new LToggleBinderWrap<UnityAction<bool>>("dropdownValueChanged", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellChoiceItemList.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_cellChoiceItemList.SetOnAddAction(OnAdded);
		m_cellChoiceItemList.SetOnDeleteAction(OnDeleteded);
		m_currentKeyItem = AddModule<CellSetGamepadKeyItem, GameObject>(this, m_currentItemRect.gameObject);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_dropdownValueChanged.Add = OnDropdownStateChange;
	}

	public override void OnClose()
	{
		SetEscCheckEnable(isEnabled: false);
		ShowDropDown(isShow: false);
		EventAdapter<ESetItemEvent>.GetInstance().UnregisterEvent(ESetItemEvent.CloseDropDown, OnClickClose);
		EventAdapter<ESetItemEvent>.GetInstance().DispatchEvent(ESetItemEvent.CloseDropDown);
		m_dropdownValueChanged.Remove = OnDropdownStateChange;
	}

	private void OnDropdownStateChange(bool isOn)
	{
		AudioManager.Play("Play_SFX_System_UI_General_Drop_" + (isOn ? "Open" : "Close"));
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	public override void OnHide()
	{
		base.OnHide();
	}

	private void OnClickClose(ESetItemEvent e, VarList v)
	{
		SetEscCheckEnable(isEnabled: false, isDeferred: true);
		ShowDropDown(isShow: false);
		EventAdapter<ESetItemEvent>.GetInstance().UnregisterEvent(ESetItemEvent.CloseDropDown, OnClickClose);
	}

	private void OnClickDropDown()
	{
		EventAdapter<ESetItemEvent>.GetInstance().DispatchEvent(ESetItemEvent.OpenDropDown);
		EventAdapter<ESetItemEvent>.GetInstance().RegisterEvent(ESetItemEvent.CloseDropDown, OnClickClose);
		ShowDropDown(isShow: true);
		RefreshShow();
		m_isOnDropdownContent = true;
		UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_dropRect.gameObject, isActive: true);
		SetEscCheckEnable(isEnabled: true);
	}

	private void ShowDropDown(bool isShow)
	{
		bool flag = m_dropdownToggle.Value != isShow;
		m_dropdownToggle.Value = isShow;
		if (isShow)
		{
			m_currentItemRect.SetParent(m_dropRect);
		}
		else
		{
			m_currentItemRect.SetParent(m_noneRect);
		}
		if (flag && !isShow)
		{
			m_isOnDropdownContent = isShow;
			UIPageAreaStateMachine.instance.NotifyDropdownContentActive(m_dropRect.gameObject, isShow);
		}
	}

	private void OnClickCallback(int index)
	{
		SetEscCheckEnable(isEnabled: false);
		EventAdapter<ESetItemEvent>.GetInstance().DispatchEvent(ESetItemEvent.CloseDropDown);
		ShowDropDown(isShow: false);
		if (settingItem.settingType == SettingType.PadSubmitCancelSwitch)
		{
			ExchangeSubmitCancelByIndex(index);
		}
		else
		{
			ExchangeKeyByIndex(index);
		}
		RefreshShow();
	}

	public override void InitShow()
	{
		ShowDropDown(isShow: false);
		if (settingItem is SettingItemOptionInt settingItemOptionInt)
		{
			settingItemOption = settingItemOptionInt;
			m_dropdown.Value = true;
		}
		else
		{
			Debug.LogError($"数据类型错误{configId}");
		}
	}

	public override void RefreshShow()
	{
		if (settingItemOption != null)
		{
			optionList = settingItemOption.GetOptions();
			if (settingItem.settingType == SettingType.PadSubmitCancelSwitch)
			{
				HandleSubmitCancel();
			}
			else
			{
				HandleGameplayKey();
			}
			m_cellChoiceItemList.Count = optionList.Count;
			int num = Math.Min(optionList.Count, 7);
			if ((bool)m_dropRect)
			{
				m_dropRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, (num + 1) * 60 + 5);
			}
			if ((bool)m_dropViewPort)
			{
				m_dropViewPort.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num * 60 + 5);
			}
			if ((bool)m_gridDrop)
			{
				m_gridDrop.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num * 60 + 5);
			}
		}
	}

	private void HandleSubmitCancel()
	{
		var (text, text2, keyName, text3, text4, _) = GetSubmitCancelInfo();
		m_currentKeyItem.SetDoubleKeyImg(text, text2, keyName, text3);
		if (!string.IsNullOrEmpty(text))
		{
			int valueByUI = ((text == text4) ? 1 : 2);
			settingItemOption.SetValueByUI(valueByUI);
		}
	}

	private void ExchangeSubmitCancelByIndex(int newIndex)
	{
		if (newIndex >= 1 && newIndex <= 2 && newIndex != settingItemOption.GetValueOrTemp())
		{
			InputAction action = InputManager.GetAction("UI/Submit");
			InputAction action2 = InputManager.GetAction("UI/Cancel");
			InputAction action3 = InputManager.GetAction("GamepadUI/Common_Confirm");
			InputAction action4 = InputManager.GetAction("GamepadUI/Common_Cancel");
			if (action != null && action2 != null && action3 != null && action4 != null && settingItem is SettingItem_ChangeKeyGamepad settingItem_ChangeKeyGamepad)
			{
				action2.Disable();
				InputManager.ExchangeKeyForCurrentDevice(action, action2);
				InputManager.ExchangeKeyForCurrentDevice(action3, action4);
				settingItem_ChangeKeyGamepad.SetNewValue(newIndex);
				CoroutineManager.Start(ReEnableAction());
			}
		}
	}

	private IEnumerator ReEnableAction()
	{
		yield return null;
		InputManager.GetAction("UI/Cancel").Enable();
	}

	private (string, string, string, string, string, string) GetSubmitCancelInfo()
	{
		InputAction action = InputManager.GetAction("UI/Submit");
		InputAction action2 = InputManager.GetAction("UI/Cancel");
		if (action == null || action2 == null)
		{
			return (null, null, null, null, null, null);
		}
		List<InputBinding> bindingsForCurrentScheme = InputManager.GetBindingsForCurrentScheme(action);
		List<InputBinding> bindingsForCurrentScheme2 = InputManager.GetBindingsForCurrentScheme(action2);
		if (bindingsForCurrentScheme == null || bindingsForCurrentScheme.Count == 0 || bindingsForCurrentScheme2 == null || bindingsForCurrentScheme2.Count == 0)
		{
			return (null, null, null, null, null, null);
		}
		InputBinding.DisplayStringOptions displayStringOptions = InputBinding.DisplayStringOptions.DontIncludeInteractions;
		string item = bindingsForCurrentScheme.get_Item(0).ToDisplayString(displayStringOptions, Gamepad.current);
		string item2 = bindingsForCurrentScheme2.get_Item(0).ToDisplayString(displayStringOptions, Gamepad.current);
		displayStringOptions |= InputBinding.DisplayStringOptions.IgnoreBindingOverrides;
		string item3 = bindingsForCurrentScheme.get_Item(0).ToDisplayString(displayStringOptions, Gamepad.current);
		string item4 = bindingsForCurrentScheme2.get_Item(0).ToDisplayString(displayStringOptions, Gamepad.current);
		string text = GetText("menu_common_ok");
		string text2 = GetText("menu_common_cancel");
		return (item, text, item2, text2, item3, item4);
	}

	private void HandleGameplayKey()
	{
		InputAction actionByType = GetActionByType(settingItem.settingType);
		if (actionByType == null)
		{
			return;
		}
		List<InputBinding> bindingsForCurrentScheme = InputManager.GetBindingsForCurrentScheme(actionByType);
		if (bindingsForCurrentScheme == null || bindingsForCurrentScheme.Count == 0)
		{
			return;
		}
		string b = bindingsForCurrentScheme.get_Item(0).ToDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);
		string singleKeyImg = bindingsForCurrentScheme.get_Item(0).ToDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions, Gamepad.current);
		m_currentKeyItem.SetSingleKeyImg(singleKeyImg);
		int valueByUI = 0;
		for (int i = 0; i < optionList.Count; i++)
		{
			if (string.Equals(optionList.get_Item(i).name, b, StringComparison.OrdinalIgnoreCase))
			{
				valueByUI = optionList.get_Item(i).index;
			}
		}
		settingItemOption.SetValueByUI(valueByUI);
	}

	private void ExchangeKeyByIndex(int newIndex)
	{
		int num = optionList.FindIndex((SettingUIOption e) => e.index == newIndex);
		if (num < 0 || num >= optionList.Count)
		{
			return;
		}
		SettingType settingType = SettingType.None;
		InputAction inputAction = null;
		foreach (KeyValuePair<SettingType, SettingType> item in SettingKeyMap.GamepadKeyMap)
		{
			SettingType key = item.Key;
			if (settingItem.settingType == key)
			{
				continue;
			}
			InputAction actionByType = GetActionByType(key);
			if (actionByType == null)
			{
				continue;
			}
			List<InputBinding> bindingsForCurrentScheme = InputManager.GetBindingsForCurrentScheme(actionByType);
			if (bindingsForCurrentScheme != null && bindingsForCurrentScheme.Count != 0)
			{
				string text = bindingsForCurrentScheme.get_Item(0).ToDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions, Gamepad.current);
				if (InputManager.GamepadAssetsConfigInstance.KeyRedirect.TryGetValue(text, out var value))
				{
					text = value;
				}
				if (string.Equals(text, optionList.get_Item(num).name, StringComparison.OrdinalIgnoreCase))
				{
					settingType = key;
					inputAction = actionByType;
					break;
				}
			}
		}
		if (settingType != SettingType.None && settingItem is SettingItem_ChangeKeyGamepad settingItem_ChangeKeyGamepad)
		{
			InputAction actionByType2 = GetActionByType(settingItem_ChangeKeyGamepad.settingType);
			InputManager.ExchangeKeyForAllMaps(actionByType2, inputAction);
			HandleLinkedActions(settingItem_ChangeKeyGamepad.settingType, actionByType2);
			HandleLinkedActions(settingType, inputAction);
			settingItem_ChangeKeyGamepad.ExchangeValueWithType(settingType);
			GameSettingManager.RefreshUI(SettingType.PadDisplay);
		}
	}

	private void HandleLinkedActions(SettingType settingType, InputAction inputAction)
	{
		if (!SettingKeyMap.LinkedActionMap.TryGetValue(settingType, out var value))
		{
			return;
		}
		s_linkedActions.Clear();
		foreach (string item in value)
		{
			InputAction action = InputManager.GetAction(item);
			if (action != null)
			{
				s_linkedActions.Add(action);
			}
		}
		if (s_linkedActions.Count > 0)
		{
			List<InputBinding> bindingsForCurrentScheme = InputManager.GetBindingsForCurrentScheme(inputAction);
			if (bindingsForCurrentScheme != null && bindingsForCurrentScheme.Count > 0)
			{
				InputManager.ApplyBindingOverrideToActions(s_linkedActions, bindingsForCurrentScheme.get_Item(0).effectivePath);
			}
		}
	}

	private SettingType GetKeyboardSettingType(SettingType settingType)
	{
		if (SettingKeyMap.GamepadKeyMap.TryGetValue(settingType, out var value))
		{
			return value;
		}
		return SettingType.None;
	}

	private InputAction GetActionByType(SettingType settingType)
	{
		if (!SettingKeyMap.TryGet(GetKeyboardSettingType(settingType), out var info))
		{
			return null;
		}
		return InputManager.GetAction(info.Action);
	}

	private string GetText(string textKey)
	{
		TDWords data = TDWordsTable.GetData(textKey);
		if (!(data != null))
		{
			return textKey;
		}
		return data.words?.value;
	}

	private void OnAdded(GameObject go, int index, bool isAnim, CellSetGamepadKeyItem item)
	{
		if (index < 0 || index >= optionList.Count)
		{
			return;
		}
		int valueOrTemp = settingItemOption.GetValueOrTemp();
		bool flag = index == optionList.Count - 1;
		if (settingItem.settingType == SettingType.PadSubmitCancelSwitch)
		{
			if (index < 2)
			{
				item.InitData(optionList.get_Item(index), valueOrTemp, OnClickCallback, flag, setImg: false);
				(string, string, string, string, string, string) submitCancelInfo = GetSubmitCancelInfo();
				string item2 = submitCancelInfo.Item2;
				string item3 = submitCancelInfo.Item4;
				string item4 = submitCancelInfo.Item5;
				string item5 = submitCancelInfo.Item6;
				if (!flag)
				{
					item.SetDoubleKeyImg(item4, item2, item5, item3);
				}
				else
				{
					item.SetDoubleKeyImg(item5, item2, item4, item3);
				}
			}
		}
		else
		{
			item.InitData(optionList.get_Item(index), valueOrTemp, OnClickCallback, flag);
		}
	}

	private void OnDeleteded(GameObject go, int index, bool isAnim, CellSetGamepadKeyItem item)
	{
		item.ClearData(OnClickCallback);
	}

	public override bool IsGamepadSelectable()
	{
		return true;
	}

	public override void OnGamepadClick()
	{
		base.OnGamepadClick();
		OnClickDropDown();
	}

	public override void OnGamepadDeselected()
	{
		if (!m_isOnDropdownContent)
		{
			base.OnGamepadDeselected();
		}
	}

	private void SetEscCheckEnable(bool isEnabled, bool isDeferred = false)
	{
		if (!m_navigationBinding || m_navigationBinding.FindAreaByName("Drop") == null)
		{
			return;
		}
		if (WorldProxy.IsInitDone() && WorldProxy.GetInstance().AllModuleInited)
		{
			if (isEnabled)
			{
				m_navigationBinding.OnNavAreaChangeDelegate += OnNavAreaChange;
			}
			else
			{
				m_navigationBinding.OnNavAreaChangeDelegate -= OnNavAreaChange;
			}
			return;
		}
		string areaName = UIPageAreaStateMachine.BuildModuleRuntimeAreaName("ModuleSetItemBase", "Drop", isTempModuleArea: true);
		if (isEnabled)
		{
			UIPageAreaStateMachine.instance.AddKeyListener(GetParentPageName(), areaName, EInputKeyType.EBack, OnGamepadBack);
		}
		else if (isDeferred)
		{
			UIPageAreaStateMachine.instance.RemoveKeyListenerDeferred(GetParentPageName(), areaName, EInputKeyType.EBack, OnGamepadBack);
		}
		else
		{
			UIPageAreaStateMachine.instance.RemoveKeyListener(GetParentPageName(), areaName, EInputKeyType.EBack, OnGamepadBack);
		}
	}

	private void OnNavAreaChange(string newAreaName)
	{
		if (!string.Equals(newAreaName, "Drop", StringComparison.OrdinalIgnoreCase))
		{
			OnClickClose(ESetItemEvent.CloseDropDown, null);
		}
	}

	private void OnGamepadBack(bool isPress)
	{
		OnClickClose(ESetItemEvent.CloseDropDown, null);
	}
}
