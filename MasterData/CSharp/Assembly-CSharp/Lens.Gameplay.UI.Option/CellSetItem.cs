using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Lens.Gameplay.UI.Option;

public class CellSetItem : UIModule
{
	protected const string NAME = "name";

	protected const string ACTIVE_GAMEPAD_BUTTON = "active_gamepadButton";

	protected const string ON_CLICK_GAMEPAD_BUTTON = "onClick_gamepadButton";

	protected const string ON_SELECTED_GAMEPAD_BUTTON = "onSelected_gamepadButton";

	protected const string ON_DESELECTED_GAMEPAD_BUTTON = "onDeselected_gamepadButton";

	protected const string ACTIVE_GAMEPAD_SELECTED_IMG = "active_gamepadSelectedImg";

	protected LTextMeshProUGUIBinderWrap<string> m_name;

	protected GameObjectBinderWrapBool m_activeGamepadButton;

	protected LButtonBinderWrap<UnityAction> m_onClickGamepadButton;

	protected LButtonBinderWrap<UnityAction> m_onSelectedGamepadButton;

	protected LButtonBinderWrap<UnityAction> m_onDeselectedGamepadButton;

	protected GameObjectBinderWrapBool m_activeGamepadSelectedImg;

	protected const string CANVAS_GROUP = "canvasGroup";

	protected const string MODULE = "module";

	protected CanvasGroup m_canvasGroup;

	protected LDynamicModule m_module;

	private static Dictionary<SettingUIType, (string, string)> moduleAssetDict = new Dictionary<SettingUIType, (string, string)>
	{
		{
			SettingUIType.Text,
			("Text", "UI/Pages/Option/SettingModule/moduleSetItem_Txt")
		},
		{
			SettingUIType.Slider,
			("Slider", "UI/Pages/Option/SettingModule/moduleSetItem_Slider")
		},
		{
			SettingUIType.Toggle,
			("Toggle", "UI/Pages/Option/SettingModule/moduleSetItem_ToggleButton")
		},
		{
			SettingUIType.TextInput,
			("TextInput", "UI/Pages/Option/SettingModule/moduleSetItem_InputField")
		},
		{
			SettingUIType.Button,
			("Button", "UI/Pages/Option/SettingModule/moduleSetItem_Button")
		},
		{
			SettingUIType.MultiMenu,
			("MultiMenu", "UI/Pages/Option/SettingModule/moduleSetItem_MultiMenu")
		},
		{
			SettingUIType.ChangeKey,
			("ChangeKey", "UI/Pages/Option/SettingModule/moduleSetItem_ChangeKey")
		},
		{
			SettingUIType.DropMenu,
			("DropMenu", "UI/Pages/Option/SettingModule/moduleSetItem_DropDown")
		},
		{
			SettingUIType.ImageSet,
			("ImageSet", "UI/Pages/Option/SettingModule/moduleSetItem_ImageSet")
		},
		{
			SettingUIType.Fill,
			("Fill", "UI/Pages/Option/SettingModule/moduleSetItem_Fill")
		},
		{
			SettingUIType.ChangeKeyGamepad,
			("ChangeKeyGamepad", "UI/Pages/Option/SettingModule/moduleSetItem_ChangeKeyGamepad")
		},
		{
			SettingUIType.GamepadDisplay,
			("GamepadDisplay", "UI/Pages/Option/SettingModule/moduleSetItem_GamepadDisplay")
		}
	};

	private int configId;

	private TDOptionData config;

	public SettingItemBase settingItem;

	private LayoutElement m_layoutElement;

	private RectTransform m_visualContent;

	private LTableViewCell m_tableCell;

	private LScrollRect m_tableView;

	private const string VISUAL_CONTENT = "visualContent";

	public override void BindComponent()
	{
		base.BindComponent();
		m_canvasGroup = bind.GetComponent<CanvasGroup>("canvasGroup");
		m_module = bind.GetComponent<LDynamicModule>("module");
		m_name = new LTextMeshProUGUIBinderWrap<string>("name", bind);
		m_activeGamepadButton = new GameObjectBinderWrapBool("active_gamepadButton", bind);
		m_onClickGamepadButton = new LButtonBinderWrap<UnityAction>("onClick_gamepadButton", bind);
		m_onSelectedGamepadButton = new LButtonBinderWrap<UnityAction>("onSelected_gamepadButton", bind);
		m_onDeselectedGamepadButton = new LButtonBinderWrap<UnityAction>("onDeselected_gamepadButton", bind);
		m_activeGamepadSelectedImg = new GameObjectBinderWrapBool("active_gamepadSelectedImg", bind);
	}

	public override void Created()
	{
		RegisterDynamicModule();
		InitGamepadSupport();
	}

	public override void OnShow()
	{
		base.OnShow();
		ExternalManager.AddEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
	}

	public override void OnHide()
	{
		base.OnHide();
		ExternalManager.RemoveEvent(EExternalEventType.ControlSchemeChange, OnControlSchemeChange);
		ResetGamepadControl();
	}

