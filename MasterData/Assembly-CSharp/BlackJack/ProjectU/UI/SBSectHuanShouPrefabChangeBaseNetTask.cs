using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SBSectHuanShouPrefabChangeBaseNetTask : NetWorkTaskBase
{
	private int m_prefabIdx;

	private int m_huanShouId;

	public SBSectHuanShouPrefabChangeBaseNetTask(int _1, int _1)
	{
		m_prefabIdx = _1;
		m_huanShouId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouPrefabChangeBaseAck += OnSBSectHuanShouPrefabChangeBaseAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouPrefabChangeBaseAck -= OnSBSectHuanShouPrefabChangeBaseAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSBSectHuanShouPrefabChangeBaseReq(m_prefabIdx, m_huanShouId);
	}

	private void OnSBSectHuanShouPrefabChangeBaseAck(int _1, int _1, int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
