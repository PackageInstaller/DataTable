using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSSyncMatchTeamData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__reason;

	[ProtoMember(1, Name = "team")]
	public MatchTeamData team { get; set; }

	[ProtoMember(2, Name = "reason")]
	public uint reason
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

	public void SetReason(uint reason)
	{
		if (!ProtoPoolBase.CheckDefault(reason))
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
		if (team != null)
		{
			ProtoFactory.Recycle(team);
			team = null;
		}
		ResetReason();
	}
}
