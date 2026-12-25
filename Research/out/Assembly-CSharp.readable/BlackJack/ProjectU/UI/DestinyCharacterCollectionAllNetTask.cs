using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DestinyCharacterCollectionAllNetTask : NetWorkTaskBase
{
	public event Action<int, List<BagItem>> EventOnGetAllCharacterCollectionRewardAck;

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGetAllCharacterCollectionRewardAck += OnCharacterCollectionRwdAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetAllCharacterCollectionRewardAck -= OnCharacterCollectionRwdAck;
		}
	}

	private void OnCharacterCollectionRwdAck(int p1, List<BagItem> p2)
	{
		if (EventOnGetAllCharacterCollectionRewardAck != null)
		{
			EventOnGetAllCharacterCollectionRewardAck(p1, p2);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetAllCharacterCollectionRewardReq(0);
	}
}
