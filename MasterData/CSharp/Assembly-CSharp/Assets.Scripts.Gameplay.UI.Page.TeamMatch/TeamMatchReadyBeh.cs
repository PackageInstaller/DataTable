using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Page.TeamMatch;

public class TeamMatchReadyBeh : ITeamMatchModuleBeh
{
	private TeamMatchDataBeh m_dataBeh;

	private LButton m_cancelReadyBtn;

	private LButton m_readyBtn;

	private RectTransform m_goReadying;

	private LTextMeshProUGUI m_txtReadyTime;

	public ModuleBehType BehType => ModuleBehType.Ready;

	public TeamMatchReadyBeh(TeamMatchDataBeh dataBeh)
	{
		m_dataBeh = dataBeh;
	}

	public void Destroy()
	{
	}

	public void Enter()
	{
		ShowNode(isShow: true);
		EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.StateUpdate, OnStateUpdate);
		OnStateUpdate(TeamMatchEvents.StateUpdate, null);
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.PlayStartTip);
	}

	public void Exit()
	{
		ShowNode(isShow: false);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.StateUpdate, OnStateUpdate);
	}

	public void InitUI(LButton readyBtn, RectTransform goReadying, LTextMeshProUGUI txtReadyTime, LButton cancelReadyBtn)
	{
		readyBtn.onClick.RemoveAllListeners();
		readyBtn.onClick.AddListener(OnReady);
		cancelReadyBtn.onClick.RemoveAllListeners();
		cancelReadyBtn.onClick.AddListener(OnCancelReady);
		m_cancelReadyBtn = cancelReadyBtn;
		m_readyBtn = readyBtn;
		m_txtReadyTime = txtReadyTime;
		m_goReadying = goReadying;
		ShowNode(isShow: false);
	}

	public int GetTime()
	{
		return m_dataBeh.GetReadyTime();
	}

	public void SecoUpdate(int time)
	{
		m_txtReadyTime.text = string.Format(TDWordsTable.Get("ui_multiple_team_prepare_time"), time);
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.ReadyTimeUpdate);
		GameAudioManager.PlaySound("Play_SFX_System_UI_Commission_Countdown");
	}

	private void OnStateUpdate(TeamMatchEvents eventEnum, VarList args)
	{
		if (m_dataBeh.IsReadying(m_dataBeh.MyPlayerId))
		{
			m_readyBtn.SetActive(_active: false);
			m_cancelReadyBtn.SetActive(_active: true);
		}
		else
		{
			m_readyBtn.SetActive(_active: true);
			m_cancelReadyBtn.SetActive(_active: false);
		}
	}

	private void OnCancelReady()
	{
		m_dataBeh.CSProtoTeamV2Prepare(isCancel: true);
	}

	private void OnReady()
	{
		m_dataBeh.CSProtoTeamV2Prepare(isCancel: false);
	}

	public void ShowNode(bool isShow)
	{
		m_goReadying.SetActive(isShow);
		m_readyBtn.SetActive(isShow);
		m_cancelReadyBtn.SetActive(isShow);
	}
}
