using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSNonMallCreatePayOrder : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__purchaseSdkId;

	private uint? __pbn__buyCount;

	private string __pbn__productId;

	private string __pbn__amount;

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

	[ProtoMember(2, Name = "buy_count")]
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

	[ProtoMember(3, Name = "product_id")]
	[DefaultValue("")]
	public string productId
	{
		get
		{
			return __pbn__productId ?? "";
		}
		set
		{
			__pbn__productId = value;
		}
	}

	[ProtoMember(4, Name = "amount")]
	[DefaultValue("")]
	public string amount
	{
		get
		{
			return __pbn__amount ?? "";
		}
		set
		{
			__pbn__amount = value;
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

	public void SetProductId(string productId)
	{
		if (!ProtoPoolBase.CheckDefault(productId))
		{
			this.productId = productId;
		}
	}

	public bool ShouldSerializeProductId()
	{
		return __pbn__productId != null;
	}

	public void ResetProductId()
	{
		__pbn__productId = null;
	}

	public void SetAmount(string amount)
	{
		if (!ProtoPoolBase.CheckDefault(amount))
		{
			this.amount = amount;
		}
	}

	public bool ShouldSerializeAmount()
	{
		return __pbn__amount != null;
	}

	public void ResetAmount()
	{
		__pbn__amount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPurchaseSdkId();
		ResetBuyCount();
		ResetProductId();
		ResetAmount();
	}
}
