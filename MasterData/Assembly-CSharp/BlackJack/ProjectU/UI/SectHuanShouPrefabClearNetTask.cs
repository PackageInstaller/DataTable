using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SectHuanShouPrefabClearNetTask : NetWorkTaskBase
{
	private int m_prefabIdx;

	public SectHuanShouPrefabClearNetTask(int _1)
	{
		m_prefabIdx = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouPrefabClearAck += OnSBSectHuanShouPrefabClearAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouPrefabClearAck -= OnSBSectHuanShouPrefabClearAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSBSectHuanShouPrefabClearReq(m_prefabIdx);
	}

	private void OnSBSectHuanShouPrefabClearAck(int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
