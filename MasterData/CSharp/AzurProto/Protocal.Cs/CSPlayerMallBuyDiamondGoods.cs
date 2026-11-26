using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPlayerMallBuyDiamondGoods : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__diamondShopId;

	private uint? __pbn__diamondGoodsId;

	private uint? __pbn__buyCount;

	[ProtoMember(1, Name = "diamond_shop_id")]
	public uint diamondShopId
	{
		get
		{
			return __pbn__diamondShopId.GetValueOrDefault();
		}
		set
		{
			__pbn__diamondShopId = value;
		}
	}

	[ProtoMember(2, Name = "diamond_goods_id")]
	public uint diamondGoodsId
	{
		get
		{
			return __pbn__diamondGoodsId.GetValueOrDefault();
		}
		set
		{
			__pbn__diamondGoodsId = value;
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDiamondShopId(uint diamondShopId)
	{
		if (!ProtoPoolBase.CheckDefault(diamondShopId))
		{
			this.diamondShopId = diamondShopId;
		}
	}

	public bool ShouldSerializeDiamondShopId()
	{
		return __pbn__diamondShopId.HasValue;
	}

	public void ResetDiamondShopId()
	{
		__pbn__diamondShopId = null;
	}

	public void SetDiamondGoodsId(uint diamondGoodsId)
	{
		if (!ProtoPoolBase.CheckDefault(diamondGoodsId))
		{
			this.diamondGoodsId = diamondGoodsId;
		}
	}

	public bool ShouldSerializeDiamondGoodsId()
	{
		return __pbn__diamondGoodsId.HasValue;
	}

	public void ResetDiamondGoodsId()
	{
		__pbn__diamondGoodsId = null;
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
		ResetDiamondShopId();
		ResetDiamondGoodsId();
		ResetBuyCount();
	}
}
