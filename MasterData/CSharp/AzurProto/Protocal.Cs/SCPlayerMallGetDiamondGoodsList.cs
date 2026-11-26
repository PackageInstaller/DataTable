using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerMallGetDiamondGoodsList : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__diamondShopId;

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

	[ProtoMember(2, Name = "diamond_goods_list")]
	public List<PlayerMallGoods> diamondGoodsLists { get; } = new List<PlayerMallGoods>();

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDiamondShopId();
		foreach (PlayerMallGoods diamondGoodsList in diamondGoodsLists)
		{
			if (diamondGoodsList != null)
			{
				ProtoFactory.Recycle(diamondGoodsList);
			}
		}
		diamondGoodsLists.Clear();
	}
}
