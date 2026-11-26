using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SpecialProductInfos : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__productGuid;

	private uint? __pbn__extraGuid;

	private uint? __pbn__extraType;

	private uint? __pbn__designateItemId;

	private uint? __pbn__designateItemType;

	[ProtoMember(1, Name = "product_guid")]
	public uint productGuid
	{
		get
		{
			return __pbn__productGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__productGuid = value;
		}
	}

	[ProtoMember(2, Name = "extra_guid")]
	public uint extraGuid
	{
		get
		{
			return __pbn__extraGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__extraGuid = value;
		}
	}

	[ProtoMember(3, Name = "items")]
	public List<CommonItem> items { get; } = new List<CommonItem>();

	[ProtoMember(4, Name = "extra_type")]
	public uint extraType
	{
		get
		{
			return __pbn__extraType.GetValueOrDefault();
		}
		set
		{
			__pbn__extraType = value;
		}
	}

	[ProtoMember(5, Name = "designate_item_id")]
	public uint designateItemId
	{
		get
		{
			return __pbn__designateItemId.GetValueOrDefault();
		}
		set
		{
			__pbn__designateItemId = value;
		}
	}

	[ProtoMember(6, Name = "designate_cost")]
	public List<CommonItem> designateCosts { get; } = new List<CommonItem>();

	[ProtoMember(7, Name = "product_infos")]
	public List<CookProduct> productInfos { get; } = new List<CookProduct>();

	[ProtoMember(8, Name = "designate_item_type")]
	public uint designateItemType
	{
		get
		{
			return __pbn__designateItemType.GetValueOrDefault();
		}
		set
		{
			__pbn__designateItemType = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetProductGuid(uint productGuid)
	{
		if (!ProtoPoolBase.CheckDefault(productGuid))
		{
			this.productGuid = productGuid;
		}
	}

	public bool ShouldSerializeProductGuid()
	{
		return __pbn__productGuid.HasValue;
	}

	public void ResetProductGuid()
	{
		__pbn__productGuid = null;
	}

	public void SetExtraGuid(uint extraGuid)
	{
		if (!ProtoPoolBase.CheckDefault(extraGuid))
		{
			this.extraGuid = extraGuid;
		}
	}

	public bool ShouldSerializeExtraGuid()
	{
		return __pbn__extraGuid.HasValue;
	}

	public void ResetExtraGuid()
	{
		__pbn__extraGuid = null;
	}

	public void SetExtraType(uint extraType)
	{
		if (!ProtoPoolBase.CheckDefault(extraType))
		{
			this.extraType = extraType;
		}
	}

	public bool ShouldSerializeExtraType()
	{
		return __pbn__extraType.HasValue;
	}

	public void ResetExtraType()
	{
		__pbn__extraType = null;
	}

	public void SetDesignateItemId(uint designateItemId)
	{
		if (!ProtoPoolBase.CheckDefault(designateItemId))
		{
			this.designateItemId = designateItemId;
		}
	}

	public bool ShouldSerializeDesignateItemId()
	{
		return __pbn__designateItemId.HasValue;
	}

	public void ResetDesignateItemId()
	{
		__pbn__designateItemId = null;
	}

	public void SetDesignateItemType(uint designateItemType)
	{
		if (!ProtoPoolBase.CheckDefault(designateItemType))
		{
			this.designateItemType = designateItemType;
		}
	}

	public bool ShouldSerializeDesignateItemType()
	{
		return __pbn__designateItemType.HasValue;
	}

	public void ResetDesignateItemType()
	{
		__pbn__designateItemType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetProductGuid();
		ResetExtraGuid();
		foreach (CommonItem item in items)
		{
			if (item != null)
			{
				ProtoFactory.Recycle(item);
			}
		}
		items.Clear();
		ResetExtraType();
		ResetDesignateItemId();
		foreach (CommonItem designateCost in designateCosts)
		{
			if (designateCost != null)
			{
				ProtoFactory.Recycle(designateCost);
			}
		}
		designateCosts.Clear();
		foreach (CookProduct productInfo in productInfos)
		{
			if (productInfo != null)
			{
				ProtoFactory.Recycle(productInfo);
			}
		}
		productInfos.Clear();
		ResetDesignateItemType();
	}
}
