using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JianghuSMatchGetRewardTask : NetWorkTaskBase
{
	private int m_racing;

	private int m_challengeId;

	private int m_index;

	public List<BagItem> RewardList { get; set; }

	public JianghuSMatchGetRewardTask(bool p1, int p2, int p3)
	{
		m_racing = ((!p1) ? 1 : 2);
		m_challengeId = p2;
		m_index = p3;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendCliqueChallengeSparringMatchGetRewardReq(m_racing, m_challengeId, m_index + 1);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeSparringMatchGetRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnCliqueChallengeSparringMatchGetRewardAck -= OnAck;
	}

	private void OnAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardList = p2;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
