using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AnnivClientEvent : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private AnnivClientEventId? __pbn__eventId;

	private ulong? __pbn__entityId;

	private long? __pbn__value;

	private string __pbn__strValue;

	[ProtoMember(1, Name = "event_id")]
	[DefaultValue(AnnivClientEventId.AnnivClientEventIdNone)]
	public AnnivClientEventId eventId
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

	[ProtoMember(2, Name = "entity_id")]
	public ulong entityId
	{
		get
		{
			return __pbn__entityId.GetValueOrDefault();
		}
		set
		{
			__pbn__entityId = value;
		}
	}

	[ProtoMember(3, Name = "value")]
	public long value
	{
		get
		{
			return __pbn__value.GetValueOrDefault();
		}
		set
		{
			__pbn__value = value;
		}
	}

	[ProtoMember(4, Name = "str_value")]
	[DefaultValue("")]
	public string strValue
	{
		get
		{
			return __pbn__strValue ?? "";
		}
		set
		{
			__pbn__strValue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetEventId(AnnivClientEventId eventId)
	{
		if (!ProtoPoolBase.CheckDefault(in eventId))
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

	public void SetEntityId(ulong entityId)
	{
		if (!ProtoPoolBase.CheckDefault(entityId))
		{
			this.entityId = entityId;
		}
	}

	public bool ShouldSerializeEntityId()
	{
		return __pbn__entityId.HasValue;
	}

	public void ResetEntityId()
	{
		__pbn__entityId = null;
	}

	public void SetValue(long value)
	{
		if (!ProtoPoolBase.CheckDefault(value))
		{
			this.value = value;
		}
	}

	public bool ShouldSerializeValue()
	{
		return __pbn__value.HasValue;
	}

	public void ResetValue()
	{
		__pbn__value = null;
	}

	public void SetStrValue(string strValue)
	{
		if (!ProtoPoolBase.CheckDefault(strValue))
		{
			this.strValue = strValue;
		}
	}

	public bool ShouldSerializeStrValue()
	{
		return __pbn__strValue != null;
	}

	public void ResetStrValue()
	{
		__pbn__strValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEventId();
		ResetEntityId();
		ResetValue();
		ResetStrValue();
	}
}
