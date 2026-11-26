using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSBuildLocate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__buildId;

	private uint? __pbn__buildLevel;

	[ProtoMember(1, Name = "guid")]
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

	[ProtoMember(2, Name = "build_id")]
	public uint buildId
	{
		get
		{
			return __pbn__buildId.GetValueOrDefault();
		}
		set
		{
			__pbn__buildId = value;
		}
	}

	[ProtoMember(3, Name = "locate")]
	public HomeBuildLocate locate { get; set; }

	[ProtoMember(4, Name = "build_level")]
	public uint buildLevel
	{
		get
		{
			return __pbn__buildLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__buildLevel = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetBuildId(uint buildId)
	{
		if (!ProtoPoolBase.CheckDefault(buildId))
		{
			this.buildId = buildId;
		}
	}

	public bool ShouldSerializeBuildId()
	{
		return __pbn__buildId.HasValue;
	}

	public void ResetBuildId()
	{
		__pbn__buildId = null;
	}

	public void SetBuildLevel(uint buildLevel)
	{
		if (!ProtoPoolBase.CheckDefault(buildLevel))
		{
			this.buildLevel = buildLevel;
		}
	}

	public bool ShouldSerializeBuildLevel()
	{
		return __pbn__buildLevel.HasValue;
	}

	public void ResetBuildLevel()
	{
		__pbn__buildLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetBuildId();
		if (locate != null)
		{
			ProtoFactory.Recycle(locate);
			locate = null;
		}
		ResetBuildLevel();
	}
}
