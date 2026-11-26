using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EventState : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eventId;

	private uint? __pbn__event_state;

	[ProtoMember(1, Name = "event_id")]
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

	[ProtoMember(2)]
	public uint event_state
	{
		get
		{
			return __pbn__event_state.GetValueOrDefault();
		}
		set
		{
			__pbn__event_state = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetEvent_state(uint event_state)
	{
		if (!ProtoPoolBase.CheckDefault(event_state))
		{
			this.event_state = event_state;
		}
	}

	public bool ShouldSerializeEvent_state()
	{
		return __pbn__event_state.HasValue;
	}

	public void ResetEvent_state()
	{
		__pbn__event_state = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEventId();
		ResetEvent_state();
	}
}
