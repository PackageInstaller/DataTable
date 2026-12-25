using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class FillAmountTicker
{
	public enum ECurveType
	{
		Linear,
		SinHalf,
		SinQuarter,
		CustomCurve
	}

	private int m_startValue;

	private int m_endValue;

	private bool m_isStart;

	private bool m_isPaused;

	private float m_curTime;

	private float m_totalTime;

	private int m_curValue;

	private List<int> m_stepValueList = new List<int>();

	public bool autoPauseOnStep;

	public Action actionOnFull;

	public Action actionOnEnd;

	public Action<float> actionOnFillAmountChanged;

	public AnimationCurve curtomCurve;

	public ECurveType curveType;

	public int curValue => m_curValue;

	public float curProgress => m_curTime / m_totalTime;

	public bool isStart => m_isStart;

	public void Start(int p1, int p2, float p3)
	{
		StartInternal(p1, p2, null, p3);
	}

	public void Start(int p1, int p2, List<int> p3, float p4)
	{
		StartInternal(p1, p2, p3, p4);
	}

	public void Resume()
	{
		m_isPaused = false;
	}

	private void StartInternal(int p1, int p2, List<int> p3, float p4)
	{
		m_stepValueList.Clear();
		if (p3 != null && p3.Count > 0)
		{
			m_stepValueList.AddRange(p3);
		}
		m_stepValueList.Sort();
		m_totalTime = p4;
		m_startValue = p1;
		m_endValue = p2;
		m_curValue = m_startValue;
		m_isPaused = false;
		if (!((float)Math.Abs(m_startValue - m_endValue) < 0.0001f))
		{
			m_isStart = true;
		}
	}

	public void Update(float p1)
	{
		if (!m_isStart || m_isPaused)
		{
			return;
		}
		float num = m_curTime + p1;
		bool flag = num >= m_totalTime;
		float p2 = Mathf.Clamp01(num / m_totalTime);
		m_curValue = (int)Mathf.Lerp(m_startValue, m_endValue, GetValue(p2));
		if (flag)
		{
			m_curValue = m_endValue;
		}
		bool flag2 = true;
		if (m_stepValueList.Count > 1)
		{
			float num2 = m_stepValueList.get_Item(0);
			float num3 = m_stepValueList.get_Item(1);
			if ((float)m_curValue >= num3)
			{
				m_stepValueList.RemoveAt(0);
				ChangeFillAmount(1f);
				if (actionOnFull != null)
				{
					if (autoPauseOnStep)
					{
						m_isPaused = true;
						flag2 = false;
					}
					actionOnFull();
				}
			}
			else
			{
				ChangeFillAmount(((float)m_curValue - num2) / (num3 - num2));
			}
		}
		if (!flag2)
		{
			return;
		}
		m_curTime = num;
		if (flag)
		{
			m_isStart = false;
			if (actionOnEnd != null)
			{
				actionOnEnd();
			}
		}
	}

	private void ChangeFillAmount(float p1)
	{
		if (actionOnFillAmountChanged != null)
		{
			actionOnFillAmountChanged(p1);
		}
	}

	private float GetValue(float p1)
	{
		return curveType switch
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
		if (curtomCurve != null)
		{
			return curtomCurve.Evaluate(p1);
		}
		return 0f;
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
		return Mathf.Cos(p1 * (float)Math.PI) / 2f + 0.5f;
	}
}
