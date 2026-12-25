using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerSweepNetTask : NetWorkTaskBase
{
	private JiuruTowerType m_towerType;

	private int m_materialIndex;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> RewardList { get; set; }

	public JiuRuTowerSweepNetTask(JiuruTowerType p1, int p2)
	{
		m_towerType = p1;
		m_materialIndex = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendJiuruTowerSweepReq(m_towerType, m_materialIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJiuruTowerSweepAck += OnJiuRuTowerSweepAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJiuruTowerSweepAck -= OnJiuRuTowerSweepAck;
	}

	private void OnJiuRuTowerSweepAck(int p1, JiuruTowerSweepInterfaceInfo p2)
	{
		if (p2 != null)
		{
			RewardList = p2.CompletedRewards;
		}
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
