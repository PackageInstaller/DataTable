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

	public void PlayNumberChgByTimes(int p1, int p2, int p3 = 2)
	{
		if (p1 != p2)
		{
			m_oldNum = p1;
			m_newNum = p2;
			m_speed = p3;
			text = p1.ToString();
			if (gameObject.activeInHierarchy)
			{
				StartCoroutine(Co_SetSpeedValue(p1, p2));
			}
			else
			{
				text = p2.ToString();
			}
		}
	}

	public void StopCoroutines()
	{
		StopAllCoroutines();
	}

	private IEnumerator Co_SetSpeedValue(float p1, float p2)
	{
		float changeValue = p2 - p1;
		float perChgValue = changeValue / ((float)m_speed / Time.deltaTime);
		if (changeValue > 0f)
		{
			while (changeValue > 0f)
			{
				changeValue -= perChgValue;
				float num = p1 + perChgValue;
				if (num >= p2)
				{
					text = Math.Ceiling(p2).ToString("0") ?? "";
					break;
				}
				if (Math.Abs((double)p1 - Math.Ceiling(num)) > 9.999999747378752E-05)
				{
					text = Math.Floor(num).ToString("0") ?? "";
				}
				p1 = num;
				yield return null;
			}
		}
		else
		{
			while (changeValue < 0f)
			{
				changeValue += perChgValue;
				float num2 = p1 + perChgValue;
				if (num2 <= p2)
				{
					text = Math.Ceiling(p2).ToString("0") ?? "";
					break;
				}
				if (Math.Abs((double)p1 - Math.Floor(num2)) > 9.999999747378752E-06)
				{
					text = num2.ToString("0");
				}
				p1 = num2;
				yield return null;
			}
		}
		text = p2.ToString();
		if (m_onFinished != null)
		{
			m_onFinished();
		}
	}
}
