using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSShopBuyItems : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__shopId;

	private uint? __pbn__sign;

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

	[ProtoMember(2, Name = "items")]
	public List<ShopBuyItem> items { get; } = new List<ShopBuyItem>();

	[ProtoMember(3, Name = "sign")]
	public uint sign
	{
		get
		{
			return __pbn__sign.GetValueOrDefault();
		}
		set
		{
			__pbn__sign = value;
		}
	}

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

	public void SetSign(uint sign)
	{
		if (!ProtoPoolBase.CheckDefault(sign))
		{
			this.sign = sign;
		}
	}

	public bool ShouldSerializeSign()
	{
		return __pbn__sign.HasValue;
	}

	public void ResetSign()
	{
		__pbn__sign = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetShopId();
		foreach (ShopBuyItem item in items)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		items.Clear();
		ResetSign();
	}
}
