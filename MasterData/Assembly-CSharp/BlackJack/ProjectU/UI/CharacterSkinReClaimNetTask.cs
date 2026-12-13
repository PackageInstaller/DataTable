using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class CharacterSkinReClaimNetTask : NetWorkTaskBase<CharacterSkinReClaimNetTask>
{
	public ulong m_instanceId { get; private set; }

	public List<BagItem> RewardItems { get; private set; }

	public CharacterSkinReClaimNetTask(ulong _1)
	{
		m_instanceId = _1;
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

	private void CharacterSkinReClaimGetAck(int _1, List<BagItem> _1)
	{
		Result = _1;
		RewardItems = _1;
		OnTransactionComplete();
	}
}
