using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class GetFreeLinearGiftRewardNetTask : NetWorkTaskBase
{
	public ulong m_instanceId { get; private set; }

	public int m_giftId { get; private set; }

	public List<BagItem> m_rewardList { get; private set; }

	public GetFreeLinearGiftRewardNetTask(ulong _1, int _1)
	{
		m_instanceId = _1;
		m_giftId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnActivityGetFreeLinearGiftRewardsAck += OnActivityGetFreeLinearGiftRewardsAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnActivityGetFreeLinearGiftRewardsAck -= OnActivityGetFreeLinearGiftRewardsAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendActivityGetFreeLinearGiftRewardsReq(m_instanceId, m_giftId);
		}
		return flag;
	}

	private void OnActivityGetFreeLinearGiftRewardsAck(int _1, ulong _1, int _1, List<BagItem> _1)
	{
		Result = _1;
		m_rewardList = _1;
		OnTransactionComplete();
	}
}
