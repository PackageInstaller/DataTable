using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ScrollVerticalNormalizeByBindObj)]
public class GuideActionScrollVerticalNormalizeByBindObj : GuideAction
{
	private float m_curTime;

	private ScrollRect m_scroll;

	private RectTransform m_endObj;

	private float m_startValue;

	private float m_endValue;

	private bool m_isStart;

	private float m_lerpTime = 0.5f;

	public override void OnRelease()
	{
		base.OnRelease();
		m_scroll = null;
		m_endObj = null;
		m_curTime = 0f;
	}

	protected override void OnHandle()
	{
		string param = GetParam<string>(0);
		GameObject guideObject = Singleton<GuideManager>.Instance.GetGuideObject(param);
		if (guideObject != null)
		{
			m_scroll = guideObject.GetComponent<ScrollRect>();
		}
		string param2 = GetParam<string>(1);
		GameObject guideObject2 = Singleton<GuideManager>.Instance.GetGuideObject(param2);
		if (guideObject2 != null)
		{
			m_endObj = guideObject2.GetComponent<RectTransform>();
		}
		if (m_scroll != null && m_endObj != null)
		{
			m_startValue = m_scroll.verticalNormalizedPosition;
			m_endValue = 1f - Mathf.Clamp01((Mathf.Abs(m_endObj.anchoredPosition.y) - m_scroll.viewport.rect.height / 2f) / (m_scroll.content.rect.height - m_scroll.viewport.rect.height));
			m_isStart = true;
		}
	}

	protected override void OnTick(float p1)
	{
		base.OnTick(p1);
		if (m_isStart)
		{
			m_curTime += p1;
			m_scroll.verticalNormalizedPosition = Mathf.Lerp(m_startValue, m_endValue, Mathf.Clamp01(m_curTime / m_lerpTime));
			if (m_curTime > m_lerpTime)
			{
				m_isStart = false;
				End();
			}
		}
	}
}
