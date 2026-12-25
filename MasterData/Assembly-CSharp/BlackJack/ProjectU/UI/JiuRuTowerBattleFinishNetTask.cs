using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerBattleFinishNetTask : NetWorkTaskBase
{
	private JiuruTowerType m_towerType;

	private int m_levelId;

	private int m_subLevelId;

	private BattleRecord m_record;

	private List<BagItem> m_completedRewards = new List<BagItem>();

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> completedRewards => m_completedRewards;

	public int SubLevelId => m_subLevelId;

	public JiuRuTowerBattleFinishNetTask(JiuruTowerType p1, int p2, int p3, BattleRecord p4)
	{
		m_towerType = p1;
		m_levelId = p2;
		m_subLevelId = p3;
		m_record = p4;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendJiuruTowerBattleFinishReq(m_towerType, m_levelId, m_subLevelId, m_record);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJiuruTowerBattleFinishAck += OnJiuRuTowerBattleFinishAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJiuruTowerBattleFinishAck -= OnJiuRuTowerBattleFinishAck;
	}

	private void OnJiuRuTowerBattleFinishAck(int p1, JiuruTowerBattleFinishInterfaceInfo p2)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		if (p2 != null)
		{
			m_completedRewards.AddRange(p2.CompletedRewards);
		}
		OnTransactionComplete();
	}
}
