using BlackJack.ConfigData;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.Guide;

[GuideActionAttibute(UserGuideTriggerActionType.UserGuideTriggerActionType_ScrollHorizontalNormalize)]
public class GuideActionScrollHorizontalNormalize : GuideAction
{
	private float m_curTime;

	private ScrollRect m_scroll;

	private float m_startValue;

	private float m_endValue;

	private bool m_isStart;

	private float m_lerpTime = 0.5f;

	public override void OnRelease()
	{
		base.OnRelease();
		m_scroll = null;
		m_curTime = 0f;
	}

	protected override void OnHandle()
	{
		string param = GetParam<string>(0);
		GameObject guideObject = Singleton<GuideManager>.Instance.GetGuideObject(param);
		if (guideObject != null)
		{
			m_scroll = guideObject.GetComponent<ScrollRect>();
			if (m_scroll != null)
			{
				m_startValue = m_scroll.horizontalNormalizedPosition;
				m_endValue = GetParam<float>(1);
				m_isStart = true;
			}
		}
	}

	protected override void OnTick(float _1)
	{
		base.OnTick(_1);
		if (m_isStart)
		{
			m_curTime += _1;
			m_scroll.horizontalNormalizedPosition = Mathf.Lerp(m_startValue, m_endValue, Mathf.Clamp01(m_curTime / m_lerpTime));
			if (m_curTime > m_lerpTime)
			{
				m_isStart = false;
				End();
			}
		}
	}
}
