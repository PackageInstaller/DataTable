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

	public void Init(FengShenTrainingPropertyType _1, int _1)
	{
		m_propertyType = _1;
		m_initialValue = _1;
		m_value = _1;
		m_valueText.SetTextSafely(m_value);
		m_stateCtrl.SetActiveSafely(_1: false);
		m_titleText.SetTextSafely(FengShenEventUtil.GetPropStringByPropType(_1));
	}

	public void UpdateItem(int _1, bool _1 = false)
	{
		if (!_1)
		{
			StopAllCoroutines();
			int initialValue = m_initialValue;
			m_valueText.SetTextSafely(initialValue);
			if (initialValue == _1)
			{
				m_stateCtrl.SetActiveSafely(_1: false);
			}
			else
			{
				m_stateCtrl.SetToUIStateExtra((_1 > m_initialValue) ? "Increase" : "Decrease", _1: false, m_value != _1);
				m_stateCtrl.SetActiveSafely(_1: true);
				int num = _1 - initialValue;
				m_changeValueText.SetTextSafely((num >= 0) ? $"+{num}" : num.ToString());
			}
			m_value = _1;
		}
		else
		{
			int initialValue2 = m_initialValue;
			m_valueText.SetTextSafely(initialValue2);
			PlayIncreaseEffect(_1, null);
		}
	}

	public void PlayIncreaseEffect(int _1, Action _1)
	{
		StopAllCoroutines();
		if (m_value == _1)
		{
			UpdateItem(_1);
			_1?.Invoke();
		}
		else
		{
			StartCoroutine(DoPlayIncreaseEffect(m_value, _1, _1));
		}
	}

	private IEnumerator DoPlayIncreaseEffect(int _1, int _1, Action _1)
	{
		float totalTime = 0.8f;
		float time = 0f;
		while (time <= totalTime)
		{
			time += Time.deltaTime;
			float num = Mathf.Clamp01(time / totalTime);
			int num2 = (int)Mathf.Lerp(_1 - m_initialValue, _1 - m_initialValue, num);
			m_changeValueText.SetTextSafely((num2 >= 0) ? $"+{num2}" : num2.ToString());
			m_stateCtrl.SetToUIStateExtra((num2 >= 0) ? "Increase" : "Decrease");
			m_stateCtrl.SetActiveSafely(num2 != 0);
			m_value = num2 + m_initialValue;
			yield return null;
		}
		UpdateItem(_1);
		_1?.Invoke();
	}
}
