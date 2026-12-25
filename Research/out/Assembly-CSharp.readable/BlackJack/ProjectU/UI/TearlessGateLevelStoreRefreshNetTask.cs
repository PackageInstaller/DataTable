using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class TearlessGateLevelStoreRefreshNetTask : NetWorkTaskBase
{
	public List<TearlessGateStoreItem> m_returnItems;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateLevelStoreRefreshNtf += OnTearlessGateLevelStoreRefreshNtf;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnTearlessGateLevelStoreRefreshNtf -= OnTearlessGateLevelStoreRefreshNtf;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendTearlessGateLevelStoreRefreshReq();
	}

	private void OnTearlessGateLevelStoreRefreshNtf(int p1, List<TearlessGateStoreItem> p2)
	{
		Result = p1;
		m_returnItems = p2;
		OnTransactionComplete();
	}
}
