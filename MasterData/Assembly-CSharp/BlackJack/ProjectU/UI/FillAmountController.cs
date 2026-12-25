using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FillAmountController : MonoBehaviour
{
	public enum ECurveType
	{
		Linear,
		SinHalf,
		SinQuarter,
		CustomCurve
	}

	[SerializeField]
	private Image m_fillImage;

	[SerializeField]
	private Text m_deltaValueText;

	[SerializeField]
	private Text m_curValueText;

	[SerializeField]
	private Text m_maxValueText;

	[SerializeField]
	private Text m_idText;

	[SerializeField]
	private AnimationCurve m_customCurve;

	[SerializeField]
	private ECurveType m_curveType;

	[SerializeField]
	private bool m_autoPauseOnIdChanged;

	private int m_startValue;

	private int m_endValue;

	private int m_startId;

	private int m_endId;

	private bool m_isStart;

	private bool m_isEnd;

	private bool m_isPaused;

	private float m_curTime;

	private float m_totalTime;

	private int m_curValue;

	private int m_deltaValue;

	private int m_maxId;

	private int m_curId;

	private List<int> m_stepValueList = new List<int>();

	public Func<int, int> funcOnGetMaxValue;

	public Action<bool> actionOnIdChanged;

	public Action actionOnEnd;

	public float curProgress => m_curTime / m_totalTime;

	public bool isStart => m_isStart;

	public bool isEnd => m_isEnd;

	public int curId => m_curId;

	public bool needPlay => m_deltaValue > 0;

	public int maxValueInCurId => GetMaxValue(m_curId);

	public void Ready(int p1, int p2)
	{
		Ready(0, p1, 0, p2, 1);
	}

	public void Ready(int p1, int p2, int p3, int p4, int p5)
	{
		m_isEnd = false;
		m_startValue = p2;
		m_startId = p1;
		m_endValue = p4;
		m_endId = p3;
		m_maxId = p5;
		m_curId = m_startId;
		m_curValue = m_startValue;
		m_deltaValue = 0;
		m_curTime = 0f;
		m_stepValueList.Clear();
		m_stepValueList.Add(m_deltaValue);
		for (int i = m_startId; i <= m_endId; i++)
		{
			int maxValue = GetMaxValue(i);
			m_deltaValue += maxValue;
			m_stepValueList.Add(m_deltaValue);
		}
		m_deltaValue = m_deltaValue + m_endValue - m_startValue - GetMaxValue(m_endId);
		SetDeltaText(0);
		SetCurValueText(m_curValue);
		SetIdText(m_startId);
		if (m_stepValueList.Count > 1)
		{
			SetMaxValueText(m_stepValueList.get_Item(1) - m_stepValueList.get_Item(0));
		}
		else
		{
			SetMaxValueText(0);
		}
		int maxValue2 = GetMaxValue(m_startId);
		m_isStart = false;
		SetFillAmount((maxValue2 > 0) ? ((float)m_startValue / (float)GetMaxValue(m_startId)) : 1f);
	}

	public void Play(float p1)
	{
		m_totalTime = p1;
		m_isPaused = false;
		if (m_deltaValue > 0)
		{
			m_isStart = true;
			return;
		}
		m_isEnd = true;
		if (actionOnEnd != null)
		{
			actionOnEnd();
		}
	}

	public void ImmediateEnd()
	{
		m_curTime = m_totalTime;
		Update();
	}

	private void SetDeltaText(int p1)
	{
		if (m_deltaValueText != null)
		{
			m_deltaValueText.text = p1.ToString();
		}
	}

	private void SetCurValueText(int p1)
	{
		if (m_curValueText != null)
		{
			m_curValueText.text = p1.ToString();
		}
	}

	private void SetMaxValueText(int p1)
	{
		if (m_maxValueText != null)
		{
			m_maxValueText.text = p1.ToString();
		}
	}

	private void SetIdText(int p1)
	{
		if (m_idText != null)
		{
			m_idText.text = p1.ToString();
		}
	}

	private void SetFillAmount(float p1)
	{
		if (m_fillImage != null)
		{
			m_fillImage.fillAmount = p1;
		}
	}

	private int GetMaxValue(int p1)
	{
		if (funcOnGetMaxValue != null)
		{
			return funcOnGetMaxValue(p1);
		}
		return 0;
	}

	public void Resume()
	{
		m_isPaused = false;
	}

	private void Update()
	{
		if (!m_isStart || m_isPaused)
		{
			return;
		}
		float num = m_curTime + Time.deltaTime;
		bool flag = num >= m_totalTime;
		float p = Mathf.Clamp01(num / m_totalTime);
		float num2 = (float)m_deltaValue * GetValue(p);
		int num3 = (int)num2;
		m_curValue = m_startValue + num3;
		if (flag)
		{
			m_curValue = m_startValue + m_deltaValue;
		}
		SetDeltaText(num3);
		bool flag2 = true;
		if (m_stepValueList.Count > 1)
		{
			int num4 = m_stepValueList.get_Item(0);
			int num5 = m_stepValueList.get_Item(1);
			SetMaxValueText(num5 - num4);
			if (m_curValue >= num5 && m_curId < m_maxId && m_curId < m_endId)
			{
				m_curId++;
				SetIdText(m_curId);
				m_stepValueList.RemoveAt(0);
				SetFillAmount(1f);
				if ((m_curValue == num5) & flag)
				{
					flag2 = false;
				}
				if (m_autoPauseOnIdChanged)
				{
					m_isPaused = true;
					flag2 = false;
				}
				if (actionOnIdChanged != null)
				{
					actionOnIdChanged(m_curId >= m_maxId);
				}
			}
			else
			{
				float fillAmount = 0f;
				bool flag3 = (double)Mathf.Abs(num5 - num4) < 0.0001;
				if (m_curId == m_maxId)
				{
					SetCurValueText(num5);
					fillAmount = 1f;
				}
				else
				{
					float num6 = (float)m_startValue + num2 - (float)num4;
					SetCurValueText((int)num6);
					if (!flag3)
					{
						fillAmount = num6 / (float)(num5 - num4);
					}
				}
				SetFillAmount(fillAmount);
			}
		}
		if (!flag2)
		{
			return;
		}
		m_curTime = num;
		if (flag)
		{
			m_isEnd = true;
			m_isStart = false;
			if (actionOnEnd != null)
			{
				actionOnEnd();
			}
		}
	}

	private float GetValue(float p1)
	{
		return m_curveType switch
		{
			ECurveType.Linear => Linear(p1), 
			ECurveType.SinHalf => SinHalf(p1), 
			ECurveType.SinQuarter => SinQuarter(p1), 
			ECurveType.CustomCurve => CustomCurve(p1), 
			_ => 0f, 
		};
	}

	private float CustomCurve(float p1)
	{
		return m_customCurve.Evaluate(p1);
	}

	private float Linear(float p1)
	{
		return p1;
	}

	private float SinQuarter(float p1)
	{
		return Mathf.Sin(p1 * (float)Math.PI / 2f);
	}

	private float SinHalf(float p1)
	{
		return (0f - Mathf.Cos(p1 * (float)Math.PI)) / 2f + 0.5f;
	}
}
