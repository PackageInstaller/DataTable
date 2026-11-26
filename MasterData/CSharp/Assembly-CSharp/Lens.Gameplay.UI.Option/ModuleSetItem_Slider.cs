using System;
using System.Collections.Generic;
using AK.Wwise;
using Azur.Gameplay.Table;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Setting;
using UnityEngine;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_Slider : ModuleSetItemBase
{
	private const string CLOSE_ICON = "closeIcon";

	private const string GO_TEXT = "goText";

	private const string ADDITION_FILL = "additionFill";

	private const string ADDITION_BACKGROUND = "additionBackground";

	private const string SLIDER_TEXT = "sliderText";

	private GameObjectBinderWrapBool m_closeIcon;

	private GameObjectBinderWrapBool m_goText;

	private GameObjectBinderWrapBool m_additionFill;

	private GameObjectBinderWrapBool m_additionBackground;

	private LTextMeshProUGUIBinderWrap<string> m_sliderText;

	private const string SLIDER = "Slider";

	private LSlider m_slider;

	private SettingItemSliderInt settingSliderItem;

	public override void BindComponent()
	{
		base.BindComponent();
		m_slider = bind.GetComponent<LSlider>("Slider");
		m_closeIcon = new GameObjectBinderWrapBool("closeIcon", bind);
		m_goText = new GameObjectBinderWrapBool("goText", bind);
		m_additionFill = new GameObjectBinderWrapBool("additionFill", bind);
		m_additionBackground = new GameObjectBinderWrapBool("additionBackground", bind);
		m_sliderText = new LTextMeshProUGUIBinderWrap<string>("sliderText", bind);
	}

	public override void Created()
	{
		InitGamepadSupport();
	}

	private void PlaySFXOnValueChanged(float _)
	{
		AudioManager.Play("Play_SFX_System_UI_General_Slide_L1");
	}

	public override void InitShow()
	{
		if (settingItem is SettingItemSliderInt settingItemSliderInt)
		{
			settingSliderItem = settingItemSliderInt;
		}
		else
		{
			Debug.LogError($"数据类型绑定错误{configId}");
		}
		List<int> optionPara = config.optionPara2;
		int num = optionPara.get_Item(0);
		int num2 = optionPara.get_Item(1);
		if (settingItem is SettingItem_MultiPlayerNum)
		{
			IReadOnlyList<int> readOnlyList = TDGameTable.QueryList(ConstType.MULTIMAINCITY_MAXSHOW_SETTING);
			num2 = ((!AppConfigManager.IsMobilePlatform) ? readOnlyList.get_Item(1) : readOnlyList.get_Item(0));
		}
		m_slider?.onValueChanged.RemoveAllListeners();
		m_slider.minValue = num;
		m_slider.maxValue = num2;
		m_slider?.onValueChanged.AddListener(OnValueChanged);
		m_slider?.onValueChanged.AddListener(PlaySFXOnValueChanged);
	}

	public override void RefreshShow()
	{
		if (settingSliderItem == null)
		{
			return;
		}
		int displayValue = settingSliderItem.GetDisplayValue();
		m_slider.SetValueWithoutNotify(displayValue);
		m_sliderText.Value = displayValue.ToString();
		RefreshAddition(displayValue);
		if (settingType == SettingType.Bgm || settingType == SettingType.Se || settingType == SettingType.Cv)
		{
			bool flag = GameSettingManager.GetSettingData<SettingItem_Mute>(SettingType.Mute).GetDisplayValue() || displayValue == 0;
			m_closeIcon.Value = flag;
			m_goText.Value = !flag;
			if (settingType == SettingType.Bgm)
			{
				m_slider.eventUpName = "Play_SFX_System_UI_Setting_Slide_BGM_Off";
				m_slider.eventDownName = "Play_SFX_System_UI_Setting_Slide_BGM_On";
			}
			else if (settingType == SettingType.Cv)
			{
				m_slider.eventUpName = "Play_SFX_System_UI_Setting_Slide_VO_Off";
				m_slider.eventDownName = "Play_SFX_System_UI_Setting_Slide_VO_On";
			}
			else if (settingType == SettingType.Se)
			{
				m_slider.eventUpName = "Play_SFX_System_UI_Setting_Slide_SFX_Off";
				m_slider.eventDownName = "Play_SFX_System_UI_Setting_Slide_SFX_On";
			}
		}
		else
		{
			m_closeIcon.Value = false;
			m_goText.Value = true;
			m_slider.eventUpName = string.Empty;
			m_slider.eventDownName = string.Empty;
		}
	}

	public void RefreshAddition(int curValue)
	{
		if (curValue == (int)m_slider.minValue)
		{
			m_additionFill.Value = false;
			m_additionBackground.Value = true;
			return;
		}
		if (curValue == (int)m_slider.maxValue)
		{
			m_additionFill.Value = true;
			m_additionBackground.Value = false;
			return;
		}
		float num = (float)curValue / m_slider.maxValue;
		float num2 = 0.04f;
		if (m_slider.minValue > 0f)
		{
			num2 = m_slider.minValue / m_slider.maxValue;
		}
		float num3 = 0.97f;
		if (num < num2)
		{
			m_additionFill.Value = false;
		}
		else if (num > num2 && num < num3)
		{
			m_additionFill.Value = true;
			m_additionBackground.Value = true;
		}
		else if (num >= num3)
		{
			m_additionBackground.Value = false;
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		settingSliderItem = null;
		m_slider?.onValueChanged.RemoveAllListeners();
	}

	public void OnValueChanged(float value)
	{
		int valueByUI = (int)Math.Round(value);
		settingSliderItem.SetValueByUI(valueByUI);
		RefreshShow();
	}

	public override bool IsGamepadSelectable()
	{
		return true;
	}

	public override void SetGamepadControlEnabled(bool isEnabled)
	{
		if (m_callbackAreaNames == null)
		{
			m_callbackAreaNames = new List<string>();
		}
		string parentPageName = GetParentPageName();
		if (isEnabled)
		{
			base.SetGamepadControlEnabled(isEnabled);
			List<string> list = UIPageAreaStateMachine.instance.FindPageAreaNamesByModule(parentPageName, "ModuleSetItemBase", "SetItemDefault");
			foreach (string item in list)
			{
				UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, item, EInputKeyType.EGamepadUI_NavigateLeft_Down, OnDecrease);
				UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, item, EInputKeyType.EGamepadUI_NavigateLeft_Up, OnDecrease);
				UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, item, EInputKeyType.EGamepadUI_NavigateRight_Down, OnIncrease);
				UIPageAreaStateMachine.instance.AddKeyListener(parentPageName, item, EInputKeyType.EGamepadUI_NavigateRight_Up, OnIncrease);
			}
			m_callbackAreaNames.Clear();
			m_callbackAreaNames.AddRange(list);
			return;
		}
		foreach (string callbackAreaName in m_callbackAreaNames)
		{
			UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, callbackAreaName, EInputKeyType.EGamepadUI_NavigateLeft_Down, OnDecrease);
			UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, callbackAreaName, EInputKeyType.EGamepadUI_NavigateLeft_Up, OnDecrease);
			UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, callbackAreaName, EInputKeyType.EGamepadUI_NavigateRight_Down, OnIncrease);
			UIPageAreaStateMachine.instance.RemoveKeyListener(parentPageName, callbackAreaName, EInputKeyType.EGamepadUI_NavigateRight_Up, OnIncrease);
		}
		m_callbackAreaNames.Clear();
		m_slider.SetAutoDeltaValue(0f);
		base.SetGamepadControlEnabled(isEnabled);
	}

	private void OnDecrease(bool isPress)
	{
		m_slider.SetAutoDeltaValue(isPress ? (-1f) : 0f);
	}

	private void OnIncrease(bool isPress)
	{
		m_slider.SetAutoDeltaValue(isPress ? 1f : 0f);
	}
}
