using System.Collections.Generic;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class WangZhiYuanRewardReqNetTask : NetWorkTaskBase<WangZhiYuanRewardReqNetTask>
{
	public int LevelId { get; private set; }

	public int RewardIndex { get; private set; }

	public List<BagItem> RewardItems { get; private set; }

	public WangZhiYuanRewardReqNetTask(int _1, int _1)
	{
		LevelId = _1;
		RewardIndex = _1;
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

	private void OnAck(int _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardItems = _1;
		OnTransactionComplete();
	}
}
