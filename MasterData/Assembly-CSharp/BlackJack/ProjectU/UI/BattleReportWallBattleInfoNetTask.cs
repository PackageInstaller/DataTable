using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallBattleInfoNetTask : NetWorkTaskBase
{
	public PeakArenaBattleReport ReportInfo;

	public ulong m_instanceId;

	public LevelDanmaku LevelDanmaku { get; set; }

	public BattleReportWallBattleInfoNetTask(ulong p1)
	{
		m_instanceId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetBattleReportWallBattleInfoAck += OnMessageAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetBattleReportWallBattleInfoAck -= OnMessageAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendGetBattleReportWallBattleInfoReq(m_instanceId);
		}
		return true;
	}

	private void OnMessageAck(int p1, PeakArenaBattleReport p2, LevelDanmaku p3)
	{
		ReportInfo = p2;
		LevelDanmaku = p3;
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		Stop();
	}
}
