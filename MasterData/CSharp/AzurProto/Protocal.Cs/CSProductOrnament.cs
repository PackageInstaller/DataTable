using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSProductOrnament : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buildGuid;

	private uint? __pbn__productId;

	private uint? __pbn__ornamentGuid;

	private uint? __pbn__designatedItemId;

	private uint? __pbn__count;

	[ProtoMember(1, Name = "build_guid")]
	public uint buildGuid
	{
		get
		{
			return __pbn__buildGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__buildGuid = value;
		}
	}

	[ProtoMember(2, Name = "product_id")]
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

	[ProtoMember(3, Name = "ornament_guid")]
	public uint ornamentGuid
	{
		get
		{
			return __pbn__ornamentGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__ornamentGuid = value;
		}
	}

	[ProtoMember(4, Name = "designated_item_id")]
	public uint designatedItemId
	{
		get
		{
			return __pbn__designatedItemId.GetValueOrDefault();
		}
		set
		{
			__pbn__designatedItemId = value;
		}
	}

	[ProtoMember(5, Name = "count")]
	public uint count
	{
		get
		{
			return __pbn__count.GetValueOrDefault();
		}
		set
		{
			__pbn__count = value;
		}
	}

	[ProtoMember(6, Name = "select_material")]
	public uint[] selectMaterials { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBuildGuid(uint buildGuid)
	{
		if (!ProtoPoolBase.CheckDefault(buildGuid))
		{
			this.buildGuid = buildGuid;
		}
	}

	public bool ShouldSerializeBuildGuid()
	{
		return __pbn__buildGuid.HasValue;
	}

	public void ResetBuildGuid()
	{
		__pbn__buildGuid = null;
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

	public void SetOrnamentGuid(uint ornamentGuid)
	{
		if (!ProtoPoolBase.CheckDefault(ornamentGuid))
		{
			this.ornamentGuid = ornamentGuid;
		}
	}

	public bool ShouldSerializeOrnamentGuid()
	{
		return __pbn__ornamentGuid.HasValue;
	}

	public void ResetOrnamentGuid()
	{
		__pbn__ornamentGuid = null;
	}

	public void SetDesignatedItemId(uint designatedItemId)
	{
		if (!ProtoPoolBase.CheckDefault(designatedItemId))
		{
			this.designatedItemId = designatedItemId;
		}
	}

	public bool ShouldSerializeDesignatedItemId()
	{
		return __pbn__designatedItemId.HasValue;
	}

	public void ResetDesignatedItemId()
	{
		__pbn__designatedItemId = null;
	}

	public void SetCount(uint count)
	{
		if (!ProtoPoolBase.CheckDefault(count))
		{
			this.count = count;
		}
	}

	public bool ShouldSerializeCount()
	{
		return __pbn__count.HasValue;
	}

	public void ResetCount()
	{
		__pbn__count = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuildGuid();
		ResetProductId();
		ResetOrnamentGuid();
		ResetDesignatedItemId();
		ResetCount();
		selectMaterials = null;
	}
}
