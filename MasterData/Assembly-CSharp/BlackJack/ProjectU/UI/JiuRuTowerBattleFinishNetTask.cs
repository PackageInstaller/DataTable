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

	public JiuRuTowerBattleFinishNetTask(JiuruTowerType _1, int _1, int _1, BattleRecord _1)
	{
		m_towerType = _1;
		m_levelId = _1;
		m_subLevelId = _1;
		m_record = _1;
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

	private void OnJiuRuTowerBattleFinishAck(int _1, JiuruTowerBattleFinishInterfaceInfo _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		if (_1 != null)
		{
			m_completedRewards.AddRange(_1.CompletedRewards);
		}
		OnTransactionComplete();
	}
}
