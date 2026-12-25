using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class YunShanAreaProgressRewardNetTask : NetWorkTaskBase
{
	private int m_areaId;

	public List<BagItem> RewardList { get; set; }

	public YunShanAreaProgressRewardNetTask(int p1)
	{
		m_areaId = p1;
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

	private void OnAck(int p1, int p2, List<BagItem> p3)
	{
		if (p3 != null)
		{
			RewardList = p3;
		}
		Result = p1;
		if (Result != 0)
		{
			CommonUtility.ShowErrorCodeStringInfo(Result);
		}
		OnTransactionComplete();
	}
}
