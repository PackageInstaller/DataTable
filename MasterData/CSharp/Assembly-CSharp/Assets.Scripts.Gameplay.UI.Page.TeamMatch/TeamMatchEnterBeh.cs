using System;
using Azur.Gameplay;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Gameplay.Manager.UIManager;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Page.TeamMatch;

public class TeamMatchEnterBeh : ITeamMatchModuleBeh
{
	private TeamMatchDataBeh m_dataBeh;

	private RectTransform m_gbEntering;

	private LTextMeshProUGUI m_txtEnterTime;

	private RectTransform m_gbEnterLocking;

	private Animation countAnim;

	private int curTime;

	public ModuleBehType BehType => ModuleBehType.Enter;

	public TeamMatchEnterBeh(TeamMatchDataBeh dataBeh)
	{
		m_dataBeh = dataBeh;
	}

	public void Destroy()
	{
	}

	public void Enter()
	{
		ShowNode(isShow: true);
		curTime = -1;
		Azur.Gameplay.UI.Page topPage = UIManager.GetTopPage(EUIGroup.Stack);
		if (topPage != null && topPage.name != "PageMultipleTeam" && topPage.name != UIPageName.pageMainCity)
		{
			UIManager.Close(topPage.name, null, null, igNoreAnim: true);
		}
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.CloseAllBubble);
		m_gbEntering.GetComponent<Animation>().Stop();
		m_gbEntering.GetComponent<Animation>().Play("anim_multi_startsoon_in");
		m_gbEntering.gameObject.GetOrAddComponent<TimeDelay>().enabled = false;
		Transform transform = m_gbEntering.Find("animroot");
		if (transform != null)
		{
			countAnim = transform.GetComponent<Animation>();
		}
	}

	public void Exit()
	{
		m_gbEntering.GetComponent<Animation>().Stop();
		m_gbEntering.GetComponent<Animation>().Play("anim_multi_startsoon_out");
		TimeDelay orAddComponent = m_gbEntering.gameObject.GetOrAddComponent<TimeDelay>();
		orAddComponent.DelayTime = 1.5f;
		orAddComponent.enabled = true;
	}

	public void InitUI(RectTransform gbEntering, LTextMeshProUGUI txtEnterTime, RectTransform gbEnterLocking)
	{
		m_gbEntering = gbEntering;
		m_txtEnterTime = txtEnterTime;
		m_gbEnterLocking = gbEnterLocking;
		ShowNode(isShow: false);
	}

	public int GetTime()
	{
		float val = (float)(m_dataBeh.EnterTime.EndTime - TimeUtility.NowMillisecond) * 0.001f;
		return Mathf.CeilToInt(Math.Max(0f, val));
	}

	public void SecoUpdate(int value)
	{
		if (value != curTime && countAnim != null)
		{
			countAnim.Stop();
			countAnim.Play();
		}
		curTime = value;
		m_txtEnterTime.text = string.Format(TDWordsTable.Get("ui_multiple_team_start_time"), curTime);
		GameAudioManager.PlaySound("Play_SFX_System_UI_Commission_Countdown_5S");
		if (value <= 0)
		{
			m_dataBeh.SetCurBeh(ModuleBehType.Load);
		}
	}

	public void ShowNode(bool isShow)
	{
		m_gbEntering.SetActive(isShow);
		m_gbEnterLocking.SetActive(isShow);
	}
}
