using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPlayerMallBuyPayGoods : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__payShopId;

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

	[ProtoMember(2, Name = "pay_goods")]
	public PlayerMallGoods payGoods { get; set; }

	[ProtoMember(3, Name = "pay_rewards")]
	public Rewards payRewards { get; set; }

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPayShopId();
		if (payGoods != null)
		{
			ProtoFactory.Recycle(payGoods);
			payGoods = null;
		}
		if (payRewards != null)
		{
			ProtoFactory.Recycle(payRewards);
			payRewards = null;
		}
	}
}
