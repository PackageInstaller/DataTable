using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2ApplyEnterTeamReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__teamId;

	private long? __pbn__inviteId;

	private uint? __pbn__inviterId;

	[ProtoMember(1, Name = "team_id")]
	public long teamId
	{
		get
		{
			return __pbn__teamId.GetValueOrDefault();
		}
		set
		{
			__pbn__teamId = value;
		}
	}

	[ProtoMember(3, Name = "target")]
	public TeamV2Target target { get; set; }

	[ProtoMember(4, Name = "invite_id")]
	public long inviteId
	{
		get
		{
			return __pbn__inviteId.GetValueOrDefault();
		}
		set
		{
			__pbn__inviteId = value;
		}
	}

	[ProtoMember(5, Name = "inviter_id")]
	public uint inviterId
	{
		get
		{
			return __pbn__inviterId.GetValueOrDefault();
		}
		set
		{
			__pbn__inviterId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTeamId(long teamId)
	{
		if (!ProtoPoolBase.CheckDefault(teamId))
		{
			this.teamId = teamId;
		}
	}

	public bool ShouldSerializeTeamId()
	{
		return __pbn__teamId.HasValue;
	}

	public void ResetTeamId()
	{
		__pbn__teamId = null;
	}

	public void SetInviteId(long inviteId)
	{
		if (!ProtoPoolBase.CheckDefault(inviteId))
		{
			this.inviteId = inviteId;
		}
	}

	public bool ShouldSerializeInviteId()
	{
		return __pbn__inviteId.HasValue;
	}

	public void ResetInviteId()
	{
		__pbn__inviteId = null;
	}

	public void SetInviterId(uint inviterId)
	{
		if (!ProtoPoolBase.CheckDefault(inviterId))
		{
			this.inviterId = inviterId;
		}
	}

	public bool ShouldSerializeInviterId()
	{
		return __pbn__inviterId.HasValue;
	}

	public void ResetInviterId()
	{
		__pbn__inviterId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTeamId();
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
		ResetInviteId();
		ResetInviterId();
	}
}
