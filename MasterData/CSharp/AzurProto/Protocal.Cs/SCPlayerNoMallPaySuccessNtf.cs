using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerNoMallPaySuccessNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__purchaseSdkId;

	private bool? __pbn__isOversold;

	private ulong? __pbn__orderId;

	private uint? __pbn__sendType;

	[ProtoMember(1, Name = "purchase_sdk_id")]
	public uint purchaseSdkId
	{
		get
		{
			return __pbn__purchaseSdkId.GetValueOrDefault();
		}
		set
		{
			__pbn__purchaseSdkId = value;
		}
	}

	[ProtoMember(2, Name = "is_oversold")]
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

	[ProtoMember(3, Name = "oversold_rewards")]
	public Rewards oversoldRewards { get; set; }

	[ProtoMember(4, Name = "order_id")]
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

	[ProtoMember(5, Name = "send_type")]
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

	public void SetPurchaseSdkId(uint purchaseSdkId)
	{
		if (!ProtoPoolBase.CheckDefault(purchaseSdkId))
		{
			this.purchaseSdkId = purchaseSdkId;
		}
	}

	public bool ShouldSerializePurchaseSdkId()
	{
		return __pbn__purchaseSdkId.HasValue;
	}

	public void ResetPurchaseSdkId()
	{
		__pbn__purchaseSdkId = null;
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
		ResetPurchaseSdkId();
		ResetIsOversold();
		if (oversoldRewards != null)
		{
			ProtoFactory.Recycle(oversoldRewards);
			oversoldRewards = null;
		}
		ResetOrderId();
		ResetSendType();
	}
}
