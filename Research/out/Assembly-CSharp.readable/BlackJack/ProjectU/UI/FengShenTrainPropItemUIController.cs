using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FengShenTrainPropItemUIController : UIControllerBase
{
	private FengShenTrainingPropertyType m_propertyType;

	private int m_value;

	private int m_initialValue;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./NumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./IncreaseGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./IncreaseGroup/IncreaseNumText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_changeValueText;

	public FengShenTrainingPropertyType PropertyType => m_propertyType;

	public void Init(FengShenTrainingPropertyType p1, int p2)
	{
		m_propertyType = p1;
		m_initialValue = p2;
		m_value = p2;
		m_valueText.SetTextSafely(m_value);
		m_stateCtrl.SetActiveSafely(p2: false);
		m_titleText.SetTextSafely(FengShenEventUtil.GetPropStringByPropType(p1));
	}

	public void UpdateItem(int p1, bool p2 = false)
	{
		if (!p2)
		{
			StopAllCoroutines();
			int initialValue = m_initialValue;
			m_valueText.SetTextSafely(initialValue);
			if (initialValue == p1)
			{
				m_stateCtrl.SetActiveSafely(p2: false);
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra((p1 > m_initialValue) ? "Increase" : "Decrease", p2: false, m_value != p1);
				m_stateCtrl.SetActiveSafely(p2: true);
				int num = p1 - initialValue;
				m_changeValueText.SetTextSafely((num >= 0) ? $"+{num}" : num.ToString());
			}
			m_value = p1;
		}
		else
		{
			int initialValue2 = m_initialValue;
			m_valueText.SetTextSafely(initialValue2);
			PlayIncreaseEffect(p1, null);
		}
	}

	public void PlayIncreaseEffect(int p1, Action p2)
	{
		StopAllCoroutines();
		if (m_value == p1)
		{
			UpdateItem(p1);
			p2?.Invoke();
		}
		else
		{
			StartCoroutine(DoPlayIncreaseEffect(m_value, p1, p2));
		}
	}

	private IEnumerator DoPlayIncreaseEffect(int p1, int p2, Action p3)
	{
		float totalTime = 0.8f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Clamp01(time / totalTime);
			int num2 = (int)Mathf.Lerp(p1 - m_initialValue, p2 - m_initialValue, num);
			m_changeValueText.SetTextSafely((num2 >= 0) ? $"+{num2}" : num2.ToString());
			m_stateCtrl.SetToUIStateExtra((num2 >= 0) ? "Increase" : "Decrease");
			m_stateCtrl.SetActiveSafely(num2 != 0);
			m_value = num2 + m_initialValue;
			yield return null;
		}
		UpdateItem(p2);
		p3?.Invoke();
	}
}
