using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TeamV2PrepareReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private long? __pbn__teamId;

	private bool? __pbn__cancel;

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

	[ProtoMember(2, Name = "cancel")]
	public bool cancel
	{
		get
		{
			return __pbn__cancel == true;
		}
		set
		{
			__pbn__cancel = value;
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

	public void SetCancel(bool cancel)
	{
		if (!ProtoPoolBase.CheckDefault(cancel))
		{
			this.cancel = cancel;
		}
	}

	public bool ShouldSerializeCancel()
	{
		return __pbn__cancel.HasValue;
	}

	public void ResetCancel()
	{
		__pbn__cancel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTeamId();
		ResetCancel();
	}
}
