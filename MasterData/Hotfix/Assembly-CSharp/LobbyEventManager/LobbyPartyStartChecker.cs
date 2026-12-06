using System;

namespace LobbyEventManager;

[Serializable]
public class LobbyPartyStartChecker : BaseLobbyEvent
{
	public LobbyPartyStartChecker()
		: base(null, 0u, null, LDLFGDNEKJI.Normal, IELHAICHKBE.Disable)
	{
	}
}
