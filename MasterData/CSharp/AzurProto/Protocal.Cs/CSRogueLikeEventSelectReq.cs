using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSRogueLikeEventSelectReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__gatherId;

	private uint? __pbn__eventId;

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

	[ProtoMember(2, Name = "event_id")]
	public uint eventId
	{
		get
		{
			return __pbn__eventId.GetValueOrDefault();
		}
		set
		{
			__pbn__eventId = value;
		}
	}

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

	public void SetEventId(uint eventId)
	{
		if (!ProtoPoolBase.CheckDefault(eventId))
		{
			this.eventId = eventId;
		}
	}

	public bool ShouldSerializeEventId()
	{
		return __pbn__eventId.HasValue;
	}

	public void ResetEventId()
	{
		__pbn__eventId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGatherId();
		ResetEventId();
	}
}
