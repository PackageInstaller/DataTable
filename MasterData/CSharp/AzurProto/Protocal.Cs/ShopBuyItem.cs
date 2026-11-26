using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ShopBuyItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__slotId;

	private uint? __pbn__times;

	private uint? __pbn__goodsId;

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

	[ProtoMember(3, Name = "goods_id")]
	public uint goodsId
	{
		get
		{
			return __pbn__goodsId.GetValueOrDefault();
		}
		set
		{
			__pbn__goodsId = value;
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

	public void SetGoodsId(uint goodsId)
	{
		if (!ProtoPoolBase.CheckDefault(goodsId))
		{
			this.goodsId = goodsId;
		}
	}

	public bool ShouldSerializeGoodsId()
	{
		return __pbn__goodsId.HasValue;
	}

	public void ResetGoodsId()
	{
		__pbn__goodsId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSlotId();
		ResetTimes();
		ResetGoodsId();
	}
}
