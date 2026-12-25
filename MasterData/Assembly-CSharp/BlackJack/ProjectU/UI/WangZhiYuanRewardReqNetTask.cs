using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanRewardReqNetTask : NetWorkTaskBase<WangZhiYuanRewardReqNetTask>
{
	public int LevelId { get; private set; }

	public int RewardIndex { get; private set; }

	public List<BagItem> RewardItems { get; private set; }

	public WangZhiYuanRewardReqNetTask(int p1, int p2)
	{
		LevelId = p1;
		RewardIndex = p2;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendAbyssReappearReceiveDamageRewardReq(LevelId, RewardIndex);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnAbyssReappearReceiveDamageRewardAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnAbyssReappearReceiveDamageRewardAck -= OnAck;
	}

	private void OnAck(int p1, int p2, List<BagItem> p3)
	{
		Result = p1;
		RewardItems = p3;
		OnTransactionComplete();
	}
}
