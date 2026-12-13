using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ChangeNumberText : Text
{
	private int m_oldNum;

	private int m_newNum;

	private int m_speed;

	public Action m_onFinished;

	public void PlayNumberChgByTimes(int _1, int _1, int _1 = 2)
	{
		if (_1 != _1)
		{
			m_oldNum = _1;
			m_newNum = _1;
			m_speed = _1;
			text = _1.ToString();
			if (gameObject.activeInHierarchy)
			{
				StartCoroutine(Co_SetSpeedValue(_1, _1));
			}
			else
			{
				text = _1.ToString();
			}
		}
	}

	public void StopCoroutines()
	{
		StopAllCoroutines();
	}

	private IEnumerator Co_SetSpeedValue(float _1, float _1)
	{
		float changeValue = _1 - _1;
		float perChgValue = changeValue / ((float)m_speed / Time.deltaTime);
		if (changeValue > 0f)
		{
			while (changeValue > 0f)
			{
				changeValue -= perChgValue;
				float num = _1 + perChgValue;
				if (num >= _1)
				{
					text = Math.Ceiling(_1).ToString("0") ?? "";
					break;
				}
				if (Math.Abs((double)_1 - Math.Ceiling(num)) > 9.999999747378752E-05)
				{
					text = Math.Floor(num).ToString("0") ?? "";
				}
				_1 = num;
				yield return null;
			}
		}
		else
		{
			while (changeValue < 0f)
			{
				changeValue += perChgValue;
				float num2 = _1 + perChgValue;
				if (num2 <= _1)
				{
					text = Math.Ceiling(_1).ToString("0") ?? "";
					break;
				}
				if (Math.Abs((double)_1 - Math.Floor(num2)) > 9.999999747378752E-06)
				{
					text = num2.ToString("0");
				}
				_1 = num2;
				yield return null;
			}
		}
		text = _1.ToString();
		if (m_onFinished != null)
		{
			m_onFinished();
		}
	}
}
