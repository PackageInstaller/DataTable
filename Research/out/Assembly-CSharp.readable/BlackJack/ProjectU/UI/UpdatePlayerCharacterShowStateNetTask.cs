using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public class UpdatePlayerCharacterShowStateNetTask : NetWorkTaskBase
{
	public List<KeyValuePair<CharacterShowSwitchType, bool>> m_showStates { get; private set; }

	public UpdatePlayerCharacterShowStateNetTask(Dictionary<CharacterShowSwitchType, bool> p1)
	{
		m_showStates = new List<KeyValuePair<CharacterShowSwitchType, bool>>();
		foreach (KeyValuePair<CharacterShowSwitchType, bool> item in p1)
		{
			m_showStates.Add(item);
		}
	}

	protected override void RegisterNetworkEvent()
	{
		base.RegisterNetworkEvent();
		(GameManager.Instance.PlayerContext as ProjectUPlayerContext).EventOnPlayerCharacterShowStateSet += OnPlayerCharacterShowStateSet;
	}

	protected override void UnregisterNetworkEvent()
	{
		base.UnregisterNetworkEvent();
		if (GameManager.Instance.PlayerContext is ProjectUPlayerContext projectUPlayerContext)
		{
			projectUPlayerContext.EventOnPlayerCharacterShowStateSet -= OnPlayerCharacterShowStateSet;
		}
	}

	protected void OnPlayerCharacterShowStateSet(int p1)
	{
		Result = p1;
		OnTransactionComplete();
	}

	protected override bool StartNetWorking()
	{
		base.StartNetWorking();
		return (GameManager.Instance.PlayerContext as ProjectUPlayerContext).SendPlayerCharacterShowStateSetReq(m_showStates);
	}
}
