using System;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Tick;
using UnityEngine;

namespace BlackJack.ProjectU.Common;

[Serializable]
public class UIEffectData
{
	public CommonUIStateController m_uiStateController;

	public string m_UIStateName;

	public bool allowToRefreshSameState = true;

	public bool immediateComplete;

	public float m_delayTime;

	public void _0024Uqb()
	{
		if (m_uiStateController == null)
		{
			return;
		}
		if (immediateComplete || Mathf.Approximately(m_delayTime, 0f))
		{
			m_uiStateController.SetToUIStateExtra(m_UIStateName, immediateComplete, allowToRefreshSameState);
			return;
		}
		Singleton<TimerManager>.Instance.Start(m_delayTime, () =>
		{
			m_uiStateController.SetToUIStateExtra(m_UIStateName, immediateComplete, allowToRefreshSameState);
		});
	}
}
