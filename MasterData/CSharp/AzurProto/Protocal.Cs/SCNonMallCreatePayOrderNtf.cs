using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCNonMallCreatePayOrderNtf : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__errcode;

	private ulong? __pbn__orderId;

	private uint? __pbn__purchaseSdkId;

	private string __pbn__purchaseSdkItem;

	private string __pbn__callbackUrl;

	private string __pbn__orderSign;

	private string __pbn__extInfo;

	private uint? __pbn__buyCount;

	[ProtoMember(1, Name = "errcode")]
	public uint errcode
	{
		get
		{
			return __pbn__errcode.GetValueOrDefault();
		}
		set
		{
			__pbn__errcode = value;
		}
	}

	[ProtoMember(2, Name = "order_id")]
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

	[ProtoMember(3, Name = "purchase_sdk_id")]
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

	[ProtoMember(4, Name = "purchase_sdk_item")]
	[DefaultValue("")]
	public string purchaseSdkItem
	{
		get
		{
			return __pbn__purchaseSdkItem ?? "";
		}
		set
		{
			__pbn__purchaseSdkItem = value;
		}
	}

	[ProtoMember(5, Name = "callback_url")]
	[DefaultValue("")]
	public string callbackUrl
	{
		get
		{
			return __pbn__callbackUrl ?? "";
		}
		set
		{
			__pbn__callbackUrl = value;
		}
	}

	[ProtoMember(6, Name = "order_sign")]
	[DefaultValue("")]
	public string orderSign
	{
		get
		{
			return __pbn__orderSign ?? "";
		}
		set
		{
			__pbn__orderSign = value;
		}
	}

	[ProtoMember(7, Name = "ext_info")]
	[DefaultValue("")]
	public string extInfo
	{
		get
		{
			return __pbn__extInfo ?? "";
		}
		set
		{
			__pbn__extInfo = value;
		}
	}

	[ProtoMember(8, Name = "buy_count")]
	public uint buyCount
	{
		get
		{
			return __pbn__buyCount.GetValueOrDefault();
		}
		set
		{
			__pbn__buyCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetErrcode(uint errcode)
	{
		if (!ProtoPoolBase.CheckDefault(errcode))
		{
			this.errcode = errcode;
		}
	}

	public bool ShouldSerializeErrcode()
	{
		return __pbn__errcode.HasValue;
	}

	public void ResetErrcode()
	{
		__pbn__errcode = null;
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

	public void SetPurchaseSdkItem(string purchaseSdkItem)
	{
		if (!ProtoPoolBase.CheckDefault(purchaseSdkItem))
		{
			this.purchaseSdkItem = purchaseSdkItem;
		}
	}

	public bool ShouldSerializePurchaseSdkItem()
	{
		return __pbn__purchaseSdkItem != null;
	}

	public void ResetPurchaseSdkItem()
	{
		__pbn__purchaseSdkItem = null;
	}

	public void SetCallbackUrl(string callbackUrl)
	{
		if (!ProtoPoolBase.CheckDefault(callbackUrl))
		{
			this.callbackUrl = callbackUrl;
		}
	}

	public bool ShouldSerializeCallbackUrl()
	{
		return __pbn__callbackUrl != null;
	}

	public void ResetCallbackUrl()
	{
		__pbn__callbackUrl = null;
	}

	public void SetOrderSign(string orderSign)
	{
		if (!ProtoPoolBase.CheckDefault(orderSign))
		{
			this.orderSign = orderSign;
		}
	}

	public bool ShouldSerializeOrderSign()
	{
		return __pbn__orderSign != null;
	}

	public void ResetOrderSign()
	{
		__pbn__orderSign = null;
	}

	public void SetExtInfo(string extInfo)
	{
		if (!ProtoPoolBase.CheckDefault(extInfo))
		{
			this.extInfo = extInfo;
		}
	}

	public bool ShouldSerializeExtInfo()
	{
		return __pbn__extInfo != null;
	}

	public void ResetExtInfo()
	{
		__pbn__extInfo = null;
	}

	public void SetBuyCount(uint buyCount)
	{
		if (!ProtoPoolBase.CheckDefault(buyCount))
		{
			this.buyCount = buyCount;
		}
	}

	public bool ShouldSerializeBuyCount()
	{
		return __pbn__buyCount.HasValue;
	}

	public void ResetBuyCount()
	{
		__pbn__buyCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetErrcode();
		ResetOrderId();
		ResetPurchaseSdkId();
		ResetPurchaseSdkItem();
		ResetCallbackUrl();
		ResetOrderSign();
		ResetExtInfo();
		ResetBuyCount();
	}
}
