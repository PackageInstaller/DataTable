using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianCourtBattleStartNetTask : NetWorkTaskBase
{
	private int m_caseId;

	public BaoQingTianCourtBattleStartNetTask(int p1)
	{
		m_caseId = p1;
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

	protected void OnCourtBattleStartAck(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}
}
