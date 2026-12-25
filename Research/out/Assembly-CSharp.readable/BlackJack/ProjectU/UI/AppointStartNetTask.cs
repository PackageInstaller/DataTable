using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class AppointStartNetTask : NetWorkTaskBase
{
	private int m_appointId;

	private int m_round;

	private int m_energyFinishCount;

	private List<int> m_charId = new List<int>();

	private DateTime m_dateTime;

	private int m_second;

	public DateTime m_startTime;

	public int m_completeTimeSec;

	public AppointStartNetTask(int p1, int p2, int p3, List<int> p4)
	{
		m_appointId = p1;
		m_round = p2;
		m_energyFinishCount = p3;
		m_charId.Clear();
		m_charId.AddRange(p4);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointStartAck += OnAppointStartAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnAppointStartAck -= OnAppointStartAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendAppointStartReq(m_appointId, m_round, m_charId);
	}

	protected void OnAppointStartAck(int p1, int p2, int p3, List<int> p4, DateTime p5, int p6)
	{
		Result = p1;
		m_startTime = p5;
		m_completeTimeSec = p6;
		OnTransactionComplete();
	}
}
