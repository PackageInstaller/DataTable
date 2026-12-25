using System;
using BlackJack.ProjectU.Other;
using UnityEngine;

namespace BlackJack.ProjectU.Scene;

public class ActorMorphFadeHandler : ClassPoolObj
{
	private float m_curTime;

	private float m_handleTime;

	private float m_startValue;

	private float m_endValue;

	private bool m_isRunning;

	private bool m_isEndValueConst;

	private int m_index;

	private float m_curValue;

	public Func<int, float> funcOnGetEndValue;

	public Action<int, float> actionOnSetValue;

	public Action<int, float> actionOnFinish;

	public int index => m_index;

	public bool isFinished => !m_isRunning;

	public float curValue => m_curValue;

	public void Start(int p1, float p2, float p3, float p4)
	{
		m_index = p1;
		m_curTime = 0f;
		m_handleTime = p4;
		m_startValue = p2;
		m_curValue = p2;
		m_endValue = p3;
		m_isRunning = true;
		m_isEndValueConst = true;
	}

	public void Start(int p1, float p2, float p3)
	{
		m_index = p1;
		m_curTime = 0f;
		m_handleTime = p3;
		m_startValue = p2;
		m_isRunning = true;
		m_isEndValueConst = false;
	}

	public void Stop()
	{
		m_isRunning = false;
	}

	public void Update(float p1)
	{
		m_curTime += p1;
		bool flag = m_curTime > m_handleTime;
		if (flag)
		{
			m_curTime = m_handleTime;
		}
		m_curValue = Mathf.Lerp(b: m_isEndValueConst ? m_endValue : funcOnGetEndValue(index), a: m_startValue, t: m_curTime / m_handleTime);
		if (actionOnSetValue != null)
		{
			actionOnSetValue(m_index, m_curValue);
		}
		if (flag)
		{
			m_isRunning = false;
			if (actionOnFinish != null)
			{
				actionOnFinish(m_index, m_curValue);
			}
		}
	}

	public override void OnRelease()
	{
		m_isRunning = false;
		funcOnGetEndValue = null;
		actionOnSetValue = null;
		actionOnFinish = null;
		m_curValue = 0f;
	}
}
