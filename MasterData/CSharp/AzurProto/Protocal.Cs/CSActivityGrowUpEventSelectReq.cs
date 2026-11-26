using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSActivityGrowUpEventSelectReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__eventId;

	private uint? __pbn__optionalId;

	[ProtoMember(1, Name = "activity_id")]
	public uint activityId
	{
		get
		{
			return __pbn__activityId.GetValueOrDefault();
		}
		set
		{
			__pbn__activityId = value;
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

	[ProtoMember(3, Name = "optional_id")]
	public uint optionalId
	{
		get
		{
			return __pbn__optionalId.GetValueOrDefault();
		}
		set
		{
			__pbn__optionalId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivityId(uint activityId)
	{
		if (!ProtoPoolBase.CheckDefault(activityId))
		{
			this.activityId = activityId;
		}
	}

	public bool ShouldSerializeActivityId()
	{
		return __pbn__activityId.HasValue;
	}

	public void ResetActivityId()
	{
		__pbn__activityId = null;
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

	public void SetOptionalId(uint optionalId)
	{
		if (!ProtoPoolBase.CheckDefault(optionalId))
		{
			this.optionalId = optionalId;
		}
	}

	public bool ShouldSerializeOptionalId()
	{
		return __pbn__optionalId.HasValue;
	}

	public void ResetOptionalId()
	{
		__pbn__optionalId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetEventId();
		ResetOptionalId();
	}
}
