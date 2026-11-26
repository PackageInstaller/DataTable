using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCShopBuyItems : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__shopId;

	[ProtoMember(1, Name = "shop_id")]
	public uint shopId
	{
		get
		{
			return __pbn__shopId.GetValueOrDefault();
		}
		set
		{
			__pbn__shopId = value;
		}
	}

	[ProtoMember(2, Name = "rewards")]
	public List<Rewards> rewards { get; } = new List<Rewards>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetShopId(uint shopId)
	{
		if (!ProtoPoolBase.CheckDefault(shopId))
		{
			this.shopId = shopId;
		}
	}

	public bool ShouldSerializeShopId()
	{
		return __pbn__shopId.HasValue;
	}

	public void ResetShopId()
	{
		__pbn__shopId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetShopId();
		foreach (Rewards reward in rewards)
		{
			if (reward != null)
			{
				ProtoFactory.Recycle(reward);
			}
		}
		rewards.Clear();
	}
}
