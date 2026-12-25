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

	public void InitItem(int p1)
	{
		m_initialValue = p1;
		m_value = p1;
		m_valueText.SetTextSafely(m_value);
		m_moraleIncreaseValueImage.SetActiveSafely(p2: false);
		m_moraleDecreaseValueImage.SetActiveSafely(p2: false);
		m_moraleValueImage.fillAmount = (float)m_value * 1f / (float)m_maxValue;
	}

	public void UpdateItem(int p1, bool p2, GameObject p3, bool p4 = false)
	{
		if (!p4)
		{
			StopAllCoroutines();
			m_value = p1;
			m_moraleIncreaseValueImage.SetActiveSafely(p2: false);
			m_moraleDecreaseValueImage.SetActiveSafely(p2: false);
			int initialValue = m_initialValue;
			m_valueText.SetTextSafely(p1);
			if (p2)
			{
				if (initialValue == p1)
				{
					m_moraleValueImage.fillAmount = (float)initialValue * 1f / (float)m_maxValue;
				}
				else if (initialValue > p1)
				{
					m_moraleDecreaseValueImage.SetActiveSafely(p2: true);
					m_moraleDecreaseValueImage.fillAmount = (float)initialValue * 1f / (float)m_maxValue;
					m_moraleValueImage.fillAmount = (float)p1 * 1f / (float)m_maxValue;
				}
				else
				{
					m_moraleIncreaseValueImage.SetActiveSafely(p2: true);
					m_moraleIncreaseValueImage.fillAmount = (float)p1 * 1f / (float)m_maxValue;
					m_moraleValueImage.fillAmount = (float)initialValue * 1f / (float)m_maxValue;
				}
			}
			else
			{
				m_moraleValueImage.fillAmount = (float)m_value * 1f / (float)m_maxValue;
			}
			if (p3 != null)
			{
				p3.SetActiveSafely(FengShenEventUtil.GetMoraleMultiple(m_value) <= 0.5f);
			}
		}
		else
		{
			PlayChangeEffect(p1, p2, p3, null);
		}
	}

	public void PlayChangeEffect(int p1, bool p2, GameObject p3, Action p4)
	{
		StopAllCoroutines();
		if (m_value == p1)
		{
			UpdateItem(p1, p2, p3);
			p4?.Invoke();
		}
		else
		{
			StartCoroutine(DoPlayIncreaseEffect(m_value, p1, p2, p3, p4));
		}
	}

	private IEnumerator DoPlayIncreaseEffect(int p1, int p2, bool p3, GameObject p4, Action p5)
	{
		float totalTime = 0.8f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Clamp01(time / totalTime);
			float num2 = (int)Mathf.Lerp(p1, p2, num);
			m_valueText.SetTextSafely((int)num2);
			if (p3)
			{
				if ((int)num2 == m_initialValue)
				{
					m_moraleIncreaseValueImage.SetActiveSafely(p2: false);
					m_moraleDecreaseValueImage.SetActiveSafely(p2: false);
				}
				else if ((int)num2 > m_initialValue)
				{
					m_moraleIncreaseValueImage.SetActiveSafely(p2: true);
					m_moraleDecreaseValueImage.SetActiveSafely(p2: false);
					m_moraleIncreaseValueImage.fillAmount = num2 / (float)m_maxValue;
					m_moraleValueImage.fillAmount = (float)m_initialValue * 1f / (float)m_maxValue;
				}
				else
				{
					m_moraleIncreaseValueImage.SetActiveSafely(p2: false);
					m_moraleDecreaseValueImage.SetActiveSafely(p2: true);
					m_moraleValueImage.fillAmount = num2 / (float)m_maxValue;
					m_moraleDecreaseValueImage.fillAmount = (float)m_initialValue * 1f / (float)m_maxValue;
				}
			}
			else
			{
				m_moraleIncreaseValueImage.SetActiveSafely(p2: false);
				m_moraleDecreaseValueImage.SetActiveSafely(p2: false);
				m_moraleValueImage.fillAmount = num2 / (float)m_maxValue;
			}
			if (p4 != null)
			{
				p4.SetActiveSafely(FengShenEventUtil.GetMoraleMultiple((int)num2) <= 0.5f);
			}
			m_value = (int)num2;
			yield return null;
		}
		UpdateItem(p2, p3, p4);
		p5?.Invoke();
	}
}
