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

	public JiuRuTowerStartBattleNetTask(JiuruTowerType _1, int _1, int _1)
	{
		m_towerType = _1;
		m_levelId = _1;
		m_subLevelId = _1;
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

	private void OnJiuRuTowerBattleStartAck(int _1, JiuruTowerType _1, int _1, int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
