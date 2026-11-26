using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Pool;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellMusicGameSetting : UIModule
{
	protected const string SETTING_NAME = "settingName";

	protected const string TYPE1_SLIDER = "type1Slider";

	protected const string TYPE2_BTN_LEFT = "type2BtnLeft";

	protected const string TYPE2_BTN_RIGHT = "type2BtnRight";

	protected const string TYPE2_TEXT = "type2Text";

	protected const string TYPE3_BTN = "type3Btn";

	protected const string TYPE3_TEXT = "type3Text";

	protected const string TYPE1_ROOT = "type1Root";

	protected const string TYPE2_ROOT = "type2Root";

	protected const string TYPE3_ROOT = "type3Root";

	protected const string SLIERVALUE = "sliervalue";

	protected const string SLIDER_MIN = "sliderMin";

	protected const string SLIDER_MAX = "sliderMax";

	protected const string ADDITION_FILL = "additionFill";

	protected const string ADDITION_BACKGROUND = "additionBackground";

	protected const string ON_CLICK_CHANGE_SLIDER = "onClickChangeSlider";

	protected const string ON_SELECTED = "onSelected";

	protected const string ON_DESELECTED = "onDeselected";

	protected LTextMeshProUGUIBinderWrap<string> m_settingName;

	protected LSliderBinderWrap<UnityAction<float>> m_type1Slider;

	protected LButtonBinderWrap<UnityAction> m_type2BtnLeft;

	protected LButtonBinderWrap<UnityAction> m_type2BtnRight;

	protected LTextMeshProUGUIBinderWrap<string> m_type2Text;

	protected LButtonBinderWrap<UnityAction> m_type3Btn;

	protected LTextMeshProUGUIBinderWrap<string> m_type3Text;

	protected GameObjectBinderWrapBool m_type1Root;

	protected GameObjectBinderWrapBool m_type2Root;

	protected GameObjectBinderWrapBool m_type3Root;

	protected LSliderBinderWrapFloat m_sliervalue;

	protected LSliderBinderWrapFloat m_sliderMin;

	protected LSliderBinderWrapFloat m_sliderMax;

	protected GameObjectBinderWrapBool m_additionFill;

	protected GameObjectBinderWrapBool m_additionBackground;

	protected LSliderBinderWrap<UnityAction<float>> m_onClickChangeSlider;

	protected LSelectableBinderWrap<UnityAction> m_onSelected;

	protected LSelectableBinderWrap<UnityAction> m_onDeselected;

	protected const string TYPE3_SHORTCUT_ROOT = "type3ShortcutRoot";

	protected const string TYPE3_SHORTCUT_BTN = "type3ShortcutBtn";

	protected const string TYPE1_SHORTCUT_ROOT = "type1ShortcutRoot";

	protected const string TYPE1_SHORTCUT_DEC = "type1ShortcutDec";

	protected const string TYPE1_SHORTCUT_INC = "type1ShortcutInc";

	protected const string TYPE2_SHORTCUT_ROOT = "type2ShortcutRoot";

	protected const string TYPE2_SHORTCUT_DEC = "type2ShortcutDec";

	protected const string TYPE2_SHORTCUT_INC = "type2ShortcutInc";

	protected const string CELL_SELECTABLE_BG = "cellSelectableBg";

	protected const string TYPE1_SLIDER_COMP = "type1SliderComp";

	protected RectTransform m_type3ShortcutRoot;

	protected RectTransform m_type3ShortcutBtn;

	protected RectTransform m_type1ShortcutRoot;

	protected RectTransform m_type1ShortcutDec;

	protected RectTransform m_type1ShortcutInc;

	protected RectTransform m_type2ShortcutRoot;

	protected RectTransform m_type2ShortcutDec;

	protected RectTransform m_type2ShortcutInc;

	protected LSelectable m_cellSelectableBg;

	protected LSlider m_type1SliderComp;

	private const float CELL_MUSIC_GAME_SETTING_SLIDER_STEP_VALUE = 1f;

	private bool m_IsSelected;

	private int m_Type;

	private bool m_IsInited;

	private UnityAction<float> m_Type1OnChangeValue;

	private int m_Type2Index;

	private int m_Type2MaxIndex;

	private List<string> m_Type2Names;

	private Action<int> m_Type2IndexChange;

	public bool IsGamepadInputEnabled { get; set; }

	public bool IsSelected
	{
		get
		{
			return m_IsSelected;
		}
		set
		{
			m_IsSelected = value;
			if (m_IsSelected)
			{
				m_cellSelectableBg.Select();
				m_type1ShortcutRoot.gameObject.SetActive(m_Type == 1);
				m_type2ShortcutRoot.gameObject.SetActive(m_Type == 2);
				m_type3ShortcutRoot.gameObject.SetActive(m_Type == 3);
			}
			else
			{
				m_cellSelectableBg.Deselect();
				m_type1ShortcutRoot.gameObject.SetActive(value: false);
				m_type2ShortcutRoot.gameObject.SetActive(value: false);
				m_type3ShortcutRoot.gameObject.SetActive(value: false);
			}
		}
	}

	public override void BindComponent()
	{
		base.BindComponent();
		m_type3ShortcutRoot = bind.GetComponent<RectTransform>("type3ShortcutRoot");
		m_type3ShortcutBtn = bind.GetComponent<RectTransform>("type3ShortcutBtn");
		m_type1ShortcutRoot = bind.GetComponent<RectTransform>("type1ShortcutRoot");
		m_type1ShortcutDec = bind.GetComponent<RectTransform>("type1ShortcutDec");
		m_type1ShortcutInc = bind.GetComponent<RectTransform>("type1ShortcutInc");
		m_type2ShortcutRoot = bind.GetComponent<RectTransform>("type2ShortcutRoot");
		m_type2ShortcutDec = bind.GetComponent<RectTransform>("type2ShortcutDec");
		m_type2ShortcutInc = bind.GetComponent<RectTransform>("type2ShortcutInc");
		m_cellSelectableBg = bind.GetComponent<LSelectable>("cellSelectableBg");
		m_type1SliderComp = bind.GetComponent<LSlider>("type1SliderComp");
		m_settingName = new LTextMeshProUGUIBinderWrap<string>("settingName", bind);
		m_type1Slider = new LSliderBinderWrap<UnityAction<float>>("type1Slider", bind);
		m_type2BtnLeft = new LButtonBinderWrap<UnityAction>("type2BtnLeft", bind);
		m_type2BtnRight = new LButtonBinderWrap<UnityAction>("type2BtnRight", bind);
		m_type2Text = new LTextMeshProUGUIBinderWrap<string>("type2Text", bind);
		m_type3Btn = new LButtonBinderWrap<UnityAction>("type3Btn", bind);
		m_type3Text = new LTextMeshProUGUIBinderWrap<string>("type3Text", bind);
		m_type1Root = new GameObjectBinderWrapBool("type1Root", bind);
		m_type2Root = new GameObjectBinderWrapBool("type2Root", bind);
		m_type3Root = new GameObjectBinderWrapBool("type3Root", bind);
		m_sliervalue = new LSliderBinderWrapFloat("sliervalue", bind);
		m_sliderMin = new LSliderBinderWrapFloat("sliderMin", bind);
		m_sliderMax = new LSliderBinderWrapFloat("sliderMax", bind);
		m_additionFill = new GameObjectBinderWrapBool("additionFill", bind);
		m_additionBackground = new GameObjectBinderWrapBool("additionBackground", bind);
		m_onClickChangeSlider = new LSliderBinderWrap<UnityAction<float>>("onClickChangeSlider", bind);
		m_onSelected = new LSelectableBinderWrap<UnityAction>("onSelected", bind);
		m_onDeselected = new LSelectableBinderWrap<UnityAction>("onDeselected", bind);
	}

	public override void Created()
	{
	}

	public override void Destroy()
	{
		m_IsInited = false;
		if (m_Type2Names != null)
		{
			AzurCollectionPool<List<string>, string>.Release(m_Type2Names);
			m_Type2Names = null;
		}
		base.Destroy();
	}

	private void SetValidType(int type)
	{
		m_Type = type;
		m_type1Root.Value = type == 1;
		m_type2Root.Value = type == 2;
		m_type3Root.Value = type == 3;
	}

	public void InitType1(UnityAction<float> action, float initValue)
	{
		if (!m_IsInited)
		{
			m_Type1OnChangeValue = action;
			SetValidType(1);
			RefreshSliderView(initValue);
			m_type1Slider.Add = OnSliderValueChange;
			m_type1SliderComp.SetValueWithoutNotify(initValue);
			InitGamepad();
			m_IsInited = true;
		}
	}

	public void InitType2(int currentIndex, IReadOnlyList<string> names, Action<int> action)
	{
		if (!m_IsInited)
		{
			SetValidType(2);
			m_Type2Index = currentIndex;
			m_Type2Names = AzurCollectionPool<List<string>, string>.Get();
			m_Type2Names.AddRange(names);
			m_Type2MaxIndex = names.Count - 1;
			m_Type2IndexChange = action;
			m_type2BtnLeft.Add = Type2LeftButtonOnClick;
			m_type2BtnRight.Add = Type2RightButtonOnClick;
			m_Type2Index = Mathf.Clamp(m_Type2Index, 0, m_Type2MaxIndex);
			Type2OnIndexChange(needTriggerCb: false);
			InitGamepad();
			m_IsInited = true;
		}
	}

	private void Type2LeftButtonOnClick()
	{
		m_Type2Index--;
		m_Type2Index = Mathf.Clamp(m_Type2Index, 0, m_Type2MaxIndex);
		Type2OnIndexChange();
	}

	private void Type2RightButtonOnClick()
	{
		m_Type2Index++;
		m_Type2Index = Mathf.Clamp(m_Type2Index, 0, m_Type2MaxIndex);
		Type2OnIndexChange();
	}

	private void Type2OnIndexChange(bool needTriggerCb = true)
	{
		m_type2Text.Value = m_Type2Names.get_Item(m_Type2Index);
		if (needTriggerCb)
		{
			m_Type2IndexChange?.Invoke(m_Type2Index);
		}
	}

	public void InitType3(UnityAction action)
	{
		if (!m_IsInited)
		{
			SetValidType(3);
			m_type3Btn.Add = action;
			InitGamepad();
			m_IsInited = true;
		}
	}

	private void RefreshSliderView(float sliderValues)
	{
		if (sliderValues == m_type1SliderComp.minValue)
		{
			m_additionFill.Value = false;
			m_additionBackground.Value = true;
		}
		if (sliderValues == m_type1SliderComp.maxValue)
		{
			m_additionFill.Value = true;
			m_additionBackground.Value = false;
		}
		float num = sliderValues / m_type1SliderComp.maxValue;
		float num2 = 0.03f;
		float num3 = 0.96999997f;
		if (num > num2 && num < num3)
		{
			m_additionFill.Value = true;
			m_additionBackground.Value = true;
		}
		else if (num <= num2)
		{
			m_additionFill.Value = false;
		}
		else if (num >= num3)
		{
			m_additionBackground.Value = false;
		}
	}

	private void OnSliderValueChange(float value)
	{
		RefreshSliderView(value);
		m_Type1OnChangeValue?.Invoke(value);
	}

	private void InitGamepad()
	{
		m_cellSelectableBg.SetIndicatorType(ESelectableIndicatorType.BigCorner);
		m_cellSelectableBg.SetIndicatorScale(Vector3.one);
		m_cellSelectableBg.SetIndicatorOffset(Vector3.zero);
	}

	public void RegisterGamepadInput()
	{
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateLeft, OnGamepadNavigateLeftFine);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateRight, OnGamepadNavigateRightFine);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateLeft_Down, OnGamepadNavigateLeftHold);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateLeft_Up, OnGamepadNavigateLeftHold);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateRight_Down, OnGamepadNavigateRightHold);
		InputManager.AddKeyListener(EInputKeyType.EGamepadUI_NavigateRight_Up, OnGamepadNavigateRightHold);
	}

	public void UnregisterGamepadInput()
	{
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateLeft, OnGamepadNavigateLeftFine);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateRight, OnGamepadNavigateRightFine);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateLeft_Down, OnGamepadNavigateLeftHold);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateLeft_Up, OnGamepadNavigateLeftHold);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateRight_Down, OnGamepadNavigateRightHold);
		InputManager.RemoveKeyListener(EInputKeyType.EGamepadUI_NavigateRight_Up, OnGamepadNavigateRightHold);
	}

	private void OnGamepadNavigateLeftFine(bool isPress)
	{
		if (m_IsInited && m_IsSelected && IsGamepadInputEnabled && m_Type == 2)
		{
			Type2LeftButtonOnClick();
		}
	}

	private void OnGamepadNavigateRightFine(bool isPress)
	{
		if (m_IsInited && m_IsSelected && IsGamepadInputEnabled && m_Type == 2)
		{
			Type2RightButtonOnClick();
		}
	}

	private void OnGamepadNavigateLeftHold(bool isPress)
	{
		OnGamepadNavigateHold(-1f, isPress);
	}

	private void OnGamepadNavigateRightHold(bool isPress)
	{
		OnGamepadNavigateHold(1f, isPress);
	}

	private void OnGamepadNavigateHold(float delta, bool isPress)
	{
		if (m_IsInited && IsGamepadInputEnabled && m_Type == 1)
		{
			if (isPress && m_IsSelected)
			{
				m_type1SliderComp.SetAutoDeltaValue(delta, changeImmediate: false);
			}
			else
			{
				m_type1SliderComp.SetAutoDeltaValue(0f, changeImmediate: false);
			}
		}
	}
}
