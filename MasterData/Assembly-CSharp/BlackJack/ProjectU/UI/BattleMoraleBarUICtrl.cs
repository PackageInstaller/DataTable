using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleMoraleBarUICtrl : UIControllerBase
{
	private ConfigDataMoraleEffectInfo m_config;

	private bool m_hasInit;

	[AutoBind("./BarGroup/Bar1/Slider", AutoBindAttribute.InitState.NotInit, true)]
	private Slider m_slider;

	[AutoBind("./BarGroup/Bar1/ValueText", AutoBindAttribute.InitState.NotInit, true)]
	private Text m_valueText;

	[AutoBind("./BarGroup/Bar1/LineDummy/Dummy", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_minDummy;

	[AutoBind("./BarGroup/Bar1/LineDummy/Dummy (8)", AutoBindAttribute.InitState.NotInit, false)]
	private RectTransform m_MaxDummy;

	[AutoBind("./BarGroup/Bar1/LineDummy/Line", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_line;

	[AutoBind("./BarGroup/Bar1/Fire", AutoBindAttribute.InitState.NotInit, true)]
	private CommonUIStateController m_efxState;

	[AutoBind("./BarGroup/Bar1/Effect", AutoBindAttribute.InitState.NotInit, true)]
	private CommonUIStateController m_effectState;

	[AutoBind("./BarGroup/Bar1/MiddleImage", AutoBindAttribute.InitState.NotInit, true)]
	private RectTransform m_startPointTran;

	[AutoBind("./BarGroup/Bar1/LightPart", AutoBindAttribute.InitState.NotInit, true)]
	private RectTransform m_rightSliderTran;

	[AutoBind("./BarGroup/Bar1/LightPart/Slider", AutoBindAttribute.InitState.NotInit, true)]
	private Slider m_rightSlider;

	[AutoBind("./BarGroup/Bar1/LightPart/Slider/Fill Area/Fill", AutoBindAttribute.InitState.NotInit, true)]
	private Image m_rightFill;

	[AutoBind("./BarGroup/Bar1/LightPart/LineDummy/Line", AutoBindAttribute.InitState.NotInit, true)]
	private Transform m_rightLineParent;

	[AutoBind("./BarGroup/Bar1/LightPart/LineDummy/Line/Dummy", AutoBindAttribute.InitState.NotInit, true)]
	private RectTransform m_rightMinDummy;

	[AutoBind("./BarGroup/Bar1/LightPart/LineDummy/Line/Dummy6", AutoBindAttribute.InitState.NotInit, true)]
	private RectTransform m_rightMaxDummy;

	[AutoBind("./BarGroup/Bar1/DarkPart", AutoBindAttribute.InitState.NotInit, true)]
	private RectTransform m_leftSliderTran;

	[AutoBind("./BarGroup/Bar1/DarkPart/Slider", AutoBindAttribute.InitState.NotInit, true)]
	private Slider m_leftSlider;

	[AutoBind("./BarGroup/Bar1/DarkPart/Slider/Fill Area/Fill", AutoBindAttribute.InitState.NotInit, true)]
	private Image m_leftFill;

	[AutoBind("./BarGroup/Bar1/DarkPart/LineDummy/Line", AutoBindAttribute.InitState.NotInit, true)]
	private Transform m_leftLineParent;

	[AutoBind("./BarGroup/Bar1/DarkPart/LineDummy/Line/Dummy", AutoBindAttribute.InitState.NotInit, true)]
	private RectTransform m_leftMinDummy;

	[AutoBind("./BarGroup/Bar1/DarkPart/LineDummy/Line/Dummy6", AutoBindAttribute.InitState.NotInit, true)]
	private RectTransform m_leftMaxDummy;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_valueText == null)
		{
			m_valueText = gameObject.transform.Find("BarGroup/Bar1/MiddleImage/Text").GetComponent<Text>();
		}
		if (m_effectState == null && m_efxState == null)
		{
			m_effectState = gameObject.transform.Find("BarGroup/Bar1").GetComponent<CommonUIStateController>();
		}
	}

	public void InitInfo(ConfigDataMoraleEffectInfo _1)
	{
		m_config = _1;
		if (!m_hasInit)
		{
			m_hasInit = true;
			if (m_startPointTran != null)
			{
				InitInfoForDoubleSlide(_1);
				return;
			}
			RepeatedField<int> point = _1.Point;
			InitLine(point, m_MaxDummy, m_minDummy, m_line.transform.parent);
		}
	}

	public void RefreshInfo(int _1, int _1, int _1)
	{
		if (m_startPointTran != null)
		{
			RefreshInfo4DoubleSlide(_1, _1, _1);
			return;
		}
		string text = $"{_1}/{_1}";
		m_valueText.SetTextSafely(text);
		if (_1 > 0)
		{
			float val = (float)_1 * 1f / (float)_1;
			val = Math.Min(val, 1f);
			m_slider.value = val;
		}
		if (m_efxState != null)
		{
			m_efxState.SetToUIStateExtra((_1 >= _1) ? "Strong" : "Weak");
		}
		if (m_effectState != null)
		{
			string text2;
			if (_1 >= _1)
			{
				text2 = "LightStrong";
			}
			else
			{
				text2 = ((_1 <= 0) ? "DarkStrong" : "Blance");
			}
			m_effectState.SetToUIStateExtra(text2);
		}
	}

	private void InitInfoForDoubleSlide(ConfigDataMoraleEffectInfo _1)
	{
		RepeatedField<int> point = _1.Point;
		InitLine(point, m_leftMaxDummy, m_leftMinDummy, m_leftLineParent);
		point = _1.RightPoint;
		InitLine(point, m_rightMaxDummy, m_rightMinDummy, m_rightLineParent);
		float num = Mathf.Abs(m_MaxDummy.anchoredPosition.x - m_minDummy.anchoredPosition.x);
		float x = m_minDummy.anchoredPosition.x;
		float num2 = x + num * 0.5f - (x + num * (float)_1.StartPoint / 1000f);
		Vector2 anchoredPosition = m_startPointTran.anchoredPosition;
		anchoredPosition.x -= num2;
		m_startPointTran.anchoredPosition = anchoredPosition;
		Vector2 sizeDelta = m_leftSliderTran.sizeDelta;
		sizeDelta.x -= num2;
		m_leftSliderTran.sizeDelta = sizeDelta;
		sizeDelta = m_rightSliderTran.sizeDelta;
		sizeDelta.x += num2;
		m_rightSliderTran.sizeDelta = sizeDelta;
		m_rightSlider.value = 0f;
		m_leftSlider.value = 0f;
	}

	private void RefreshInfo4DoubleSlide(int _1, int _1, int _1)
	{
		m_valueText.SetTextSafely(_1);
		m_leftSlider.value = 0f;
		m_rightSlider.value = 0f;
		if (_1 > m_config.BasePoint)
		{
			float val = (float)(_1 - m_config.BasePoint) * 1f / (float)(_1 - m_config.BasePoint);
			val = Math.Min(val, 1f);
			m_rightSlider.value = val;
		}
		else
		{
			float val2 = (float)(m_config.BasePoint - _1) * 1f / (float)(m_config.BasePoint - _1);
			val2 = Math.Min(val2, 1f);
			m_leftSlider.value = val2;
		}
		RefreshEffectState(_1);
		RefreshSlideColor(_1);
	}

	private void RefreshSlideColor(int _1)
	{
		if (m_config == null || m_config.ShowInfo.IsNullOrEmpty())
		{
			return;
		}
		foreach (MoraleShowInfo item in m_config.ShowInfo)
		{
			if (_1 >= item.Min && _1 <= item.Max)
			{
				Color color = UIUtility.HexToColor(Convert.ToUInt32(item.Color, 16));
				m_rightFill.color = color;
				m_leftFill.color = color;
				break;
			}
		}
	}

	private void InitLine(List<int> _1, RectTransform _1, RectTransform _1, Transform _1)
	{
		float num = Mathf.Abs(_1.anchoredPosition.x - _1.anchoredPosition.x);
		float x = _1.anchoredPosition.x;
		foreach (int item in _1)
		{
			if (item != 0)
			{
				float num2 = (float)item * 1f / 1000f;
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_line, _1);
				Vector2 anchoredPosition = ((RectTransform)m_line.transform).anchoredPosition;
				if (_1.anchoredPosition.x < _1.anchoredPosition.x)
				{
					anchoredPosition.x = x - num * num2;
				}
				else
				{
					anchoredPosition.x = x + num * num2;
				}
				((RectTransform)gameObject.transform).anchoredPosition = anchoredPosition;
				gameObject.SetActiveSafely(_1: true);
			}
		}
	}

	private void RefreshEffectState(int _1)
	{
		if (m_effectState == null || m_config.State.IsNullOrEmpty())
		{
			return;
		}
		bool flag = false;
		foreach (MoraleShowInfo item in m_config.State)
		{
			if (_1 >= item.Min && _1 <= item.Max)
			{
				m_effectState.SetToUIStateExtra(item.Color, true);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			m_effectState.SetToUIStateExtra("Empty");
		}
	}
}
