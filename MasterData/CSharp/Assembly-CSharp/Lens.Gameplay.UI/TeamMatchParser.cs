using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class TeamMatchParser : IServerParser
{
	private TeamMatchStore Store => StoreManager.GetStore<TeamMatchStore>();

	public void OnSocket_11826(int errorCode, TeamV2MemberLeaveNotify rsp)
	{
		Store.Beh.CSProtoTeamV2MemberLeaveNotify(errorCode, rsp);
	}

	public void SCProtoToastNotify(int errorCode, ToastNotify rsp)
	{
		Store.Beh.SCProtoToastNotify(errorCode, rsp);
	}

	public void CSProtoTeamV2MatchNotify(int errorCode, TeamV2MatchNotify rsp)
	{
		Store.Beh.CSProtoTeamV2MatchNotify(errorCode, rsp);
	}

	public void CSProtoTeamV2TeamUpdateNotify(int errorCode, TeamV2TeamUpdateNotify rsp)
	{
		Store.Beh.CSProtoTeamV2TeamUpdateNotify(errorCode, rsp);
	}

	public void CSProtoMultiCampaignBaseInfoSync(int errorCode, MultiCampaignBaseInfo rsp)
	{
		Store.Beh.BattleData.CSProtoMultiCampaignBaseInfoSync(errorCode, rsp);
	}

	public void CSProtoMultiCampaignMemberAttrSync(int errorCode, TeamMemberAttr rsp)
	{
		Store.Beh.BattleData.CSProtoMultiCampaignMemberAttrSync(errorCode, rsp);
	}

	public void CSProtoTeamV2MemberUpdateNotify(int errorCode, TeamV2MemberUpdateNotify rsp)
	{
		Store.Beh.CSProtoTeamV2MemberUpdateNotify(errorCode, rsp);
	}

	public void CSProtoTeamV2MemberLeaveNotify(int errorCode, TeamV2MemberLeaveNotify rsp)
	{
		Store.Beh.CSProtoTeamV2MemberLeaveNotify(errorCode, rsp);
	}

	public void CSProtoMultiCampaignSetTeamOptionSync(int errorCode, MultiCampaignPlayerTeamOption rsp)
	{
		Store.OnTeamOption(errorCode, rsp);
	}

	public void CSProtoTeamV2InviteSync(int errorCode, TeamV2InviteSync rsp)
	{
		Store.OnInviteSync(errorCode, rsp);
	}

	public void CSProtoMultiCampaignPlayerStatusSync(int errorCode, MultiCampaignPlayerStatus rsp)
	{
		Store.Beh.BattleData.CSProtoMultiCampaignPlayerStatusSync(errorCode, rsp);
	}

	public void Dispose()
	{
	}
}
