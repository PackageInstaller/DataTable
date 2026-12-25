using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StoreSendRefreshNetTask : NetWorkTaskBase
{
	private StoreId m_StoreId;

	public StoreSendRefreshNetTask(StoreId p1)
	{
		m_StoreId = p1;
		m_autoRetry = false;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnRandomStoreRefreshAck += OnRandStoreRefreshAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRandomStoreRefreshAck -= OnRandStoreRefreshAck;
		}
	}

	private void OnRandStoreRefreshAck(int p1, RandomStore p2)
	{
		Result = p1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRandomStoreRefreshReq((int)m_StoreId);
	}
}
