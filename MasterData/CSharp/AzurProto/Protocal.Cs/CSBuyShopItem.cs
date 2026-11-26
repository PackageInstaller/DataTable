using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSBuyShopItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__slotId;

	private uint? __pbn__times;

	private uint? __pbn__sign;

	[ProtoMember(1, Name = "slot_id")]
	public uint slotId
	{
		get
		{
			return __pbn__slotId.GetValueOrDefault();
		}
		set
		{
			__pbn__slotId = value;
		}
	}

	[ProtoMember(2, Name = "times")]
	public uint times
	{
		get
		{
			return __pbn__times.GetValueOrDefault();
		}
		set
		{
			__pbn__times = value;
		}
	}

	[ProtoMember(3, Name = "sign")]
	public uint sign
	{
		get
		{
			return __pbn__sign.GetValueOrDefault();
		}
		set
		{
			__pbn__sign = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSlotId(uint slotId)
	{
		if (!ProtoPoolBase.CheckDefault(slotId))
		{
			this.slotId = slotId;
		}
	}

	public bool ShouldSerializeSlotId()
	{
		return __pbn__slotId.HasValue;
	}

	public void ResetSlotId()
	{
		__pbn__slotId = null;
	}

	public void SetTimes(uint times)
	{
		if (!ProtoPoolBase.CheckDefault(times))
		{
			this.times = times;
		}
	}

	public bool ShouldSerializeTimes()
	{
		return __pbn__times.HasValue;
	}

	public void ResetTimes()
	{
		__pbn__times = null;
	}

	public void SetSign(uint sign)
	{
		if (!ProtoPoolBase.CheckDefault(sign))
		{
			this.sign = sign;
		}
	}

	public bool ShouldSerializeSign()
	{
		return __pbn__sign.HasValue;
	}

	public void ResetSign()
	{
		__pbn__sign = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSlotId();
		ResetTimes();
		ResetSign();
	}
}
