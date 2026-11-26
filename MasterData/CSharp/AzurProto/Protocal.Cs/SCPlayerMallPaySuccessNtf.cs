using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerMallPaySuccessNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__payShopId;

	private uint? __pbn__payGoodsId;

	private bool? __pbn__isOversold;

	private ulong? __pbn__orderId;

	private uint? __pbn__sendType;

	[ProtoMember(1, Name = "pay_shop_id")]
	public uint payShopId
	{
		get
		{
			return __pbn__payShopId.GetValueOrDefault();
		}
		set
		{
			__pbn__payShopId = value;
		}
	}

	[ProtoMember(2, Name = "pay_goods_id")]
	public uint payGoodsId
	{
		get
		{
			return __pbn__payGoodsId.GetValueOrDefault();
		}
		set
		{
			__pbn__payGoodsId = value;
		}
	}

	[ProtoMember(3, Name = "pay_rewards")]
	public Rewards payRewards { get; set; }

	[ProtoMember(4, Name = "is_oversold")]
	public bool isOversold
	{
		get
		{
			return __pbn__isOversold == true;
		}
		set
		{
			__pbn__isOversold = value;
		}
	}

	[ProtoMember(5, Name = "order_id")]
	public ulong orderId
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

	[ProtoMember(6, Name = "send_type")]
	public uint sendType
	{
		get
		{
			return __pbn__sendType.GetValueOrDefault();
		}
		set
		{
			__pbn__sendType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPayShopId(uint payShopId)
	{
		if (!ProtoPoolBase.CheckDefault(payShopId))
		{
			this.payShopId = payShopId;
		}
	}

	public bool ShouldSerializePayShopId()
	{
		return __pbn__payShopId.HasValue;
	}

	public void ResetPayShopId()
	{
		__pbn__payShopId = null;
	}

	public void SetPayGoodsId(uint payGoodsId)
	{
		if (!ProtoPoolBase.CheckDefault(payGoodsId))
		{
			this.payGoodsId = payGoodsId;
		}
	}

	public bool ShouldSerializePayGoodsId()
	{
		return __pbn__payGoodsId.HasValue;
	}

	public void ResetPayGoodsId()
	{
		__pbn__payGoodsId = null;
	}

	public void SetIsOversold(bool isOversold)
	{
		if (!ProtoPoolBase.CheckDefault(isOversold))
		{
			this.isOversold = isOversold;
		}
	}

	public bool ShouldSerializeIsOversold()
	{
		return __pbn__isOversold.HasValue;
	}

	public void ResetIsOversold()
	{
		__pbn__isOversold = null;
	}

	public void SetOrderId(ulong orderId)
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

	public void SetSendType(uint sendType)
	{
		if (!ProtoPoolBase.CheckDefault(sendType))
		{
			this.sendType = sendType;
		}
	}

	public bool ShouldSerializeSendType()
	{
		return __pbn__sendType.HasValue;
	}

	public void ResetSendType()
	{
		__pbn__sendType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPayShopId();
		ResetPayGoodsId();
		if (payRewards != null)
		{
			ProtoFactory.Recycle(payRewards);
			payRewards = null;
		}
		ResetIsOversold();
		ResetOrderId();
		ResetSendType();
	}
}
