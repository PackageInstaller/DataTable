using Azur.Gameplay.UI;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PageMultipleTeamInviteFriendParams : UIOptions
{
	public int systemId;

	public CampaignType campType;

	public override void OnReset()
	{
		base.OnReset();
		systemId = 0;
		campType = (CampaignType)0;
	}
}
