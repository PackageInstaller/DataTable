using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCollectSwitchProduct : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buildGuid;

	private uint? __pbn__productChooseId;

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

	[ProtoMember(2, Name = "product_choose_id")]
	public uint productChooseId
	{
		get
		{
			return __pbn__productChooseId.GetValueOrDefault();
		}
		set
		{
			__pbn__productChooseId = value;
		}
	}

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

	public void SetProductChooseId(uint productChooseId)
	{
		if (!ProtoPoolBase.CheckDefault(productChooseId))
		{
			this.productChooseId = productChooseId;
		}
	}

	public bool ShouldSerializeProductChooseId()
	{
		return __pbn__productChooseId.HasValue;
	}

	public void ResetProductChooseId()
	{
		__pbn__productChooseId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuildGuid();
		ResetProductChooseId();
	}
}
