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

	public BaoQingTianCourtBattleFinishNetTask(int _1, BattleRecord _1)
	{
		m_caseId = _1;
		m_record = _1;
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

	protected void OnCourtBattleFinishAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardList = _1;
		OnTransactionComplete();
	}
}
