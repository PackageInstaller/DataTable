using System;
using UnityEngine;

public class EffectLoopEndUtility : MonoBehaviour
{
	public Animator m_animator;

	public float endTime;

	private bool isEnd;

	private float m_endRunTime;

	private Action m_onEndHandler;

	private void Start()
	{
		isEnd = false;
	}

	private void Update()
	{
		if (isEnd)
		{
			m_endRunTime += Time.deltaTime;
			if (m_endRunTime >= endTime)
			{
				m_onEndHandler?.Invoke();
				isEnd = false;
				m_onEndHandler = null;
			}
		}
	}

	public void PlayEnd(Action OnEndHandler)
	{
		m_onEndHandler = OnEndHandler;
		isEnd = true;
		m_endRunTime = 0f;
		m_animator?.SetTrigger("end");
	}
}
