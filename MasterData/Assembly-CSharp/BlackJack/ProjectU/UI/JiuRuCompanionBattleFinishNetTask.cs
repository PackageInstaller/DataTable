using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuCompanionBattleFinishNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private BattleRecord m_record;

	private List<BagItem> m_completedRewards = new List<BagItem>();

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> completedRewards => m_completedRewards;

	public JiuRuCompanionBattleFinishNetTask(int p1, BattleRecord p2)
	{
		m_levelId = p1;
		m_record = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendJiuruCompanionBattleFinishReq(m_levelId, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJiuruCompanionBattleFinishAck += OnJiuRuTowerBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJiuruCompanionBattleFinishAck -= OnJiuRuTowerBattleFinishAck;
	}

	private void OnJiuRuTowerBattleFinishAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		if (p2 != null)
		{
			m_completedRewards.AddRange(p2);
		}
		OnTransactionComplete();
	}
}
