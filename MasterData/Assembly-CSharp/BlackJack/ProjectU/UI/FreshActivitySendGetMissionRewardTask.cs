using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class FreshActivitySendGetMissionRewardTask : NetWorkTaskBase
{
	private int m_iMissionId;

	public FreshActivitySendGetMissionRewardTask(int _1)
	{
		m_iMissionId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnMissionCompletedConfirmAck += OnAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnMissionCompletedConfirmAck -= OnAck;
		}
	}

	protected void OnAck(int _1, ILBGamePlayerProcessingMissionBase _1, List<BagItem> _1, List<BagItem> _1, int _1)
	{
		if (_1 == null)
		{
			Debug.LogError("Mission Miss");
		}
		if ((_1 != null && _1._0024SHe() == m_iMissionId) || _1 == m_iMissionId)
		{
			OnTransactionComplete();
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendMissionCompletedConfirmReq(m_iMissionId);
	}
}
