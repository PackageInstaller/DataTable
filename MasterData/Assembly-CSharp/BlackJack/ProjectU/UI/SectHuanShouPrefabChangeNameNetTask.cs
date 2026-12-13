using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class SectHuanShouPrefabChangeNameNetTask : NetWorkTaskBase
{
	private int m_prefabIdx;

	private string m_strName;

	public SectHuanShouPrefabChangeNameNetTask(int _1, string _1)
	{
		m_prefabIdx = _1;
		m_strName = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouPrefabChangeNameAck += OnHomeBuildingUpgradeCompleteAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnSBSectHuanShouPrefabChangeNameAck -= OnHomeBuildingUpgradeCompleteAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendSBSectHuanShouPrefabChangeNameReq(m_prefabIdx, m_strName);
	}

	private void OnHomeBuildingUpgradeCompleteAck(int _1, int _1, string _1)
	{
		Result = _1;
		OnTransactionComplete();
	}
}
