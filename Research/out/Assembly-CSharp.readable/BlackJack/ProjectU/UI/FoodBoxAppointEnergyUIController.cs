using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FoodBoxAppointEnergyUIController : UIControllerBase
{
	private int m_initCount = 1;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainState;

	[AutoBind("./Detail/UseGroup/ShiHeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_foodCountState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_bgCloseBtn;

	[AutoBind("./Detail/UseGroup/IconImage1", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_foodBoxIcon;

	[AutoBind("./Detail/UseGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_foodBoxValue;

	[AutoBind("./Detail/UseGroup/ValueText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValue;

	[AutoBind("./Detail/DownGroup/ContinuousSweepGroup/TimesGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_countSlider;

	[AutoBind("./Detail/DownGroup/ContinuousSweepGroup/TimesGroup/TitleGroup/NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_exchangeValue;

	[AutoBind("./Detail/DownGroup/ContinuousSweepGroup/TimesGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_minusBtn;

	[AutoBind("./Detail/DownGroup/ContinuousSweepGroup/TimesGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addBtn;

	[AutoBind("./Detail/DownGroup/ContinuousSweepGroup/TimesGroup/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_maxBtn;

	[AutoBind("./Detail/DownGroup/ContinuousSweepGroup/TimesGroup/MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_maxBtnState;

	[AutoBind("./Detail/DownGroup/ContinuousSweepGroup/TimesGroup/MinusText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_minText;

	[AutoBind("./Detail/DownGroup/ContinuousSweepGroup/TimesGroup/AddText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxText;

	[AutoBind("./Detail/UseGroup/SurplusTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyRefreshTip;

	[AutoBind("./Detail/DownGroup/SureButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/DownGroup/SureButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmBtnState;

	public Action<int> ActionOnConfirm { get; set; }

	public Action ActionOnClose { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_countSlider.wholeNumbers = true;
		m_countSlider.onValueChanged.AddListener(OnSliderValueChange);
		m_minusBtn.AddClickListener(OnMinusBtnClick);
		m_addBtn.AddClickListener(OnAddBtnClick);
		m_maxBtn.AddClickListener(OnMaxBtnClick);
		m_confirmBtn.AddClickListener(OnConfirmBtnClick);
		m_bgCloseBtn.AddClickListener(OnCloseBtnClick);
		m_countSlider.value = m_initCount;
	}

	public void UpdateView(bool p1 = false)
	{
		int num = GameStaticVar.gamePlayer._0024bJD();
		m_foodBoxValue.SetTextSafely(num);
		int num2 = GameStaticVar.gamePlayer._0024Dud();
		m_energyValue.SetTextSafely(num2);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_AppointEnergyBoxMax);
		m_countSlider.minValue = 1f;
		m_countSlider.maxValue = Mathf.Max(1, Math.Min(configDataConfigableConstInt - num2, num));
		m_minText.SetTextSafely(1);
		m_maxText.SetTextSafely(Math.Max(1, (int)m_countSlider.maxValue));
		m_countSlider.value = Math.Min(Math.Min(num, m_countSlider.value), m_countSlider.maxValue);
		m_exchangeValue.SetTextSafely((int)m_countSlider.value);
		string arg = UIUtility.TimeSpanToString(new TimeSpan(0, 0, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EnergyBoxRegainTimeInterval)));
		m_energyRefreshTip.SetTextSafely(string.Format(StringTableId.StringTableId_FoodBoxEnergyRefreshTip2.GetString().Replace("\\n", "\n"), arg));
		int num3 = (int)Math.Ceiling(5f * (float)num / (float)GameStaticVar.gamePlayer._0024CJD());
		m_foodCountState.SetToUIStateExtra(num3.ToString(), p2: true);
		UpdateBtnState();
		m_mainState.SetToUIStateExtra("Show", !p1);
	}

	public void Close(Action p1 = null)
	{
		m_mainState.SetToUIStateExtra("Close", p2: false, p3: true, (bool flag) =>
		{
			if (flag && p1 != null)
			{
				p1();
			}
		});
	}

	private void OnConfirmBtnClick()
	{
		int obj = (int)m_countSlider.value;
		ActionOnConfirm?.Invoke(obj);
	}

	private void OnSliderValueChange(float p1)
	{
		m_exchangeValue.SetTextSafely((int)p1);
		UpdateBtnState();
	}

	private void UpdateBtnState()
	{
		m_maxBtnState.SetToUIStateExtra((m_countSlider.value < m_countSlider.maxValue) ? "Normal" : "Grey");
		int num = GameStaticVar.gamePlayer._0024bJD();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_AppointEnergyBoxMax);
		bool flag = m_countSlider.value >= 1f && m_countSlider.value <= (float)num && m_countSlider.value <= (float)(configDataConfigableConstInt - GameStaticVar.gamePlayer._0024Dud());
		m_confirmBtnState.SetToUIStateExtra(flag ? "Normal" : "Grey");
	}

	private void OnMinusBtnClick()
	{
		if (m_countSlider.value > m_countSlider.minValue)
		{
			m_countSlider.value--;
		}
	}

	private void OnAddBtnClick()
	{
		if (m_countSlider.value < m_countSlider.maxValue)
		{
			m_countSlider.value++;
		}
	}

	private void OnMaxBtnClick()
	{
		m_countSlider.value = m_countSlider.maxValue;
	}

	private void OnCloseBtnClick()
	{
		ActionOnClose?.Invoke();
	}
}
