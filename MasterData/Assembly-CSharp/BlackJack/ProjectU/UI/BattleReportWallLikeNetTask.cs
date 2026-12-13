using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattleReportWallLikeNetTask : NetWorkTaskBase
{
	private ulong m_instanceId;

	private bool m_isLike;

	public BattleReportWallLikeNetTask(ulong _1, bool _1)
	{
		m_instanceId = _1;
		m_isLike = _1;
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

	private void OnNetAck(int _1, ulong _1, bool _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		Stop();
	}
}
