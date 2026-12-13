using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CatBoxCountSlideUIController : UIControllerBase
{
	private int m_remainPrizeAmount;

	private int m_drawTimesPerCostItem;

	private int m_maxCountLimit;

	private int m_lastChooseCount;

	private Coroutine m_currentCoroutine;

	private BagItem m_costItem;

	[AutoBind("./FillGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Slider m_countSlider;

	[AutoBind("./MinusButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_minusBtn;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_addBtn;

	[AutoBind("./ItemGroup/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_itemImg;

	[AutoBind("./ItemGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_itemCount;

	[AutoBind("./FillGroup/Handle Slide Area/Handle/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_handleCount;

	public int SelectCount => (int)m_countSlider.value;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_countSlider.onValueChanged.AddListener(OnSliderValueChanged);
		SetButtonClickListener("m_addBtn", OnAddBtnClick);
		SetButtonLongPressStartListener("m_addBtn", OnAddBtnLongPressStart);
		SetButtonLongPressEndListener("m_addBtn", OnAddBtnLongPressEnd);
		SetButtonClickListener("m_minusBtn", OnMinusBtnClick);
		SetButtonLongPressStartListener("m_minusBtn", OnMinusBtnLongPressStart);
		SetButtonLongPressEndListener("m_minusBtn", OnMinusBtnLongPressEnd);
		m_handleCount.SetTextSafely(0);
		m_itemCount.SetTextSafely(0);
	}

	public void UpdateContent(BagItem _1, int _1, int _1)
	{
		m_costItem = _1;
		m_drawTimesPerCostItem = _1;
		m_remainPrizeAmount = _1;
		m_countSlider.wholeNumbers = true;
		m_maxCountLimit = Math.Min(_1.m_count * _1, _1);
		m_countSlider.minValue = Math.Min(m_drawTimesPerCostItem, m_maxCountLimit);
		m_countSlider.maxValue = Math.Max(m_countSlider.minValue, m_maxCountLimit);
		m_countSlider.value = Math.Min(m_maxCountLimit, Math.Max(m_drawTimesPerCostItem, m_lastChooseCount));
		m_itemImg.SetSpriteSafely(AssetUtility.GetSprite(_1.ItemConfig.ItemIcon));
	}

	private void OnSliderValueChanged(float _1)
	{
		m_countSlider.onValueChanged.RemoveListener(OnSliderValueChanged);
		int num = (int)_1;
		if (m_drawTimesPerCostItem <= 0)
		{
			num = 0;
		}
		else if (num % m_drawTimesPerCostItem != 0)
		{
			num -= num % m_drawTimesPerCostItem;
		}
		m_countSlider.value = num;
		m_lastChooseCount = (int)m_countSlider.value;
		m_handleCount.SetTextSafely((int)m_countSlider.value);
		if (m_drawTimesPerCostItem <= 0)
		{
			m_itemCount.SetTextSafely(0);
		}
		else
		{
			m_itemCount.SetTextSafely((int)m_countSlider.value / m_drawTimesPerCostItem);
		}
		m_countSlider.onValueChanged.AddListener(OnSliderValueChanged);
	}

	private void OnAddBtnClick(UIControllerBase _1)
	{
		int num = (int)m_countSlider.value + m_drawTimesPerCostItem;
		if (num > m_costItem.m_count * m_drawTimesPerCostItem)
		{
			TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_ItemNotEnough.GetString(), ConfigDataUtils._0024MGb(m_costItem.ItemConfig.ItemNameStrKey)));
		}
		else if (num - m_remainPrizeAmount >= m_drawTimesPerCostItem)
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_CatBoxReachMaxRemain);
		}
		else
		{
			m_countSlider.value = num;
		}
	}

	private void OnAddBtnLongPressStart(UIControllerBase _1)
	{
		m_currentCoroutine = StartCoroutine(CountChange(_1: true));
	}

	private void OnAddBtnLongPressEnd(UIControllerBase _1)
	{
		if (m_currentCoroutine != null)
		{
			StopCoroutine(m_currentCoroutine);
		}
	}

	private void OnMinusBtnClick(UIControllerBase _1)
	{
		m_countSlider.value -= m_drawTimesPerCostItem;
	}

	private void OnMinusBtnLongPressStart(UIControllerBase _1)
	{
		m_currentCoroutine = StartCoroutine(CountChange(_1: false));
	}

	private void OnMinusBtnLongPressEnd(UIControllerBase _1)
	{
		if (m_currentCoroutine != null)
		{
			StopCoroutine(m_currentCoroutine);
		}
	}

	private IEnumerator CountChange(bool _1)
	{
		while (m_countSlider.value < m_countSlider.maxValue)
		{
			if (_1)
			{
				OnAddBtnClick(this);
			}
			else
			{
				OnMinusBtnClick(this);
			}
			yield return new WaitForSeconds(0.02f);
		}
	}
}
