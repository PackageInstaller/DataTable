using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2MemberUpdateNotify : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__teamId;

	private TeamV2MemberUpdateReason? __pbn__reason;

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

	[ProtoMember(2, Name = "member")]
	public TeamV2Member member { get; set; }

	[ProtoMember(3, Name = "reason")]
	[DefaultValue(TeamV2MemberUpdateReason.T2murNone)]
	public TeamV2MemberUpdateReason reason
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

	public void SetReason(TeamV2MemberUpdateReason reason)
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
		ResetTeamId();
		if (member != null)
		{
			ProtoFactory.Recycle(member);
			member = null;
		}
		ResetReason();
	}
}
