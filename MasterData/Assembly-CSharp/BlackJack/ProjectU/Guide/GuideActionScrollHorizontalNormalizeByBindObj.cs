using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ScrollHorizontalNormalizeByBindObj)]
public class GuideActionScrollHorizontalNormalizeByBindObj : GuideAction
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
			m_startValue = m_scroll.horizontalNormalizedPosition;
			m_endValue = Mathf.Clamp01((Mathf.Abs(m_endObj.anchoredPosition.x) - m_scroll.viewport.rect.width / 2f) / (m_scroll.content.rect.width - m_scroll.viewport.rect.width));
			m_isStart = true;
		}
	}

	protected override void OnTick(float p1)
	{
		base.OnTick(p1);
		if (m_isStart)
		{
			m_curTime += p1;
			m_scroll.horizontalNormalizedPosition = Mathf.Lerp(m_startValue, m_endValue, Mathf.Clamp01(m_curTime / m_lerpTime));
			if (m_curTime > m_lerpTime)
			{
				m_isStart = false;
				End();
			}
		}
	}
}
