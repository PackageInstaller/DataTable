using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class SBSectDefenseRewardNetTask : NetWorkTaskBase
{
	public List<BagItem> RewardBagItems { get; private set; }

	protected override bool StartNetWorking()
	{
		return GameStaticVar.playerContext.SendSBSectGetEmbattleRewardReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSBSectGetEmbattleRewardAck += OnSBSectGetEmbattleReward;
	}

	protected override void UnregisterNetworkEvent()
	{
		m_playerContext.EventOnSBSectGetEmbattleRewardAck -= OnSBSectGetEmbattleReward;
		base.UnregisterNetworkEvent();
	}

	private void OnSBSectGetEmbattleReward(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardBagItems = p2;
		OnTransactionComplete();
	}
}
