using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CharacterSkinReClaimNetTask : NetWorkTaskBase<CharacterSkinReClaimNetTask>
{
	public ulong m_instanceId { get; private set; }

	public List<BagItem> RewardItems { get; private set; }

	public CharacterSkinReClaimNetTask(ulong p1)
	{
		m_instanceId = p1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterSkinReClaimGetAck += CharacterSkinReClaimGetAck;
		}
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnCharacterSkinReClaimGetAck -= CharacterSkinReClaimGetAck;
		}
	}

	protected override bool StartNetWorking()
	{
		bool flag = base.StartNetWorking();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			flag &= projectUPlayerContext.SendCharacterSkinReClaimGetReq(m_instanceId);
		}
		return flag;
	}

	private void CharacterSkinReClaimGetAck(int p1, List<BagItem> p2)
	{
		Result = p1;
		RewardItems = p2;
		OnTransactionComplete();
	}
}
