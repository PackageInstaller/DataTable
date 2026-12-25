using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public sealed class GetHomeSceneObjectGiftNetTask : NetWorkTaskBase
{
	public List<int> m_pos = new List<int>();

	public List<BagItem> m_rewardItems;

	public GetHomeSceneObjectGiftNetTask(HomeSceneCustsomizePosType p1)
	{
		m_pos.Add((int)p1);
	}

	public GetHomeSceneObjectGiftNetTask(List<int> p1)
	{
		m_pos = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetHomeSceneObjectGiftAck += OnPutOffHomeSceneCustomizeObjectAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetHomeSceneObjectGiftAck -= OnPutOffHomeSceneCustomizeObjectAck;
		}
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetHomeSceneObjectGiftReq(m_pos);
	}

	private void OnPutOffHomeSceneCustomizeObjectAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		m_rewardItems = p2;
		OnTransactionComplete();
	}
}
