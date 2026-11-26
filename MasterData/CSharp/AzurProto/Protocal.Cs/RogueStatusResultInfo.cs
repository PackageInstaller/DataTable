using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueStatusResultInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eventId;

	private RogueDungeonState? __pbn__eventType;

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

	[ProtoMember(2, Name = "event_type")]
	[DefaultValue(RogueDungeonState.RdsNone)]
	public RogueDungeonState eventType
	{
		get
		{
			return __pbn__eventType.GetValueOrDefault();
		}
		set
		{
			__pbn__eventType = value;
		}
	}

	[ProtoMember(3, Name = "choose_ids")]
	public uint[] chooseIds { get; set; }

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

	public void SetEventType(RogueDungeonState eventType)
	{
		if (!ProtoPoolBase.CheckDefault(in eventType))
		{
			this.eventType = eventType;
		}
	}

	public bool ShouldSerializeEventType()
	{
		return __pbn__eventType.HasValue;
	}

	public void ResetEventType()
	{
		__pbn__eventType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEventId();
		ResetEventType();
		chooseIds = null;
	}
}
