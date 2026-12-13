using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class BusinessCardChangeDisplayNetTask : NetWorkTaskBase
{
	private Dictionary<BusinessCardDisPlayCharacterSite, int> m_characterIds = new Dictionary<BusinessCardDisPlayCharacterSite, int>();

	public BusinessCard BusinessCard { get; private set; }

	public BusinessCardChangeDisplayNetTask(Dictionary<BusinessCardDisPlayCharacterSite, int> _1)
	{
		m_characterIds = _1;
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnBusinessCardSetDisplayCharacterAck += OnBusinessCardSetDisplayCharacterAck;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnBusinessCardSetDisplayCharacterAck -= OnBusinessCardSetDisplayCharacterAck;
		}
	}

	protected void OnBusinessCardSetDisplayCharacterAck(int _1, BusinessCard _1)
	{
		Result = _1;
		BusinessCard = _1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendBusinessCardSetDisplayCharacterReq(m_characterIds);
	}
}
