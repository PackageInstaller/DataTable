using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerMallGoods : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private bool? __pbn__isPayGoods;

	private uint? __pbn__goodsId;

	private ulong? __pbn__beginTime;

	private ulong? __pbn__endTime;

	private uint? __pbn__currPurchaseNum;

	private ulong? __pbn__resetTime;

	private bool? __pbn__isAllCondDone;

	[ProtoMember(1, Name = "is_pay_goods")]
	public bool isPayGoods
	{
		get
		{
			return __pbn__isPayGoods == true;
		}
		set
		{
			__pbn__isPayGoods = value;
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

	[ProtoMember(3, Name = "begin_time")]
	public ulong beginTime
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

	[ProtoMember(4, Name = "end_time")]
	public ulong endTime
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

	[ProtoMember(5, Name = "curr_purchase_num")]
	public uint currPurchaseNum
	{
		get
		{
			return __pbn__currPurchaseNum.GetValueOrDefault();
		}
		set
		{
			__pbn__currPurchaseNum = value;
		}
	}

	[ProtoMember(6, Name = "reset_time")]
	public ulong resetTime
	{
		get
		{
			return __pbn__resetTime.GetValueOrDefault();
		}
		set
		{
			__pbn__resetTime = value;
		}
	}

	[ProtoMember(7, Name = "unlock_cond_id")]
	public uint[] unlockCondIds { get; set; }

	[ProtoMember(8, Name = "unlock_progress")]
	public uint[] unlockProgresses { get; set; }

	[ProtoMember(9, Name = "is_all_cond_done")]
	public bool isAllCondDone
	{
		get
		{
			return __pbn__isAllCondDone == true;
		}
		set
		{
			__pbn__isAllCondDone = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetIsPayGoods(bool isPayGoods)
	{
		if (!ProtoPoolBase.CheckDefault(isPayGoods))
		{
			this.isPayGoods = isPayGoods;
		}
	}

	public bool ShouldSerializeIsPayGoods()
	{
		return __pbn__isPayGoods.HasValue;
	}

	public void ResetIsPayGoods()
	{
		__pbn__isPayGoods = null;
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

	public void SetBeginTime(ulong beginTime)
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

	public void SetEndTime(ulong endTime)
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

	public void SetCurrPurchaseNum(uint currPurchaseNum)
	{
		if (!ProtoPoolBase.CheckDefault(currPurchaseNum))
		{
			this.currPurchaseNum = currPurchaseNum;
		}
	}

	public bool ShouldSerializeCurrPurchaseNum()
	{
		return __pbn__currPurchaseNum.HasValue;
	}

	public void ResetCurrPurchaseNum()
	{
		__pbn__currPurchaseNum = null;
	}

	public void SetResetTime(ulong resetTime)
	{
		if (!ProtoPoolBase.CheckDefault(resetTime))
		{
			this.resetTime = resetTime;
		}
	}

	public bool ShouldSerializeResetTime()
	{
		return __pbn__resetTime.HasValue;
	}

	public void ResetResetTime()
	{
		__pbn__resetTime = null;
	}

	public void SetIsAllCondDone(bool isAllCondDone)
	{
		if (!ProtoPoolBase.CheckDefault(isAllCondDone))
		{
			this.isAllCondDone = isAllCondDone;
		}
	}

	public bool ShouldSerializeIsAllCondDone()
	{
		return __pbn__isAllCondDone.HasValue;
	}

	public void ResetIsAllCondDone()
	{
		__pbn__isAllCondDone = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetIsPayGoods();
		ResetGoodsId();
		ResetBeginTime();
		ResetEndTime();
		ResetCurrPurchaseNum();
		ResetResetTime();
		unlockCondIds = null;
		unlockProgresses = null;
		ResetIsAllCondDone();
	}
}
