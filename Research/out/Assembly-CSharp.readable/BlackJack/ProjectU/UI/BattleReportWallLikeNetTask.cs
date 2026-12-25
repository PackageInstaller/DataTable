using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallLikeNetTask : NetWorkTaskBase
{
	private ulong m_instanceId;

	private bool m_isLike;

	public BattleReportWallLikeNetTask(ulong p1, bool p2)
	{
		m_instanceId = p1;
		m_isLike = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnLikeBattleReportWallBattleRecordAck += OnNetAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnLikeBattleReportWallBattleRecordAck -= OnNetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			return projectUPlayerContext.SendLikeBattleReportWallBattleRecordReq(m_instanceId, m_isLike);
		}
		return true;
	}

	private void OnNetAck(int p1, ulong p2, bool p3)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		Stop();
	}
}
