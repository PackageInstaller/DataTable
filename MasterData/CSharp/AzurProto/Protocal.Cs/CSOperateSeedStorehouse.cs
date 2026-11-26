using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSOperateSeedStorehouse : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__operateType;

	private uint? __pbn__buildGuid;

	[ProtoMember(1, Name = "operate_type")]
	public uint operateType
	{
		get
		{
			return __pbn__operateType.GetValueOrDefault();
		}
		set
		{
			__pbn__operateType = value;
		}
	}

	[ProtoMember(2, Name = "seed")]
	public CommonItem seed { get; set; }

	[ProtoMember(3, Name = "build_guid")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetOperateType(uint operateType)
	{
		if (!ProtoPoolBase.CheckDefault(operateType))
		{
			this.operateType = operateType;
		}
	}

	public bool ShouldSerializeOperateType()
	{
		return __pbn__operateType.HasValue;
	}

	public void ResetOperateType()
	{
		__pbn__operateType = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetOperateType();
		if (seed != null)
		{
			ProtoFactory.Recycle(seed);
			seed = null;
		}
		ResetBuildGuid();
	}
}
