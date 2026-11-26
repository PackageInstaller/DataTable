using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2InviteSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private InviteSyncReason? __pbn__reason;

	[ProtoMember(4, Name = "reason")]
	[DefaultValue(InviteSyncReason.IsrInvalid)]
	public InviteSyncReason reason
	{
		get
		{
			return __pbn__reason.GetValueOrDefault();
		}
		set
		{
			__pbn__reason = value;
		}
	}

	[ProtoMember(1, Name = "inviting")]
	public TeamV2Invite inviting { get; set; }

	[ProtoMember(2, Name = "invited")]
	public TeamV2Invite invited { get; set; }

	[ProtoMember(3, Name = "invite_join_team")]
	public TeamV2InviteJoinTeam inviteJoinTeam { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetReason(InviteSyncReason reason)
	{
		if (!ProtoPoolBase.CheckDefault(in reason))
		{
			this.reason = reason;
		}
	}

	public bool ShouldSerializeReason()
	{
		return __pbn__reason.HasValue;
	}

	public void ResetReason()
	{
		__pbn__reason = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetReason();
		if (inviting != null)
		{
			ProtoFactory.Recycle(inviting);
			inviting = null;
		}
		if (invited != null)
		{
			ProtoFactory.Recycle(invited);
			invited = null;
		}
		if (inviteJoinTeam != null)
		{
			ProtoFactory.Recycle(inviteJoinTeam);
			inviteJoinTeam = null;
		}
	}
}
