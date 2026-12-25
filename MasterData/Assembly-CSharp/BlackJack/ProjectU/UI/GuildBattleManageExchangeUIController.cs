using System;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GuildBattleManageExchangeUIController : MonoBehaviour
{
	public float TotalTime = 1f;

	public AnimationCurve FunctionCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 1f), new Keyframe(1f, 1f, 1f, 0f));

	private RectTransform m_obj1;

	private RectTransform m_obj2;

	private Vector2 m_targetPosition1;

	private Vector2 m_targetPosition2;

	private Vector2 m_startPosition1;

	private Vector2 m_startPosition2;

	private bool m_isChanging;

	private float m_timeProcess;

	private event Action EventOnChangeEnd;

	public void ExchangeItem(RectTransform p1, RectTransform p2, float p3, Action p4 = null)
	{
		EventOnChangeEnd = p4;
		m_obj1 = p1;
		m_obj2 = p2;
		m_startPosition1 = p1.anchoredPosition;
		m_startPosition2 = p2.anchoredPosition;
		m_targetPosition2 = m_startPosition1;
		m_targetPosition1 = m_targetPosition2 - new Vector2(0f, p2.rect.height + p3);
		m_timeProcess = 0f;
		m_isChanging = true;
	}

	private void LateUpdate()
	{
		if (!m_isChanging)
		{
			return;
		}
		if (m_timeProcess >= TotalTime)
		{
			m_isChanging = false;
			if (EventOnChangeEnd != null)
			{
				EventOnChangeEnd();
			}
		}
		m_timeProcess += Time.deltaTime;
		float time = Mathf.Clamp01(m_timeProcess / TotalTime);
		float t = FunctionCurve.Evaluate(time);
		float p = Mathf.Lerp(m_startPosition1.y, m_targetPosition1.y, t);
		float p2 = Mathf.Lerp(m_startPosition2.y, m_targetPosition2.y, t);
		SetObjPositionY(m_obj2, p2);
		SetObjPositionY(m_obj1, p);
	}

	private void SetObjPositionY(RectTransform p1, float p2)
	{
		Vector2 anchoredPosition = p1.anchoredPosition;
		anchoredPosition.y = p2;
		p1.anchoredPosition = anchoredPosition;
	}
}
