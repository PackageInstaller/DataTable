using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UpgradeCountSliderCtrl : UIControllerBase
{
	public Action<int> ActionOnUpgradeCountChange;

	private int m_minAllowCount;

	[AutoBind("./TimesGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_upgradeCount;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addBtn;

	[AutoBind("./ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_minusBtn;

	[AutoBind("./BarGroupSlider", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_countSlider;

	[AutoBind("./ValueM", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_minCount;

	[AutoBind("./ValueL", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_maxCount;

	public int UpgradeCount => (int)m_countSlider.value;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_countSlider.wholeNumbers = true;
		m_countSlider.onValueChanged.AddListener(OnSliderValueChanged);
		UpdateSliderInfo(1, 10);
		m_addBtn.AddClickListener(() =>
		{
			m_countSlider.value++;
		});
		m_minusBtn.AddClickListener(() =>
		{
			if (m_countSlider.value - 1f >= (float)m_minAllowCount)
			{
				m_countSlider.value--;
			}
		});
	}

	public void UpdateSliderInfo(int p1, int p2, int p3 = 1)
	{
		m_minAllowCount = p3;
		m_countSlider.maxValue = p2;
		m_countSlider.minValue = (p3.Equals(p2) ? Math.Max(0, p3 - 1) : p3);
		m_countSlider.value = Math.Max(p1, m_minAllowCount);
		m_countSlider.interactable = !p3.Equals(p2);
		m_maxCount.SetTextSafely(p2.ToString("F0"));
		m_minCount.SetTextSafely(p3.ToString("F0"));
		m_upgradeCount.SetTextSafely(UpgradeCount.ToString());
	}

	private void OnSliderValueChanged(float p1)
	{
		m_upgradeCount.SetTextSafely(p1.ToString("F0"));
		if (ActionOnUpgradeCountChange != null)
		{
			ActionOnUpgradeCountChange((int)p1);
		}
	}
}
