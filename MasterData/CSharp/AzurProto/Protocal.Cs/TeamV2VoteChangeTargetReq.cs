using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2VoteChangeTargetReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__teamId;

	private bool? __pbn__accept;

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

	[ProtoMember(2, Name = "accept")]
	public bool accept
	{
		get
		{
			return __pbn__accept == true;
		}
		set
		{
			__pbn__accept = value;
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

	public void SetAccept(bool accept)
	{
		if (!ProtoPoolBase.CheckDefault(accept))
		{
			this.accept = accept;
		}
	}

	public bool ShouldSerializeAccept()
	{
		return __pbn__accept.HasValue;
	}

	public void ResetAccept()
	{
		__pbn__accept = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTeamId();
		ResetAccept();
	}
}
