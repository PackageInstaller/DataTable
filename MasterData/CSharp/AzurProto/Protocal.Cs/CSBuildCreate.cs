using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSBuildCreate : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__buildId;

	private bool? __pbn__fromHub;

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

	[ProtoMember(4, Name = "from_hub")]
	public bool fromHub
	{
		get
		{
			return __pbn__fromHub == true;
		}
		set
		{
			__pbn__fromHub = value;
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

	public void SetFromHub(bool fromHub)
	{
		if (!ProtoPoolBase.CheckDefault(fromHub))
		{
			this.fromHub = fromHub;
		}
	}

	public bool ShouldSerializeFromHub()
	{
		return __pbn__fromHub.HasValue;
	}

	public void ResetFromHub()
	{
		__pbn__fromHub = null;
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
		ResetFromHub();
	}
}
