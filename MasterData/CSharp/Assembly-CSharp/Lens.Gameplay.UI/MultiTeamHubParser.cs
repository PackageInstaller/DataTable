using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class MultiTeamHubParser : IServerParser
{
	private MultiTeamHubStore mMultiTeamHubStore => StoreManager.GetStore<MultiTeamHubStore>();

	public void OnSocket_9571(int errorCode, S2CPlatformTeamList rsp)
	{
		mMultiTeamHubStore.UpdateTeamInfos(rsp);
	}

	public void OnSocket_9573(int errorCode, S2CPlatformTeamCountSync rsp)
	{
		mMultiTeamHubStore.UpdateTeamCountInfo(rsp);
	}

	public void OnSocket_9574(int errorCode, S2CPlatformApplyHubNtf rsp)
	{
		mMultiTeamHubStore.RecJoinTeamFailed(rsp);
	}

	public void Dispose()
	{
	}
}
