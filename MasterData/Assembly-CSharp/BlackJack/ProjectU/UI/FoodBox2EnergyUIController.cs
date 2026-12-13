using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FoodBox2EnergyUIController : UIControllerBase
{
	private float m_lastUpdateTime;

	[AutoBind("./Detail/UseGroup/ShiHeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_foodCountState;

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

	[AutoBind("./Detail/UseGroup/HuiFuText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nextRefreshTime;

	[AutoBind("./Detail/UseGroup/SurplusTitleText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_refreshTimeTip;

	[AutoBind("./Detail/DownGroup/SureButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/DownGroup/SureButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_confirmBtnState;

	public int SliderValue => (int)m_countSlider.value;

	public Action<int> ActionOnConfirm { get; set; }

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_countSlider.wholeNumbers = true;
		m_countSlider.onValueChanged.AddListener(OnSliderValueChange);
		m_minusBtn.AddClickListener(OnMinusBtnClick);
		m_addBtn.AddClickListener(OnAddBtnClick);
		m_maxBtn.AddClickListener(OnMaxBtnClick);
		m_confirmBtn.AddClickListener(OnConfirmBtnClick);
	}

	public void UpdateView(int _1 = 1)
	{
		int num = GameStaticVar.gamePlayer._0024AID();
		int num2 = GameStaticVar.gamePlayer._0024ziD();
		m_foodBoxValue.SetTextSafely($"{num2}/{num}");
		int num3 = GameStaticVar.gamePlayer._0024YiD();
		int num4 = GameStaticVar.gamePlayer._0024aID();
		m_energyValue.SetTextSafely($"{num3}/{num4}");
		m_countSlider.minValue = 1f;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BoxEnergySingleMoveMax);
		m_countSlider.maxValue = Math.Max(1, Mathf.Min(num2, configDataConfigableConstInt));
		m_minText.SetTextSafely(1);
		m_maxText.SetTextSafely(Math.Max(1, (int)m_countSlider.maxValue));
		m_countSlider.value = Math.Min(_1, m_countSlider.maxValue);
		m_exchangeValue.SetTextSafely((int)m_countSlider.value);
		string arg = UIUtility.TimeSpanToString(new TimeSpan(0, 0, ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EnergyBoxRegainTimeInterval)));
		m_refreshTimeTip.SetTextSafely(string.Format(StringTableId.StringTableId_FoodBoxEnergyRefreshTip.GetString().Replace("\\n", "\n"), arg, num));
		UpdateFlushTime();
	}

	private void UpdateFlushTime()
	{
		int num = GameStaticVar.gamePlayer._0024AID();
		int num2 = GameStaticVar.gamePlayer._0024ziD();
		if (GameStaticVar.gamePlayer._0024BID() && num2 < num)
		{
			DateTime dateTime = GameStaticVar.gamePlayer._0024NTd();
			DateTime dateTime2 = GameStaticVar.gamePlayer._0024bID().AddSeconds(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_EnergyBoxRegainTimeInterval));
			string text = ((dateTime2 > dateTime) ? UIUtility.TimeSpanToStringDay2(dateTime2 - dateTime) : "00:00:00");
			m_nextRefreshTime.SetTextSafely(StringTableId.StringTableId_NextFoodBoxRefreshTime.GetString() + " " + text);
			m_nextRefreshTime.SetActiveSafely(_1: true);
		}
		else
		{
			m_nextRefreshTime.SetActiveSafely(_1: false);
		}
		int num3 = (int)Math.Ceiling(5f * (float)num2 / (float)num);
		m_foodCountState.SetToUIStateExtra(num3.ToString());
		UpdateBtnState();
	}

	public void UpdateBtnState()
	{
		m_maxBtnState.SetToUIStateExtra((m_countSlider.value < m_countSlider.maxValue) ? "Normal" : "Grey");
		bool flag = (float)GameStaticVar.gamePlayer._0024ziD() >= m_countSlider.value && m_countSlider.value <= m_countSlider.maxValue;
		m_confirmBtnState.SetToUIStateExtra(flag ? "Normal" : "Grey");
	}

	private void OnConfirmBtnClick()
	{
		int num = (int)m_countSlider.value;
		if (num > 0)
		{
			ActionOnConfirm?.Invoke(num);
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_FoodBoxEnergyExchangeFailTip);
		}
	}

	private void OnSliderValueChange(float _1)
	{
		m_exchangeValue.SetTextSafely((int)_1);
		UpdateBtnState();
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

	private void Update()
	{
		if (Time.time - m_lastUpdateTime >= 1f)
		{
			UpdateFlushTime();
			m_lastUpdateTime = Time.time;
		}
	}
}
