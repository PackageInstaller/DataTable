using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattlePassLevelPurchaseNetTask : NetWorkTaskBase
{
	private int m_targetLevel;

	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public BattlePassLevelPurchaseNetTask(int p1)
	{
		m_targetLevel = p1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBattlePassBuyLevelReq(m_targetLevel);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBattlePassBuyLevelAck += OnBattlePassPurchaseLevelAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBattlePassBuyLevelAck -= OnBattlePassPurchaseLevelAck;
	}

	private void OnBattlePassPurchaseLevelAck(int p1, int p2)
	{
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
