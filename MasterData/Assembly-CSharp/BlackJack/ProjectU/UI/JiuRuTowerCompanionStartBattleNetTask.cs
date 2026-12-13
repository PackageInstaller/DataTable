using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerCompanionStartBattleNetTask : NetWorkTaskBase
{
	private int m_levelId;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public JiuRuTowerCompanionStartBattleNetTask(int _1)
	{
		m_levelId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendJiuruCompanionBattleStartReq(m_levelId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnJiuruCompanionBattleStartAck += OnJiuRuTowerBattleStartAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnJiuruCompanionBattleStartAck -= OnJiuRuTowerBattleStartAck;
	}

	private void OnJiuRuTowerBattleStartAck(int _1)
	{
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
