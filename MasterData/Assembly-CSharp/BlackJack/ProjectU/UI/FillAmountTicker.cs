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

	public void Start(int _1, int _1, float _1)
	{
		StartInternal(_1, _1, null, _1);
	}

	public void Start(int _1, int _1, List<int> _1, float _1)
	{
		StartInternal(_1, _1, _1, _1);
	}

	public void Resume()
	{
		m_isPaused = false;
	}

	private void StartInternal(int _1, int _1, List<int> _1, float _1)
	{
		m_stepValueList.Clear();
		if (_1 != null && _1.Count > 0)
		{
			m_stepValueList.AddRange(_1);
		}
		m_stepValueList.Sort();
		m_totalTime = _1;
		m_startValue = _1;
		m_endValue = _1;
		m_curValue = m_startValue;
		m_isPaused = false;
		if (!((float)Math.Abs(m_startValue - m_endValue) < 0.0001f))
		{
			m_isStart = true;
		}
	}

	public void Update(float _1)
	{
		if (!m_isStart || m_isPaused)
		{
			return;
		}
		float num = m_curTime + _1;
		bool flag = num >= m_totalTime;
		float num2 = Mathf.Clamp01(num / m_totalTime);
		m_curValue = (int)Mathf.Lerp(m_startValue, m_endValue, GetValue(num2));
		if (flag)
		{
			m_curValue = m_endValue;
		}
		bool flag2 = true;
		if (m_stepValueList.Count > 1)
		{
			float num3 = m_stepValueList.get_Item(0);
			float num4 = m_stepValueList.get_Item(1);
			if ((float)m_curValue >= num4)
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
				ChangeFillAmount(((float)m_curValue - num3) / (num4 - num3));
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

	private void ChangeFillAmount(float _1)
	{
		if (actionOnFillAmountChanged != null)
		{
			actionOnFillAmountChanged(_1);
		}
	}

	private float GetValue(float _1)
	{
		return curveType switch
		{
			ECurveType.Linear => Linear(_1), 
			ECurveType.SinHalf => SinHalf(_1), 
			ECurveType.SinQuarter => SinQuarter(_1), 
			ECurveType.CustomCurve => CustomCurve(_1), 
			_ => 0f, 
		};
	}

	private float CustomCurve(float _1)
	{
		if (curtomCurve != null)
		{
			return curtomCurve.Evaluate(_1);
		}
		return 0f;
	}

	private float Linear(float _1)
	{
		return _1;
	}

	private float SinQuarter(float _1)
	{
		return Mathf.Sin(_1 * (float)Math.PI / 2f);
	}

	private float SinHalf(float _1)
	{
		return Mathf.Cos(_1 * (float)Math.PI) / 2f + 0.5f;
	}
}
