using Lens.Gameplay.Setting;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_Toggle : ModuleSetItemBase
{
	private const string TYPE3_BTN1 = "type3Btn1";

	private const string TYPE3_BTN2 = "type3Btn2";

	private const string OFF = "off";

	private const string ON = "on";

	private const string ON_CLICK_TYPE3_BTN1 = "onClick_type3Btn1";

	private const string ON_CLICK_TYPE3_BTN2 = "onClick_type3Btn2";

	private GameObjectBinderWrapBool m_type3Btn1;

	private GameObjectBinderWrapBool m_type3Btn2;

	private LToggleBinderWrapBool m_off;

	private LToggleBinderWrapBool m_on;

	private LButtonBinderWrap<UnityAction> m_onClickType3Btn1;

	private LButtonBinderWrap<UnityAction> m_onClickType3Btn2;

	private SettingItemBoolean settingItemBoolean;

	public override void BindComponent()
	{
		base.BindComponent();
		m_type3Btn1 = new GameObjectBinderWrapBool("type3Btn1", bind);
		m_type3Btn2 = new GameObjectBinderWrapBool("type3Btn2", bind);
		m_off = new LToggleBinderWrapBool("off", bind);
		m_on = new LToggleBinderWrapBool("on", bind);
		m_onClickType3Btn1 = new LButtonBinderWrap<UnityAction>("onClick_type3Btn1", bind);
		m_onClickType3Btn2 = new LButtonBinderWrap<UnityAction>("onClick_type3Btn2", bind);
	}

	public override void Created()
	{
		m_onClickType3Btn1.Add = OnClickOn;
		m_onClickType3Btn2.Add = OnClickOff;
		InitGamepadSupport();
	}

	public override void InitShow()
	{
		if (settingItem is SettingItemBoolean settingItemBoolean)
		{
			this.settingItemBoolean = settingItemBoolean;
		}
		else
		{
			Debug.LogError($"数据类型错误{configId}");
		}
	}

	public override void RefreshShow()
	{
		if (settingItemBoolean != null)
		{
			bool displayValue = settingItemBoolean.GetDisplayValue();
			m_type3Btn1.Value = !displayValue;
			m_type3Btn2.Value = displayValue;
			m_off.Value = !displayValue;
			m_on.Value = displayValue;
		}
	}

	private void OnClickOff()
	{
		settingItemBoolean.SetValueByUI(v: false);
		RefreshShow();
	}

	private void OnClickOn()
	{
		settingItemBoolean.SetValueByUI(v: true);
		RefreshShow();
	}

	public override bool IsGamepadSelectable()
	{
		return true;
	}

	public override void OnGamepadClick()
	{
		base.OnGamepadClick();
		if (settingItemBoolean.value)
		{
			OnClickOff();
		}
		else
		{
			OnClickOn();
		}
	}
}
