using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SlotSatietyReduceInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__capacityId;

	private uint? __pbn__per;

	private uint? __pbn__remainder;

	[ProtoMember(1, Name = "capacity_id")]
	public uint capacityId
	{
		get
		{
			return __pbn__capacityId.GetValueOrDefault();
		}
		set
		{
			__pbn__capacityId = value;
		}
	}

	[ProtoMember(2, Name = "per")]
	public uint per
	{
		get
		{
			return __pbn__per.GetValueOrDefault();
		}
		set
		{
			__pbn__per = value;
		}
	}

	[ProtoMember(3, Name = "remainder")]
	public uint remainder
	{
		get
		{
			return __pbn__remainder.GetValueOrDefault();
		}
		set
		{
			__pbn__remainder = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCapacityId(uint capacityId)
	{
		if (!ProtoPoolBase.CheckDefault(capacityId))
		{
			this.capacityId = capacityId;
		}
	}

	public bool ShouldSerializeCapacityId()
	{
		return __pbn__capacityId.HasValue;
	}

	public void ResetCapacityId()
	{
		__pbn__capacityId = null;
	}

	public void SetPer(uint per)
	{
		if (!ProtoPoolBase.CheckDefault(per))
		{
			this.per = per;
		}
	}

	public bool ShouldSerializePer()
	{
		return __pbn__per.HasValue;
	}

	public void ResetPer()
	{
		__pbn__per = null;
	}

	public void SetRemainder(uint remainder)
	{
		if (!ProtoPoolBase.CheckDefault(remainder))
		{
			this.remainder = remainder;
		}
	}

	public bool ShouldSerializeRemainder()
	{
		return __pbn__remainder.HasValue;
	}

	public void ResetRemainder()
	{
		__pbn__remainder = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCapacityId();
		ResetPer();
		ResetRemainder();
	}
}
