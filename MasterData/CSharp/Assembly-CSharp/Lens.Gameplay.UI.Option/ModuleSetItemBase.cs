using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Gameplay.UI.Option;

public abstract class ModuleSetItemBase : UIModule
{
	public TDOptionData config;

	public int configId;

	public SettingType settingType;

	public SettingItemBase settingItem;

	public string redDotKey = "";

	protected UIInputActionBinding m_inputActionBinding;

	protected UINavigationBinding m_navigationBinding;

	protected List<string> m_callbackAreaNames;

	protected const string MODULE_NAME = "ModuleSetItemBase";

	protected const string INPUT_AREA_NAME = "SetItemDefault";

	private const string BOTTOM_GROUP_CHANGE_KEY_GAMEPAD = "ChangeKeyGamepad";

	private const string BOTTOM_GROUP_SELECT_BACK = "SelectBack";

	public override void Created()
	{
		InitGamepadSupport();
	}

	public override void OnHide()
	{
		base.OnHide();
		settingType = SettingType.None;
		settingItem = null;
		config = default;
		configId = 0;
		redDotKey = "";
	}

	public override void OnClose()
	{
		base.OnClose();
		settingType = SettingType.None;
		settingItem = null;
		config = default;
		configId = 0;
		redDotKey = "";
	}

	public SettingItemBase BindSettingData(int id, TDOptionData td, SettingItemBase item)
	{
		configId = id;
		config = td;
		SettingType settingType = (SettingType)configId;
		this.settingType = settingType;
		settingItem = item;
		GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
		CellSetItem cellSetItem = parent as CellSetItem;
		if (InputManager.IsEnableGamePad && (bool)gameObject && cellSetItem != null && gameObject.transform.IsChildOf(cellSetItem.gameObject.transform))
		{
			OnGamepadSelected();
		}
		return settingItem;
	}

	public virtual void OnShowRedDot()
	{
	}

	public virtual void OnHideRedDot()
	{
		redDotKey = "";
	}

	public abstract void InitShow();

	public abstract void RefreshShow();

	public override void Initialize(GameObject p1)
	{
		if (p1.TryGetComponent<UIInputActionBinding>(out var component))
		{
			component.enabled = false;
		}
		if (p1.TryGetComponent<UINavigationBinding>(out var component2))
		{
			component2.enabled = false;
		}
		RefreshRouletteEditHint(p1);
		base.Initialize(p1);
	}

	private void RefreshRouletteEditHint(GameObject moduleObject)
	{
		if (this is ModuleSetItem_GamepadDisplay || this is ModuleSetItem_ChangeKeyGamepad)
		{
			string groupName = (ControllerRouletteCommon.IsControllerRouletteEditable() ? "ChangeKeyGamepad" : "SelectBack");
			moduleObject.GetComponent<UIInputActionBinding>().SetBottomCutsGroupInitName(groupName, "Default", bDispatchEvent: true);
		}
	}

	public virtual void SetGamepadControlEnabled(bool isEnabled)
	{
		if ((bool)m_inputActionBinding)
		{
			m_inputActionBinding.enabled = isEnabled;
		}
		if ((bool)m_navigationBinding)
		{
			m_navigationBinding.enabled = isEnabled;
		}
	}

	public virtual bool IsGamepadSelectable()
	{
		return false;
	}

	public virtual bool IsSelectedEffectNeeded()
	{
		return true;
	}

	public virtual void OnGamepadClick()
	{
	}

	public virtual void OnGamepadSelected()
	{
		RefreshRouletteEditHint(gameObject);
		SetGamepadControlEnabled(isEnabled: true);
	}

	public virtual void OnGamepadDeselected()
	{
		SetGamepadControlEnabled(isEnabled: false);
	}

	protected void InitGamepadSupport()
	{
		m_inputActionBinding = bind.GetComponent<UIInputActionBinding>("UIInputActionBinding");
		m_navigationBinding = bind.GetComponent<UINavigationBinding>("UINavigationBinding");
		SetGamepadControlEnabled(isEnabled: false);
	}
}
