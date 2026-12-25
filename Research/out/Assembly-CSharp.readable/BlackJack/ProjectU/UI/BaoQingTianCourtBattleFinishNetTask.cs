using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianCourtBattleFinishNetTask : NetWorkTaskBase
{
	private int m_caseId;

	private BattleRecord m_record;

	public List<BagItem> RewardList { get; private set; }

	public BaoQingTianCourtBattleFinishNetTask(int p1, BattleRecord p2)
	{
		m_caseId = p1;
		m_record = p2;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnBaoQingTianCourtBattleFinishAck += OnCourtBattleFinishAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		ProjectUPlayerContext playerContext = GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();
		if (playerContext != null)
		{
			playerContext.EventOnBaoQingTianCourtBattleFinishAck -= OnCourtBattleFinishAck;
		}
	}

	protected override bool StartNetWorking()
	{
		return GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>().SendBaoQingTianCourtBattleFinishReq(m_caseId, m_record);
	}

	protected void OnCourtBattleFinishAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardList = p2;
		OnTransactionComplete();
	}
}
