using Lens.Gameplay.Modules.Azur;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class JourneyServerParser : IServerParser
{
	public void OnSocket_9866(int errorCode, SCTaskJourneyTypeUnlock rsp)
	{
		AzurWorld.JourneyMgr?.OnJourneyTypeUnlockPush(errorCode, rsp);
	}

	public void Dispose()
	{
	}
}
