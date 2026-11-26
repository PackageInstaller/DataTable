using Lens.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartySvrListener
{
	public void Destroy()
	{
	}

	public void Init()
	{
	}

	private void OnPlayerStateSync(int arg1, PopperPartyPlayerPlayStateSync arg2)
	{
		AzurWorld.popperPartyMgr.RefreshPlayerState(arg2.updateLists, isInitState: false);
	}

	private void OnBombSync(int arg1, PopperPartyBompInfo arg2)
	{
		AzurWorld.popperPartyMgr.RefreshBombState(arg2);
	}

	private void OnStateSync(int arg1, PopperPartyStateInfo arg2)
	{
		AzurWorld.popperPartyMgr.OnStateInfoSync(arg2);
	}

	private void OnCampaignSync(int arg1, PopperPartyCampaignInfo arg2)
	{
		AzurWorld.popperPartyMgr.OnCampaignSync(arg2);
		StoreManager.GetStore<PopperPartyStore>().SCProtoPopperPartyCampaignSync(arg1, arg2);
	}
}
