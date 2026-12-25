using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class DestinyCharacterCollectionNetTask : NetWorkTaskBase
{
	private int m_ChrID;

	public event Action<int, int, List<BagItem>> EventOnGetCharacterCollectionRewardAck;

	public DestinyCharacterCollectionNetTask(int p1)
	{
		m_ChrID = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnGetCharacterCollectionRewardAck += OnCharacterCollectionRwdAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnGetCharacterCollectionRewardAck -= OnCharacterCollectionRwdAck;
		}
	}

	private void OnCharacterCollectionRwdAck(int p1, int p2, List<BagItem> p3)
	{
		if (EventOnGetCharacterCollectionRewardAck != null)
		{
			EventOnGetCharacterCollectionRewardAck(p1, p2, p3);
		}
		Stop();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendGetCharacterCollectionRewardReq(m_ChrID);
	}
}
