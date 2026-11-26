using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSExchangeSeedLoc : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__buildGuid;

	private uint? __pbn__guid;

	private uint? __pbn__targetGuid;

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

	[ProtoMember(2, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(3, Name = "target_guid")]
	public uint targetGuid
	{
		get
		{
			return __pbn__targetGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__targetGuid = value;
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

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetTargetGuid(uint targetGuid)
	{
		if (!ProtoPoolBase.CheckDefault(targetGuid))
		{
			this.targetGuid = targetGuid;
		}
	}

	public bool ShouldSerializeTargetGuid()
	{
		return __pbn__targetGuid.HasValue;
	}

	public void ResetTargetGuid()
	{
		__pbn__targetGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBuildGuid();
		ResetGuid();
		ResetTargetGuid();
	}
}
