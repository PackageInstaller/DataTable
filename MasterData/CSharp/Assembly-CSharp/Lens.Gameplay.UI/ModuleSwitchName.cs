using System;
using Azur.Gameplay.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleSwitchName : UIModule
{
	protected const string TYPE3_BTN1 = "type3Btn1";

	protected const string TYPE3_BTN2 = "type3Btn2";

	protected const string OFF = "off";

	protected const string ON = "on";

	protected const string ON_CLICK_TYPE3_BTN1 = "onClick_type3Btn1";

	protected const string ON_CLICK_TYPE3_BTN2 = "onClick_type3Btn2";

	protected GameObjectBinderWrapBool m_type3Btn1;

	protected GameObjectBinderWrapBool m_type3Btn2;

	protected LToggleBinderWrapBool m_off;

	protected LToggleBinderWrapBool m_on;

	protected LButtonBinderWrap<UnityAction> m_onClickType3Btn1;

	protected LButtonBinderWrap<UnityAction> m_onClickType3Btn2;

	protected const string ANIM_TOGGLE_ON = "anim_ToggleON";

	protected const string ANIM_TOGGLE_OFF = "anim_ToggleOFF";

	protected Animation m_animToggleOn;

	protected Animation m_animToggleOff;

	private bool m_isShowName;

	private const string SWITCH_NAME_KEY_PREFIX = "SWITCH_NAME";

	private string m_localKey;

	private Action<bool> m_onShowNameChanged;

	private TimerComponent m_timer;

	public bool IsShowName => m_isShowName;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animToggleOn = bind.GetComponent<Animation>("anim_ToggleON");
		m_animToggleOff = bind.GetComponent<Animation>("anim_ToggleOFF");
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
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public void InitData(string moduleName, Action<bool> onShowNameChanged)
	{
		m_localKey = "SWITCH_NAME" + moduleName;
		m_isShowName = GameUtil.GetLocalBoolValue(m_localKey);
		m_onShowNameChanged = onShowNameChanged;
		m_onShowNameChanged?.Invoke(m_isShowName);
		m_timer.AddTimerOnce(RefreshShow, 0.1f);
	}

	public void RefreshShow(float dt = 0f)
	{
		m_type3Btn1.Value = !m_isShowName;
		m_type3Btn2.Value = m_isShowName;
		m_off.Value = !m_isShowName;
		m_on.Value = m_isShowName;
	}

	private void OnClickOff()
	{
		if (!string.IsNullOrEmpty(m_localKey))
		{
			m_isShowName = false;
			GameUtil.SetLocalBoolValue(m_localKey, m_isShowName);
			m_onShowNameChanged?.Invoke(m_isShowName);
			RefreshShow();
		}
	}

	private void OnClickOn()
	{
		if (!string.IsNullOrEmpty(m_localKey))
		{
			m_isShowName = true;
			GameUtil.SetLocalBoolValue(m_localKey, m_isShowName);
			m_onShowNameChanged?.Invoke(m_isShowName);
			RefreshShow();
		}
	}

	public static bool NeedShowName(string moduleName)
	{
		return GameUtil.GetLocalBoolValue("SWITCH_NAME" + moduleName);
	}
}
