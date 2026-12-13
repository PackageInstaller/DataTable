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

	public JianghuSMatchGetRewardTask(bool _1, int _1, int _1)
	{
		m_racing = ((!_1) ? 1 : 2);
		m_challengeId = _1;
		m_index = _1;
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

	private void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardList = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
