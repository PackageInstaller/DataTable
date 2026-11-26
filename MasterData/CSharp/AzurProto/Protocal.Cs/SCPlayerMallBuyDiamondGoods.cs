using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerMallBuyDiamondGoods : ProtoPoolBase, IExtensible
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

	[ProtoMember(2, Name = "diamond_goods")]
	public PlayerMallGoods diamondGoods { get; set; }

	[ProtoMember(3, Name = "diamond_rewards")]
	public Rewards diamondRewards { get; set; }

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
		if (diamondGoods != null)
		{
			ProtoFactory.Recycle(diamondGoods);
			diamondGoods = null;
		}
		if (diamondRewards != null)
		{
			ProtoFactory.Recycle(diamondRewards);
			diamondRewards = null;
		}
	}
}
