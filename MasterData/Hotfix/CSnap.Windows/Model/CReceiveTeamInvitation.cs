using CSnap.Client;
using ProtoCsmsg;

namespace Model;

public struct CReceiveTeamInvitation(SC_ReceiveInvitation receiveTeamInvitation)
{
	public uint fromUserid = receiveTeamInvitation.FromUserId;

	public string name = UIUtils.ClientDisplayUserName(receiveTeamInvitation.Name);

	public int modeid = receiveTeamInvitation.ModeId;

	public int inviteType = receiveTeamInvitation.InviteType;

	public ulong inviteTo = receiveTeamInvitation.InviteTo;

	public UserHead userhead = new UserHead(receiveTeamInvitation.UserHead);

	public bool applyJoin = receiveTeamInvitation.ApplyJoin;
}
