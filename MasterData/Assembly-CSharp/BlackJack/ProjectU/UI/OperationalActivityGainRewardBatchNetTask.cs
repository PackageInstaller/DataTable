using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class OperationalActivityGainRewardBatchNetTask : NetWorkTaskBase
{
	public List<BagItem> m_rewardList = new List<BagItem>();

	private ILBOperationalActivityBase m_activityInfo;

	public List<BagItem> RewardItems => m_rewardList;

	public OperationalActivityGainRewardBatchNetTask(ILBOperationalActivityBase _1)
	{
		m_activityInfo = _1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnOperationalActivityGainRewardBatchAck += OnAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnOperationalActivityGainRewardBatchAck -= OnAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag |= projectUPlayerContext.SendOperationalActivityGainRewardBatchReq(m_activityInfo._0024DCe());
		}
		return flag;
	}

	private void OnAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		if (_1 != null)
		{
			m_rewardList.AddRange(_1);
		}
		OnTransactionComplete();
	}
}
