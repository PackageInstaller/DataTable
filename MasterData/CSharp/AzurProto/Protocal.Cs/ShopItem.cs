using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ShopItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__slotId;

	private uint? __pbn__goodsId;

	private uint? __pbn__shopStoreNum;

	private uint? __pbn__buyTimes;

	private uint? __pbn__deadTime;

	private uint? __pbn__beginTime;

	private uint? __pbn__endTime;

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

	[ProtoMember(2, Name = "goods_id")]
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

	[ProtoMember(3, Name = "shop_store_num")]
	public uint shopStoreNum
	{
		get
		{
			return __pbn__shopStoreNum.GetValueOrDefault();
		}
		set
		{
			__pbn__shopStoreNum = value;
		}
	}

	[ProtoMember(4, Name = "buy_times")]
	public uint buyTimes
	{
		get
		{
			return __pbn__buyTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__buyTimes = value;
		}
	}

	[ProtoMember(5, Name = "dead_time")]
	public uint deadTime
	{
		get
		{
			return __pbn__deadTime.GetValueOrDefault();
		}
		set
		{
			__pbn__deadTime = value;
		}
	}

	[ProtoMember(6, Name = "unlock_progress")]
	public uint[] unlockProgresses { get; set; }

	[ProtoMember(7, Name = "begin_time")]
	public uint beginTime
	{
		get
		{
			return __pbn__beginTime.GetValueOrDefault();
		}
		set
		{
			__pbn__beginTime = value;
		}
	}

	[ProtoMember(8, Name = "end_time")]
	public uint endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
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

	public void SetShopStoreNum(uint shopStoreNum)
	{
		if (!ProtoPoolBase.CheckDefault(shopStoreNum))
		{
			this.shopStoreNum = shopStoreNum;
		}
	}

	public bool ShouldSerializeShopStoreNum()
	{
		return __pbn__shopStoreNum.HasValue;
	}

	public void ResetShopStoreNum()
	{
		__pbn__shopStoreNum = null;
	}

	public void SetBuyTimes(uint buyTimes)
	{
		if (!ProtoPoolBase.CheckDefault(buyTimes))
		{
			this.buyTimes = buyTimes;
		}
	}

	public bool ShouldSerializeBuyTimes()
	{
		return __pbn__buyTimes.HasValue;
	}

	public void ResetBuyTimes()
	{
		__pbn__buyTimes = null;
	}

	public void SetDeadTime(uint deadTime)
	{
		if (!ProtoPoolBase.CheckDefault(deadTime))
		{
			this.deadTime = deadTime;
		}
	}

	public bool ShouldSerializeDeadTime()
	{
		return __pbn__deadTime.HasValue;
	}

	public void ResetDeadTime()
	{
		__pbn__deadTime = null;
	}

	public void SetBeginTime(uint beginTime)
	{
		if (!ProtoPoolBase.CheckDefault(beginTime))
		{
			this.beginTime = beginTime;
		}
	}

	public bool ShouldSerializeBeginTime()
	{
		return __pbn__beginTime.HasValue;
	}

	public void ResetBeginTime()
	{
		__pbn__beginTime = null;
	}

	public void SetEndTime(uint endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSlotId();
		ResetGoodsId();
		ResetShopStoreNum();
		ResetBuyTimes();
		ResetDeadTime();
		unlockProgresses = null;
		ResetBeginTime();
		ResetEndTime();
	}
}
