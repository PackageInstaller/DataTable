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

	public GetHomeSceneObjectGiftNetTask(HomeSceneCustsomizePosType _1)
	{
		m_pos.Add((int)_1);
	}

	public GetHomeSceneObjectGiftNetTask(List<int> _1)
	{
		m_pos = _1;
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

	private void OnPutOffHomeSceneCustomizeObjectAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		m_rewardItems = _1;
		OnTransactionComplete();
	}
}
