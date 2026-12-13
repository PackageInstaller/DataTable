using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class BSectHuanShouSaveSnapshotNetTask : NetWorkTaskBase
{
	private List<KeyValuePair<int, int>> m_chgIds = new List<KeyValuePair<int, int>>();

	public BSectHuanShouSaveSnapshotNetTask(List<KeyValuePair<int, int>> _1)
	{
		m_chgIds.Clear();
		m_chgIds.AddRange(_1);
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouSaveSnapshotAck += OnSBSectHuanShouSaveSnapshotAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouSaveSnapshotAck -= OnSBSectHuanShouSaveSnapshotAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSBSectHuanShouSaveSnapshotReq(m_chgIds);
	}

	private void OnSBSectHuanShouSaveSnapshotAck(int _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
