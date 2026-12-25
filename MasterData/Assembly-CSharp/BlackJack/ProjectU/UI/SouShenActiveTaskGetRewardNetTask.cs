using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class SouShenActiveTaskGetRewardNetTask : NetWorkTaskBase
{
	public List<BagItem> Rewards { get; private set; }

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendSouShenActiveTaskRewardGetReq();
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnSouShenActiveGetRewardAck += OnNetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnSouShenActiveGetRewardAck -= OnNetAck;
	}

	private void OnNetAck(int p1, List<BagItem> p2)
	{
		Rewards = p2;
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
