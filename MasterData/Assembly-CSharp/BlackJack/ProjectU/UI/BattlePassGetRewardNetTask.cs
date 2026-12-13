using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class BattlePassGetRewardNetTask : NetWorkTaskBase
{
	private ProjectUPlayerContext PlayerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	public List<BagItem> RewardList { get; set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendBattlePassGetRewardReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnBattlePassGetRewardAck += OnBattlePassGetRewardAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnBattlePassGetRewardAck -= OnBattlePassGetRewardAck;
	}

	private void OnBattlePassGetRewardAck(int _1, int _1, int _1, List<BagItem> _1)
	{
		RewardList = _1;
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
