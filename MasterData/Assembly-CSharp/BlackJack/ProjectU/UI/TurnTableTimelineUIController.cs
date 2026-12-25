using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TurnTableTimelineUIController : MonoBehaviour, ITurnTableTimelineUIController
{
	private Action m_eventOnActionEnd;

	private TurnTableSpineActorUIController m_animatorCtrl;

	private CommonUIStateController m_effectCtrl;

	private GameObject m_effectFX;

	private ConfigDataFateTurntableRewardInfo m_dropInfo;

	private List<BagItem> m_rewardList;

	private string m_stateName;

	private bool m_bWaitRewarding;

	private bool m_bWaitEnding;

	public bool isPlaying => m_bWaitRewarding;

	public void Awake()
	{
		m_animatorCtrl = gameObject.AddComponent<TurnTableSpineActorUIController>();
		m_effectCtrl = transform.Find("Detail/EffectGroup").gameObject.GetComponent<CommonUIStateController>();
		m_effectFX = m_effectCtrl.transform.Find("Fx").gameObject;
	}

	public void GetReward(List<BagItem> p1, ConfigDataFateTurntableRewardInfo p2, Action p3 = null)
	{
		if (m_bWaitEnding)
		{
			CancelInvoke();
			ActionEnd();
		}
		m_eventOnActionEnd = p3;
		m_rewardList = p1;
		m_dropInfo = p2;
		ref string stateName = ref m_stateName;
		string text;
		if (m_dropInfo == null)
		{
			text = "Third";
		}
		else if (m_dropInfo.Title == "SSR")
		{
			text = "Special";
		}
		else if (m_dropInfo.Title == "SR")
		{
			text = "First";
		}
		else
		{
			text = ((m_dropInfo.Title == "R") ? "Second" : "Third");
		}
		stateName = text;
		m_bWaitRewarding = true;
		m_bWaitEnding = true;
		m_animatorCtrl.Reset3DAnimator();
		m_animatorCtrl.Play3DAnimator();
		m_effectCtrl.SetToUIStateExtra(m_stateName);
		Invoke("ShowReward", m_animatorCtrl.m_clipLength - 1.5f);
		Invoke("ActionEnd", m_animatorCtrl.m_clipLength);
	}

	public void AnimationEnd()
	{
		CancelInvoke();
		m_animatorCtrl.Reset3DAnimator();
		ActionEnd();
		ShowReward();
	}

	private void ShowReward()
	{
		m_bWaitRewarding = false;
		TurnTableGetRewardUITask.StartTask(m_stateName, m_rewardList);
	}

	private void ActionEnd()
	{
		m_bWaitEnding = false;
		m_effectFX.SetActiveSafely(p2: false);
		if (m_eventOnActionEnd != null)
		{
			m_eventOnActionEnd();
		}
		m_eventOnActionEnd = null;
	}
}
