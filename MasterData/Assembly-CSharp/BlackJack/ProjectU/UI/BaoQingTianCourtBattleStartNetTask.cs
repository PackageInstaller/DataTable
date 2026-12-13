using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianCourtBattleStartNetTask : NetWorkTaskBase
{
	private int m_caseId;

	public BaoQingTianCourtBattleStartNetTask(int _1)
	{
		m_caseId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnBaoQingTianCourtBattleStartAck += OnCourtBattleStartAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnBaoQingTianCourtBattleStartAck -= OnCourtBattleStartAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().SendBaoQingTianCourtBattleStartReq(m_caseId);
	}

	protected void OnCourtBattleStartAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
