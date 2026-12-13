using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainMoraleItemUIController : UIControllerBase
{
	private int m_value;

	private int m_maxValue = 100;

	private int m_initialValue;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./NormalFillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moraleValueImage;

	[AutoBind("./IncreaseFillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moraleIncreaseValueImage;

	[AutoBind("./DecreaseFillImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_moraleDecreaseValueImage;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_maxValue = FengShenEventUtil.GetMaxMoraleValue();
	}

	public void InitItem(int _1)
	{
		m_initialValue = _1;
		m_value = _1;
		m_valueText.SetTextSafely(m_value);
		m_moraleIncreaseValueImage.SetActiveSafely(_1: false);
		m_moraleDecreaseValueImage.SetActiveSafely(_1: false);
		m_moraleValueImage.fillAmount = (float)m_value * 1f / (float)m_maxValue;
	}

	public void UpdateItem(int _1, bool _1, GameObject _1, bool _1 = false)
	{
		if (!_1)
		{
			StopAllCoroutines();
			m_value = _1;
			m_moraleIncreaseValueImage.SetActiveSafely(_1: false);
			m_moraleDecreaseValueImage.SetActiveSafely(_1: false);
			int initialValue = m_initialValue;
			m_valueText.SetTextSafely(_1);
			if (_1)
			{
				if (initialValue == _1)
				{
					m_moraleValueImage.fillAmount = (float)initialValue * 1f / (float)m_maxValue;
				}
				else if (initialValue > _1)
				{
					m_moraleDecreaseValueImage.SetActiveSafely(_1: true);
					m_moraleDecreaseValueImage.fillAmount = (float)initialValue * 1f / (float)m_maxValue;
					m_moraleValueImage.fillAmount = (float)_1 * 1f / (float)m_maxValue;
				}
				else
				{
					m_moraleIncreaseValueImage.SetActiveSafely(_1: true);
					m_moraleIncreaseValueImage.fillAmount = (float)_1 * 1f / (float)m_maxValue;
					m_moraleValueImage.fillAmount = (float)initialValue * 1f / (float)m_maxValue;
				}
			}
			else
			{
				m_moraleValueImage.fillAmount = (float)m_value * 1f / (float)m_maxValue;
			}
			if (_1 != null)
			{
				_1.SetActiveSafely(FengShenEventUtil.GetMoraleMultiple(m_value) <= 0.5f);
			}
		}
		else
		{
			PlayChangeEffect(_1, _1, _1, null);
		}
	}

	public void PlayChangeEffect(int _1, bool _1, GameObject _1, Action _1)
	{
		StopAllCoroutines();
		if (m_value == _1)
		{
			UpdateItem(_1, _1, _1);
			_1?.Invoke();
		}
		else
		{
			StartCoroutine(DoPlayIncreaseEffect(m_value, _1, _1, _1, _1));
		}
	}

	private IEnumerator DoPlayIncreaseEffect(int _1, int _1, bool _1, GameObject _1, Action _1)
	{
		float totalTime = 0.8f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Clamp01(time / totalTime);
			float num2 = (int)Mathf.Lerp(_1, _1, num);
			m_valueText.SetTextSafely((int)num2);
			if (_1)
			{
				if ((int)num2 == m_initialValue)
				{
					m_moraleIncreaseValueImage.SetActiveSafely(_1: false);
					m_moraleDecreaseValueImage.SetActiveSafely(_1: false);
				}
				else if ((int)num2 > m_initialValue)
				{
					m_moraleIncreaseValueImage.SetActiveSafely(_1: true);
					m_moraleDecreaseValueImage.SetActiveSafely(_1: false);
					m_moraleIncreaseValueImage.fillAmount = num2 / (float)m_maxValue;
					m_moraleValueImage.fillAmount = (float)m_initialValue * 1f / (float)m_maxValue;
				}
				else
				{
					m_moraleIncreaseValueImage.SetActiveSafely(_1: false);
					m_moraleDecreaseValueImage.SetActiveSafely(_1: true);
					m_moraleValueImage.fillAmount = num2 / (float)m_maxValue;
					m_moraleDecreaseValueImage.fillAmount = (float)m_initialValue * 1f / (float)m_maxValue;
				}
			}
			else
			{
				m_moraleIncreaseValueImage.SetActiveSafely(_1: false);
				m_moraleDecreaseValueImage.SetActiveSafely(_1: false);
				m_moraleValueImage.fillAmount = num2 / (float)m_maxValue;
			}
			if (_1 != null)
			{
				_1.SetActiveSafely(FengShenEventUtil.GetMoraleMultiple((int)num2) <= 0.5f);
			}
			m_value = (int)num2;
			yield return null;
		}
		UpdateItem(_1, _1, _1);
		_1?.Invoke();
	}
}
