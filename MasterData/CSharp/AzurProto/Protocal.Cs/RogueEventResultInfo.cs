using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueEventResultInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__gatherId;

	[ProtoMember(1, Name = "gather_id")]
	public uint gatherId
	{
		get
		{
			return __pbn__gatherId.GetValueOrDefault();
		}
		set
		{
			__pbn__gatherId = value;
		}
	}

	[ProtoMember(2, Name = "event_ids")]
	public uint[] eventIds { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGatherId(uint gatherId)
	{
		if (!ProtoPoolBase.CheckDefault(gatherId))
		{
			this.gatherId = gatherId;
		}
	}

	public bool ShouldSerializeGatherId()
	{
		return __pbn__gatherId.HasValue;
	}

	public void ResetGatherId()
	{
		__pbn__gatherId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGatherId();
		eventIds = null;
	}
}
