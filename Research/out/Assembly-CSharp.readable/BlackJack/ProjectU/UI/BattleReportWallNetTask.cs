using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallNetTask : NetWorkTaskBase
{
	private bool m_isShowErrorTip;

	public List<BattleReportWallShowInfo> WeeklyReportList { get; set; }

	public List<BattleReportWallDailyOneDayShowInfo> DailyReportList { get; set; }

	public DateTime WeeklyReportUpdateTime { get; set; }

	public BattleReportWallNetTask(bool p1 = true)
	{
		m_isShowErrorTip = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetBattleReportWallInfoAck += OnGetBattleReportWallInfoAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetBattleReportWallInfoAck -= OnGetBattleReportWallInfoAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendGetBattleReportWallInfoReq();
		}
		return true;
	}

	private void OnGetBattleReportWallInfoAck(int p1, List<BattleReportWallDailyOneDayShowInfo> p2, BattleReportWallWeeklyShowInfo p3)
	{
		WeeklyReportList = p3.Infos;
		WeeklyReportUpdateTime = p3.LastRefreshSuccTime;
		DailyReportList = p2;
		Result = p1;
		if (Result != 0 && m_isShowErrorTip)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		Stop();
	}
}
