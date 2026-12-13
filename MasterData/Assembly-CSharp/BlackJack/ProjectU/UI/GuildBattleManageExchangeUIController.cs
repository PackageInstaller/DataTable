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

	public void ExchangeItem(RectTransform _1, RectTransform _1, float _1, Action _1 = null)
	{
		EventOnChangeEnd = _1;
		m_obj1 = _1;
		m_obj2 = _1;
		m_startPosition1 = _1.anchoredPosition;
		m_startPosition2 = _1.anchoredPosition;
		m_targetPosition2 = m_startPosition1;
		m_targetPosition1 = m_targetPosition2 - new Vector2(0f, _1.rect.height + _1);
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
		float num = Mathf.Lerp(m_startPosition1.y, m_targetPosition1.y, t);
		float num2 = Mathf.Lerp(m_startPosition2.y, m_targetPosition2.y, t);
		SetObjPositionY(m_obj2, num2);
		SetObjPositionY(m_obj1, num);
	}

	private void SetObjPositionY(RectTransform _1, float _1)
	{
		Vector2 anchoredPosition = _1.anchoredPosition;
		anchoredPosition.y = _1;
		_1.anchoredPosition = anchoredPosition;
	}
}
