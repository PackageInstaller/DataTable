using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class YunShanAreaProgressRewardNetTask : NetWorkTaskBase
{
	private int m_areaId;

	public List<BagItem> RewardList { get; set; }

	public YunShanAreaProgressRewardNetTask(int _1)
	{
		m_areaId = _1;
	}

	protected override bool StartNetWorking()
	{
		return m_playerContext.SendYunShanAreaProgressRewardGetReq(m_areaId);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		m_playerContext.EventOnYunShanAreaProgressRewardGetAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		m_playerContext.EventOnYunShanAreaProgressRewardGetAck -= OnAck;
	}

	private void OnAck(int _1, int _1, List<BagItem> _1)
	{
		if (_1 != null)
		{
			RewardList = _1;
		}
		Result = _1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
