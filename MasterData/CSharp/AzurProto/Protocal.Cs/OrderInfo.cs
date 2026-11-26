using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class OrderInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__cpTradeNo;

	private uint? __pbn__playerId;

	private int? __pbn__totalFee;

	private byte[] __pbn__currencyType;

	private uint? __pbn__productId;

	private byte[] __pbn__createTime;

	private uint? __pbn__tradeTime;

	private byte[] __pbn__isTestOrder;

	private uint? __pbn__channelType;

	private byte[] __pbn__channelTradeNo;

	private byte[] __pbn__channel;

	private uint? __pbn__diamonds;

	private uint? __pbn__finalDiamonds;

	private bool? __pbn__isDouble;

	private uint? __pbn__slotId;

	[ProtoMember(1, Name = "cp_trade_no")]
	public byte[] cpTradeNo
	{
		get
		{
			return __pbn__cpTradeNo;
		}
		set
		{
			__pbn__cpTradeNo = value;
		}
	}

	[ProtoMember(2, Name = "player_id")]
	public uint playerId
	{
		get
		{
			return __pbn__playerId.GetValueOrDefault();
		}
		set
		{
			__pbn__playerId = value;
		}
	}

	[ProtoMember(3, Name = "total_fee")]
	public int totalFee
	{
		get
		{
			return __pbn__totalFee.GetValueOrDefault();
		}
		set
		{
			__pbn__totalFee = value;
		}
	}

	[ProtoMember(4, Name = "currency_type")]
	public byte[] currencyType
	{
		get
		{
			return __pbn__currencyType;
		}
		set
		{
			__pbn__currencyType = value;
		}
	}

	[ProtoMember(5, Name = "product_id")]
	public uint productId
	{
		get
		{
			return __pbn__productId.GetValueOrDefault();
		}
		set
		{
			__pbn__productId = value;
		}
	}

	[ProtoMember(6, Name = "create_time")]
	public byte[] createTime
	{
		get
		{
			return __pbn__createTime;
		}
		set
		{
			__pbn__createTime = value;
		}
	}

	[ProtoMember(7, Name = "trade_time")]
	public uint tradeTime
	{
		get
		{
			return __pbn__tradeTime.GetValueOrDefault();
		}
		set
		{
			__pbn__tradeTime = value;
		}
	}

	[ProtoMember(8, Name = "is_test_order")]
	public byte[] isTestOrder
	{
		get
		{
			return __pbn__isTestOrder;
		}
		set
		{
			__pbn__isTestOrder = value;
		}
	}

	[ProtoMember(9, Name = "channel_type")]
	public uint channelType
	{
		get
		{
			return __pbn__channelType.GetValueOrDefault();
		}
		set
		{
			__pbn__channelType = value;
		}
	}

	[ProtoMember(10, Name = "channel_trade_no")]
	public byte[] channelTradeNo
	{
		get
		{
			return __pbn__channelTradeNo;
		}
		set
		{
			__pbn__channelTradeNo = value;
		}
	}

	[ProtoMember(11, Name = "channel")]
	public byte[] channel
	{
		get
		{
			return __pbn__channel;
		}
		set
		{
			__pbn__channel = value;
		}
	}

	[ProtoMember(12, Name = "diamonds")]
	public uint diamonds
	{
		get
		{
			return __pbn__diamonds.GetValueOrDefault();
		}
		set
		{
			__pbn__diamonds = value;
		}
	}

	[ProtoMember(13, Name = "final_diamonds")]
	public uint finalDiamonds
	{
		get
		{
			return __pbn__finalDiamonds.GetValueOrDefault();
		}
		set
		{
			__pbn__finalDiamonds = value;
		}
	}

	[ProtoMember(14, Name = "is_double")]
	public bool isDouble
	{
		get
		{
			return __pbn__isDouble == true;
		}
		set
		{
			__pbn__isDouble = value;
		}
	}

	[ProtoMember(15, Name = "slot_id")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCpTradeNo(byte[] cpTradeNo)
	{
		if (!ProtoPoolBase.CheckDefault(cpTradeNo))
		{
			this.cpTradeNo = cpTradeNo;
		}
	}

	public bool ShouldSerializeCpTradeNo()
	{
		return __pbn__cpTradeNo != null;
	}

	public void ResetCpTradeNo()
	{
		__pbn__cpTradeNo = null;
	}

	public void SetPlayerId(uint playerId)
	{
		if (!ProtoPoolBase.CheckDefault(playerId))
		{
			this.playerId = playerId;
		}
	}

	public bool ShouldSerializePlayerId()
	{
		return __pbn__playerId.HasValue;
	}

	public void ResetPlayerId()
	{
		__pbn__playerId = null;
	}

	public void SetTotalFee(int totalFee)
	{
		if (!ProtoPoolBase.CheckDefault(totalFee))
		{
			this.totalFee = totalFee;
		}
	}

	public bool ShouldSerializeTotalFee()
	{
		return __pbn__totalFee.HasValue;
	}

	public void ResetTotalFee()
	{
		__pbn__totalFee = null;
	}

	public void SetCurrencyType(byte[] currencyType)
	{
		if (!ProtoPoolBase.CheckDefault(currencyType))
		{
			this.currencyType = currencyType;
		}
	}

	public bool ShouldSerializeCurrencyType()
	{
		return __pbn__currencyType != null;
	}

	public void ResetCurrencyType()
	{
		__pbn__currencyType = null;
	}

	public void SetProductId(uint productId)
	{
		if (!ProtoPoolBase.CheckDefault(productId))
		{
			this.productId = productId;
		}
	}

	public bool ShouldSerializeProductId()
	{
		return __pbn__productId.HasValue;
	}

	public void ResetProductId()
	{
		__pbn__productId = null;
	}

	public void SetCreateTime(byte[] createTime)
	{
		if (!ProtoPoolBase.CheckDefault(createTime))
		{
			this.createTime = createTime;
		}
	}

	public bool ShouldSerializeCreateTime()
	{
		return __pbn__createTime != null;
	}

	public void ResetCreateTime()
	{
		__pbn__createTime = null;
	}

	public void SetTradeTime(uint tradeTime)
	{
		if (!ProtoPoolBase.CheckDefault(tradeTime))
		{
			this.tradeTime = tradeTime;
		}
	}

	public bool ShouldSerializeTradeTime()
	{
		return __pbn__tradeTime.HasValue;
	}

	public void ResetTradeTime()
	{
		__pbn__tradeTime = null;
	}

	public void SetIsTestOrder(byte[] isTestOrder)
	{
		if (!ProtoPoolBase.CheckDefault(isTestOrder))
		{
			this.isTestOrder = isTestOrder;
		}
	}

	public bool ShouldSerializeIsTestOrder()
	{
		return __pbn__isTestOrder != null;
	}

	public void ResetIsTestOrder()
	{
		__pbn__isTestOrder = null;
	}

	public void SetChannelType(uint channelType)
	{
		if (!ProtoPoolBase.CheckDefault(channelType))
		{
			this.channelType = channelType;
		}
	}

	public bool ShouldSerializeChannelType()
	{
		return __pbn__channelType.HasValue;
	}

	public void ResetChannelType()
	{
		__pbn__channelType = null;
	}

	public void SetChannelTradeNo(byte[] channelTradeNo)
	{
		if (!ProtoPoolBase.CheckDefault(channelTradeNo))
		{
			this.channelTradeNo = channelTradeNo;
		}
	}

	public bool ShouldSerializeChannelTradeNo()
	{
		return __pbn__channelTradeNo != null;
	}

	public void ResetChannelTradeNo()
	{
		__pbn__channelTradeNo = null;
	}

	public void SetChannel(byte[] channel)
	{
		if (!ProtoPoolBase.CheckDefault(channel))
		{
			this.channel = channel;
		}
	}

	public bool ShouldSerializeChannel()
	{
		return __pbn__channel != null;
	}

	public void ResetChannel()
	{
		__pbn__channel = null;
	}

	public void SetDiamonds(uint diamonds)
	{
		if (!ProtoPoolBase.CheckDefault(diamonds))
		{
			this.diamonds = diamonds;
		}
	}

	public bool ShouldSerializeDiamonds()
	{
		return __pbn__diamonds.HasValue;
	}

	public void ResetDiamonds()
	{
		__pbn__diamonds = null;
	}

	public void SetFinalDiamonds(uint finalDiamonds)
	{
		if (!ProtoPoolBase.CheckDefault(finalDiamonds))
		{
			this.finalDiamonds = finalDiamonds;
		}
	}

	public bool ShouldSerializeFinalDiamonds()
	{
		return __pbn__finalDiamonds.HasValue;
	}

	public void ResetFinalDiamonds()
	{
		__pbn__finalDiamonds = null;
	}

	public void SetIsDouble(bool isDouble)
	{
		if (!ProtoPoolBase.CheckDefault(isDouble))
		{
			this.isDouble = isDouble;
		}
	}

	public bool ShouldSerializeIsDouble()
	{
		return __pbn__isDouble.HasValue;
	}

	public void ResetIsDouble()
	{
		__pbn__isDouble = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCpTradeNo();
		ResetPlayerId();
		ResetTotalFee();
		ResetCurrencyType();
		ResetProductId();
		ResetCreateTime();
		ResetTradeTime();
		ResetIsTestOrder();
		ResetChannelType();
		ResetChannelTradeNo();
		ResetChannel();
		ResetDiamonds();
		ResetFinalDiamonds();
		ResetIsDouble();
		ResetSlotId();
	}
}
