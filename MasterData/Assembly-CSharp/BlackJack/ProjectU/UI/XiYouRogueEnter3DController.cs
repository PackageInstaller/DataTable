using System;
using System.Collections;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using UnityEngine;
using UnityEngine.Playables;

namespace BlackJack.ProjectU.UI;

public class XiYouRogueEnter3DController : UIControllerBase
{
	private float m_timelineTime;

	private bool m_isOpened;

	private Action m_openAniEndCallBack;

	[AutoBind("./XiYouJiSeries_Rukou_TL", AutoBindAttribute.InitState.NotInit, false)]
	public PlayableDirector m_timeline;

	public void PlayOpenTimeLine(Action _1 = null)
	{
		if (null == m_timeline)
		{
			_1?.Invoke();
			return;
		}
		m_openAniEndCallBack = _1;
		if (m_isOpened)
		{
			if (m_openAniEndCallBack != null)
			{
				m_openAniEndCallBack();
			}
		}
		else
		{
			m_isOpened = true;
			m_timelineTime = 0f;
			m_timeline.SetActiveSafely(_1: true);
			StopAllCoroutines();
			StartCoroutine(PlayOpenAnimationTiming());
		}
	}

	public void HideOpenTimeLine()
	{
		m_timeline.SetActiveSafely(_1: false);
	}

	private IEnumerator PlayOpenAnimationTiming()
	{
		while ((double)m_timelineTime < m_timeline.duration - 1.401298464324817E-45)
		{
			m_timelineTime += Time.deltaTime;
			yield return null;
		}
		if (m_openAniEndCallBack != null)
		{
			m_openAniEndCallBack();
		}
	}
}
