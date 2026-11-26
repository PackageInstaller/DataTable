using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ShopInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__shopId;

	private uint? __pbn__beginTime;

	private uint? __pbn__endTime;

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

	[ProtoMember(2, Name = "shop_items")]
	public List<ShopItem> shopItems { get; } = new List<ShopItem>();

	[ProtoMember(4, Name = "begin_time")]
	public uint beginTime
	{
		get
		{
			return __pbn__beginTime.GetValueOrDefault();
		}
		set
		{
			__pbn__beginTime = value;
		}
	}

	[ProtoMember(5, Name = "end_time")]
	public uint endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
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

	public void SetBeginTime(uint beginTime)
	{
		if (!ProtoPoolBase.CheckDefault(beginTime))
		{
			this.beginTime = beginTime;
		}
	}

	public bool ShouldSerializeBeginTime()
	{
		return __pbn__beginTime.HasValue;
	}

	public void ResetBeginTime()
	{
		__pbn__beginTime = null;
	}

	public void SetEndTime(uint endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetShopId();
		foreach (ShopItem shopItem in shopItems)
		{
			if (shopItem != null)
			{
				ProtoFactory.Recycle(shopItem);
			}
		}
		shopItems.Clear();
		ResetBeginTime();
		ResetEndTime();
	}
}
