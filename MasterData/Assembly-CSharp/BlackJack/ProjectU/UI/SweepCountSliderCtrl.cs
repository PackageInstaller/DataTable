using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class SweepCountSliderCtrl : UIControllerBase
{
	public Action<int> ActionOnSweepCountChange;

	private int m_minAllowCount;

	[AutoBind("./TimesGroup/TitleGroup/NumGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_sweepCount;

	[AutoBind("./TimesGroup/AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addSweepBtn;

	[AutoBind("./TimesGroup/MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_minusSweepBtn;

	[AutoBind("./TimesGroup/Slider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_sweepCountSlider;

	[AutoBind("./TimesGroup/MinusText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_minCount;

	[AutoBind("./TimesGroup/AddText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxCount;

	public int SweepCount => (int)m_sweepCountSlider.value;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_sweepCountSlider.wholeNumbers = true;
		m_sweepCountSlider.onValueChanged.AddListener(OnSliderValueChanged);
		UpdateSliderInfo(1, 10);
		m_addSweepBtn.AddClickListener(() =>
		{
			m_sweepCountSlider.value++;
		});
		m_minusSweepBtn.AddClickListener(() =>
		{
			if (m_sweepCountSlider.value - 1f >= (float)m_minAllowCount)
			{
				m_sweepCountSlider.value--;
			}
		});
	}

	public void UpdateSliderInfo(int _1, int _1, int _1 = 1)
	{
		m_minAllowCount = _1;
		m_sweepCountSlider.maxValue = _1;
		m_sweepCountSlider.minValue = (_1.Equals(_1) ? Math.Max(0, _1 - 1) : _1);
		m_sweepCountSlider.value = Math.Max(_1, m_minAllowCount);
		m_sweepCountSlider.interactable = !_1.Equals(_1);
		m_maxCount.SetTextSafely(_1.ToString("F0"));
		m_minCount.SetTextSafely(_1.ToString("F0"));
		m_sweepCount.SetTextSafely(SweepCount.ToString());
	}

	private void OnSliderValueChanged(float _1)
	{
		m_sweepCount.SetTextSafely(_1.ToString("F0"));
		if (ActionOnSweepCountChange != null)
		{
			ActionOnSweepCountChange((int)_1);
		}
	}
}
