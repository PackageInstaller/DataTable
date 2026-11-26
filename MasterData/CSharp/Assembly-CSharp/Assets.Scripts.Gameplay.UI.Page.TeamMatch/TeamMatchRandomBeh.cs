using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Assets.Scripts.Gameplay.UI.Page.TeamMatch;

public class TeamMatchRandomBeh : ITeamMatchModuleBeh
{
	private TeamMatchDataBeh m_dataBeh;

	private LButton m_cancelRandomBtn;

	private RectTransform m_gbRandoming;

	private LButton m_startRandomBtn;

	private LTextMeshProUGUI m_txtRandomTime;

	private RectTransform m_gbRandomSucess;

	private RectTransform m_gbRandomProgress;

	public const string RemainTimeFormatStr = "HH:mm:ss";

	private int m_checkCount;

	private bool m_isRuning;

	public ModuleBehType BehType => ModuleBehType.Random;

	public TeamMatchRandomBeh(TeamMatchDataBeh dataBeh)
	{
		m_dataBeh = dataBeh;
	}

	public void Destroy()
	{
	}

	public void Enter()
	{
		if (!m_isRuning)
		{
			m_isRuning = true;
			m_checkCount = 0;
			ShowNode(isShow: true);
			EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.MatchStateUpdate, OnMatchStateUpdate);
			EventAdapter<TeamMatchEvents>.instance.Listen(TeamMatchEvents.TeamDataUpdate, OnTeamDataUpdate);
			EventAdapter<TeamMatchEvents>.instance.RegisterEvent(TeamMatchEvents.InterruptMatching, _OnInterruptMatching);
			OnMatchStateUpdate(TeamMatchEvents.MatchStateUpdate, null);
		}
	}

	public void Exit()
	{
		if (m_dataBeh.RandomTime.State == 1 && m_isRuning)
		{
			OnCancelRandom();
		}
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.RandomStateUpdate, VarList.Get().AddBool(value: false));
		ShowNode(isShow: false);
		m_isRuning = false;
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.MatchStateUpdate, OnMatchStateUpdate);
		EventAdapter<TeamMatchEvents>.instance.UnregisterEvent(TeamMatchEvents.InterruptMatching, _OnInterruptMatching);
		EventAdapter<TeamMatchEvents>.instance.Cancel(TeamMatchEvents.TeamDataUpdate, OnTeamDataUpdate);
		m_dataBeh.RandomTime.Reset();
	}

	public void ShowNode(bool isShow)
	{
		m_gbRandoming.SetActive(isShow);
		m_cancelRandomBtn.SetActive(isShow);
		m_gbRandomSucess.SetActive(isShow);
		m_gbRandomProgress.SetActive(isShow);
	}

	public void InitUI(LButton cancelRandomBtn, LButton startRandomBtn, RectTransform gbRandoming, LTextMeshProUGUI txtRandomTime, RectTransform gbRandomSucess, RectTransform gbRandomProgress)
	{
		m_cancelRandomBtn = cancelRandomBtn;
		m_gbRandoming = gbRandoming;
		m_startRandomBtn = startRandomBtn;
		m_txtRandomTime = txtRandomTime;
		m_gbRandomSucess = gbRandomSucess;
		m_gbRandomProgress = gbRandomProgress;
		ShowNode(isShow: false);
		m_cancelRandomBtn.onClick.RemoveAllListeners();
		m_cancelRandomBtn.onClick.AddListener(OnCancelRandom);
	}

	private void OnTeamDataUpdate(TeamMatchEvents eventEnum, VarList param)
	{
		int playerCount = m_dataBeh.GetPlayerCount();
		if (m_checkCount != playerCount)
		{
			m_checkCount = playerCount;
			if (playerCount >= 3)
			{
				OnCancelRandom();
			}
		}
	}

	private void OnMatchStateUpdate(TeamMatchEvents eventEnum, VarList param)
	{
		m_gbRandomProgress.SetActive(_active: false);
		m_gbRandomSucess.SetActive(_active: false);
		m_cancelRandomBtn.SetActive(_active: false);
		EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.RandomStateUpdate, VarList.Get().AddBool(value: false));
		if (m_dataBeh.RandomTime.State == 1)
		{
			m_gbRandomProgress.SetActive(_active: true);
			if (m_dataBeh.MyIsLeader() || !m_dataBeh.IsCreateSTeamed())
			{
				m_cancelRandomBtn.SetActive(_active: true);
				EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.RandomStateUpdate, VarList.Get().AddBool(value: true));
			}
		}
		else if (m_dataBeh.RandomTime.State == 2)
		{
			TimeDelay componentOrAdd = m_gbRandomSucess.gameObject.GetComponentOrAdd<TimeDelay>();
			componentOrAdd.DelayTime = 3f;
			componentOrAdd.Call = () =>
			{
				m_dataBeh.RandomTime.State = 0;
				EventAdapter<TeamMatchEvents>.instance.Dispatch(TeamMatchEvents.MatchTeamStateUpdate);
			};
			m_gbRandomSucess.SetActive(_active: true);
		}
	}

	private void OnCancelRandom()
	{
		if (m_dataBeh.CurBehType == ModuleBehType.None)
		{
			m_dataBeh.CSProtoTeamV2CancelMatch();
		}
		else
		{
			m_dataBeh.CSProtoTeamV2CancelTeamMatch();
		}
	}

	public int GetTime()
	{
		if (m_dataBeh.RandomTime.State == 0)
		{
			return 0;
		}
		return Mathf.FloorToInt((float)((TimeUtility.NowMillisecond - m_dataBeh.RandomTime.BeginTime) * 0.0010000000474974513));
	}

	public void SecoUpdate(int time)
	{
		string text = new DateTime(1, 1, 1).AddSeconds(time).ToString("HH:mm:ss");
		m_txtRandomTime.text = text;
	}

	private void _OnInterruptMatching(TeamMatchEvents eType, VarList varList)
	{
		OnCancelRandom();
	}
}
