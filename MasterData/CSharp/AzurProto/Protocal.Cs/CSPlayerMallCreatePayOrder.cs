using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlayerMallCreatePayOrder : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__payShopId;

	private uint? __pbn__payGoodsId;

	private uint? __pbn__buyCount;

	private string __pbn__productId;

	private string __pbn__amount;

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

	[ProtoMember(3, Name = "buy_count")]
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

	[ProtoMember(4, Name = "product_id")]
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

	[ProtoMember(5, Name = "amount")]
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
		ResetPayShopId();
		ResetPayGoodsId();
		ResetBuyCount();
		ResetProductId();
		ResetAmount();
	}
}
