using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerStartBattleNetTask : NetWorkTaskBase
{
	private JiuruTowerType m_towerType;

	private int m_levelId;

	private int m_subLevelId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public JiuRuTowerStartBattleNetTask(JiuruTowerType p1, int p2, int p3)
	{
		m_towerType = p1;
		m_levelId = p2;
		m_subLevelId = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendJiuruTowerBattleStartReq(m_towerType, m_levelId, m_subLevelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJiuruTowerBattleStartAck += OnJiuRuTowerBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJiuruTowerBattleStartAck -= OnJiuRuTowerBattleStartAck;
	}

	private void OnJiuRuTowerBattleStartAck(int p1, JiuruTowerType p2, int p3, int p4)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
