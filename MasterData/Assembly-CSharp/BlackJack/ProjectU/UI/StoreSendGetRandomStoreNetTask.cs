using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class StoreSendGetRandomStoreNetTask : NetWorkTaskBase
{
	private StoreId m_StoreId;

	public StoreSendGetRandomStoreNetTask(StoreId _1)
	{
		m_StoreId = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnRandomStoreGetAck += OnRandStoreGetAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnRandomStoreGetAck -= OnRandStoreGetAck;
		}
	}

	private void OnRandStoreGetAck(int _1, RandomStore _1)
	{
		Result = _1;
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendRandomStoreGetReq((int)m_StoreId);
	}
}
