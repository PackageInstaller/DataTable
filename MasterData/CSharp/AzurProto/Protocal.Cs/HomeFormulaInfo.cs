using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeFormulaInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__productId;

	private uint? __pbn__craftCount;

	[ProtoMember(1, Name = "product_id")]
	public uint productId
	{
		get
		{
			return __pbn__productId.GetValueOrDefault();
		}
		set
		{
			__pbn__productId = value;
		}
	}

	[ProtoMember(2, Name = "craft_count")]
	public uint craftCount
	{
		get
		{
			return __pbn__craftCount.GetValueOrDefault();
		}
		set
		{
			__pbn__craftCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetProductId(uint productId)
	{
		if (!ProtoPoolBase.CheckDefault(productId))
		{
			this.productId = productId;
		}
	}

	public bool ShouldSerializeProductId()
	{
		return __pbn__productId.HasValue;
	}

	public void ResetProductId()
	{
		__pbn__productId = null;
	}

	public void SetCraftCount(uint craftCount)
	{
		if (!ProtoPoolBase.CheckDefault(craftCount))
		{
			this.craftCount = craftCount;
		}
	}

	public bool ShouldSerializeCraftCount()
	{
		return __pbn__craftCount.HasValue;
	}

	public void ResetCraftCount()
	{
		__pbn__craftCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetProductId();
		ResetCraftCount();
	}
}
