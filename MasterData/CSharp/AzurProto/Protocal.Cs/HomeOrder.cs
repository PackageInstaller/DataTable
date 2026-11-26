using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeOrder : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__orderGuid;

	private uint? __pbn__orderId;

	private uint? __pbn__orderState;

	private uint? __pbn__eventId;

	private int? __pbn__updownValue;

	private uint? __pbn__orderType;

	[ProtoMember(1, Name = "order_guid")]
	public uint orderGuid
	{
		get
		{
			return __pbn__orderGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__orderGuid = value;
		}
	}

	[ProtoMember(2, Name = "order_id")]
	public uint orderId
	{
		get
		{
			return __pbn__orderId.GetValueOrDefault();
		}
		set
		{
			__pbn__orderId = value;
		}
	}

	[ProtoMember(3, Name = "order_state")]
	public uint orderState
	{
		get
		{
			return __pbn__orderState.GetValueOrDefault();
		}
		set
		{
			__pbn__orderState = value;
		}
	}

	[ProtoMember(4, Name = "event_id")]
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

	[ProtoMember(5, Name = "updown_value")]
	public int updownValue
	{
		get
		{
			return __pbn__updownValue.GetValueOrDefault();
		}
		set
		{
			__pbn__updownValue = value;
		}
	}

	[ProtoMember(6, Name = "order_type")]
	public uint orderType
	{
		get
		{
			return __pbn__orderType.GetValueOrDefault();
		}
		set
		{
			__pbn__orderType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOrderGuid(uint orderGuid)
	{
		if (!ProtoPoolBase.CheckDefault(orderGuid))
		{
			this.orderGuid = orderGuid;
		}
	}

	public bool ShouldSerializeOrderGuid()
	{
		return __pbn__orderGuid.HasValue;
	}

	public void ResetOrderGuid()
	{
		__pbn__orderGuid = null;
	}

	public void SetOrderId(uint orderId)
	{
		if (!ProtoPoolBase.CheckDefault(orderId))
		{
			this.orderId = orderId;
		}
	}

	public bool ShouldSerializeOrderId()
	{
		return __pbn__orderId.HasValue;
	}

	public void ResetOrderId()
	{
		__pbn__orderId = null;
	}

	public void SetOrderState(uint orderState)
	{
		if (!ProtoPoolBase.CheckDefault(orderState))
		{
			this.orderState = orderState;
		}
	}

	public bool ShouldSerializeOrderState()
	{
		return __pbn__orderState.HasValue;
	}

	public void ResetOrderState()
	{
		__pbn__orderState = null;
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

	public void SetUpdownValue(int updownValue)
	{
		if (!ProtoPoolBase.CheckDefault(updownValue))
		{
			this.updownValue = updownValue;
		}
	}

	public bool ShouldSerializeUpdownValue()
	{
		return __pbn__updownValue.HasValue;
	}

	public void ResetUpdownValue()
	{
		__pbn__updownValue = null;
	}

	public void SetOrderType(uint orderType)
	{
		if (!ProtoPoolBase.CheckDefault(orderType))
		{
			this.orderType = orderType;
		}
	}

	public bool ShouldSerializeOrderType()
	{
		return __pbn__orderType.HasValue;
	}

	public void ResetOrderType()
	{
		__pbn__orderType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOrderGuid();
		ResetOrderId();
		ResetOrderState();
		ResetEventId();
		ResetUpdownValue();
		ResetOrderType();
	}
}
