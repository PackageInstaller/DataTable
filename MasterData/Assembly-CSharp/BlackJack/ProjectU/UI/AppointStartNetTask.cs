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

	public AppointStartNetTask(int _1, int _1, int _1, List<int> _1)
	{
		m_appointId = _1;
		m_round = _1;
		m_energyFinishCount = _1;
		m_charId.Clear();
		m_charId.AddRange(_1);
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

	protected void OnAppointStartAck(int _1, int _1, int _1, List<int> _1, DateTime _1, int _1)
	{
		Result = _1;
		m_startTime = _1;
		m_completeTimeSec = _1;
		OnTransactionComplete();
	}
}
