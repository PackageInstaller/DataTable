using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2StartChangeTargetReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__teamId;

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

	[ProtoMember(2, Name = "target")]
	public TeamV2Target target { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTeamId();
		if (target != null)
		{
			ProtoFactory.Recycle(target);
			target = null;
		}
	}
}