	public override void OnClose()
	{
		base.OnClose();
		ClearBoundSettingItem();
	}

	public override void Destroy()
	{
		base.Destroy();
		RemoveCallback();
	}

	protected void RegisterDynamicModule()
	{
		foreach (KeyValuePair<SettingUIType, (string, string)> item3 in moduleAssetDict)
		{
			string item = item3.Value.Item1;
			string item2 = item3.Value.Item2;
			m_module.AddToggleModuleDef(item, item2);
		}
	}

	public void InitConfigId(int configId, LTableViewCell tableCell, LScrollRect tableView)
	{
		ResetGamepadControl();
		ClearBoundSettingItem();
		m_tableCell = tableCell;
		m_tableView = tableView;
		this.configId = configId;
		config = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData(configId);
		m_name.Value = config.optionName.value;
		int optionType = config.optionType;
		if (!Enum.IsDefined(typeof(SettingUIType), optionType))
		{
			MJLog.LogError("optiondata表缺少对应optionType枚举 id：[{0}]  type：[{1}]", configId, optionType, ELogModule.Lua);
		}
		LoadUIModule();
	}

	public void SetLayoutHeight(float layoutHeight, float contentHeight)
	{
		if ((object)m_layoutElement == null)
		{
			m_layoutElement = gameObject.GetComponent<LayoutElement>();
		}
		m_layoutElement.preferredHeight = layoutHeight;
		if ((object)m_visualContent == null)
		{
			m_visualContent = gameObject.transform.Find("visualContent") as RectTransform;
		}
		if (m_visualContent != null)
		{
			m_visualContent.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, contentHeight);
		}
	}

	public void PrepareForReuse()
	{
		ResetGamepadControl();
		ClearBoundSettingItem();
	}

	protected void LoadUIModule()
	{
		SettingUIType optionType = (SettingUIType)config.optionType;
		moduleAssetDict.TryGetValue(optionType, out var value);
		var (key, _) = value;
		switch (optionType)
		{
		case SettingUIType.Text:
			m_module.SetCurrentModuleByKey<ModuleSetItem_Txt>(this, key);
			break;
		case SettingUIType.Slider:
			m_module.SetCurrentModuleByKey<ModuleSetItem_Slider>(this, key);
			break;
		case SettingUIType.Toggle:
			m_module.SetCurrentModuleByKey<ModuleSetItem_Toggle>(this, key);
			break;
		case SettingUIType.TextInput:
			m_module.SetCurrentModuleByKey<ModuleSetItem_InputField>(this, key);
			break;
		case SettingUIType.Button:
			m_module.SetCurrentModuleByKey<ModuleSetItem_Button>(this, key);
			break;
		case SettingUIType.MultiMenu:
			m_module.SetCurrentModuleByKey<ModuleSetItem_MultiMenu>(this, key);
			break;
		case SettingUIType.ChangeKey:
			m_module.SetCurrentModuleByKey<ModuleSetItem_ChangeKey>(this, key);
			break;
		case SettingUIType.DropMenu:
			m_module.SetCurrentModuleByKey<ModuleSetItem_DropDown>(this, key);
			break;
		case SettingUIType.ImageSet:
			m_module.SetCurrentModuleByKey<ModuleSetItem_ImageSet>(this, key);
			break;
		case SettingUIType.Fill:
			m_module.SetCurrentModuleByKey<ModuleSetItem_Fill>(this, key);
			break;
		case SettingUIType.ChangeKeyGamepad:
			m_module.SetCurrentModuleByKey<ModuleSetItem_ChangeKeyGamepad>(this, key);
			break;
		case SettingUIType.GamepadDisplay:
			m_module.SetCurrentModuleByKey<ModuleSetItem_GamepadDisplay>(this, key);
			break;
		}
		if (m_module.GetCurrentUIModule() is ModuleSetItemBase moduleSetItemBase)
		{
			SettingItemBase settingItemBase = BindSettingData(configId);
			moduleSetItemBase.OnHideRedDot();
			moduleSetItemBase.BindSettingData(configId, config, settingItemBase);
			moduleSetItemBase.InitShow();
			if (settingItemBase != null)
			{
				RefreshUI();
				OnControlSchemeChange(null);
			}
		}
	}

	public SettingItemBase BindSettingData(int id)
	{
		configId = id;
		if (config == default(TDOptionData))
		{
			MJLog.LogError("[Option]BindSettingData Failed [{0}]", configId, ELogModule.Lua);
			return null;
		}
		if (!Enum.IsDefined(typeof(SettingType), configId))
		{
			MJLog.LogError("缺少对应SettingType枚举{0}]", configId, ELogModule.Lua);
			return null;
		}
		SettingType type = (SettingType)configId;
		ClearBoundSettingItem();
		settingItem = GameSettingManager.GetSettingData(type);
		if (settingItem != null)
		{
			settingItem.RefreshUIHandler.AddListener(RefreshUI);
		}
		return settingItem;
	}

	private void ClearBoundSettingItem()
	{
		if (settingItem != null)
		{
			settingItem.RefreshUIHandler.RemoveListener(RefreshUI);
			settingItem = null;
		}
	}

	private void RefreshUI()
	{
		SettingItemBase settingItemBase = settingItem;
		if (settingItemBase != null)
		{
			RefreshUI(settingItemBase, settingItemBase.GetCanShow());
		}
	}

	private void RefreshUI(SettingItemBase boundSettingItem, bool canShow)
	{
		bool flag = RuntimeConfigurationManager.IsRuntimePolicyActive() && GameSettingManager.IsSettingHiddenByPolicy(boundSettingItem.settingType);
		bool flag2 = canShow && !flag;
		bool flag3 = boundSettingItem.GetIsBlock() || (RuntimeConfigurationManager.IsRuntimePolicyActive() && GameSettingManager.IsSettingLocked(boundSettingItem.settingType));
		m_canvasGroup.alpha = (flag3 ? 0.5f : 1f);
		m_canvasGroup.interactable = !flag3;
		if (m_module.GetCurrentUIModule() is ModuleSetItemBase moduleSetItemBase)
		{
			moduleSetItemBase.RefreshShow();
			if (flag2 && boundSettingItem.GetHasRedDot())
			{
				moduleSetItemBase.OnShowRedDot();
			}
		}
	}

	private void InitGamepadSupport()
	{
		m_onClickGamepadButton.Add = OnClick;
		m_onSelectedGamepadButton.Add = OnSelected;
		m_onDeselectedGamepadButton.Add = OnDeselected;
		if (m_onSelectedGamepadButton.bindData.obj is LButton lButton)
		{
			lButton.OnFindSelectable += OnGamepadFindSelectable;
		}
		m_activeGamepadButton.Value = false;
		m_activeGamepadSelectedImg.Value = false;
	}

	private void RemoveCallback()
	{
		m_onClickGamepadButton.Remove = OnClick;
		m_onSelectedGamepadButton.Remove = OnSelected;
		m_onDeselectedGamepadButton.Remove = OnDeselected;
		if (m_onSelectedGamepadButton.bindData.obj is LButton lButton)
		{
			lButton.OnFindSelectable -= OnGamepadFindSelectable;
		}
	}

	private void OnGamepadFindSelectable(MoveDirection direction, Selectable selectable)
	{
		if (direction == MoveDirection.Up && !(selectable != null) && config.optionType == 12 && !(m_tableCell == null) && m_tableCell.id >= 0 && !(m_tableView == null) && !(m_tableView.viewport == null) && m_tableView.isActiveAndEnabled && (m_tableCell.rectTransform.GetVisibleInViewport(m_tableView.viewport) & RectVisibleEdges.Top) != RectVisibleEdges.Top)
		{
			m_tableView.ScrollToCell(m_tableCell.id, 3000f, LScrollRect.SnapAlign.Start);
		}
	}

	private void ResetGamepadControl()
	{
		m_activeGamepadButton.Value = false;
		m_activeGamepadSelectedImg.Value = false;
		if (!string.IsNullOrEmpty(m_module.currentModuleName) && m_module.GetCurrentUIModule() is ModuleSetItemBase moduleSetItemBase)
		{
			moduleSetItemBase.SetGamepadControlEnabled(isEnabled: false);
		}
	}

	private void OnControlSchemeChange(BaseEventArgs param)
	{
		bool flag = InputManager.IsEnableGamePad && (bool)m_module && m_module.Modules.Count > 0;
		if (flag)
		{
			flag = m_module.GetCurrentUIModule() is ModuleSetItemBase moduleSetItemBase && (flag & moduleSetItemBase.IsGamepadSelectable());
		}
		if (!flag && (bool)m_module && !string.IsNullOrEmpty(m_module.currentModuleName))
		{
			if (m_module.GetCurrentUIModule() is ModuleSetItemBase moduleSetItemBase2)
			{
				moduleSetItemBase2.OnGamepadDeselected();
			}
			m_activeGamepadSelectedImg.Value = false;
		}
		m_activeGamepadButton.Value = flag;
	}

	private void OnClick()
	{
		if (m_module.GetCurrentUIModule() is ModuleSetItemBase moduleSetItemBase)
		{
			moduleSetItemBase.OnGamepadClick();
		}
	}

	private void OnSelected()
	{
		if (m_module.GetCurrentUIModule() is ModuleSetItemBase moduleSetItemBase)
		{
			moduleSetItemBase.OnGamepadSelected();
			m_activeGamepadSelectedImg.Value = moduleSetItemBase.IsSelectedEffectNeeded();
		}
	}

	private void OnDeselected()
	{
		if (m_module.GetCurrentUIModule() is ModuleSetItemBase moduleSetItemBase)
		{
			moduleSetItemBase.OnGamepadDeselected();
			m_activeGamepadSelectedImg.Value = false;
		}
	}
}
