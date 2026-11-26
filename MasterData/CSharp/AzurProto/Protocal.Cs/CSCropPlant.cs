using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCropPlant : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__seedId;

	private uint? __pbn__buildGuid;

	[ProtoMember(1, Name = "seed_id")]
	public uint seedId
	{
		get
		{
			return __pbn__seedId.GetValueOrDefault();
		}
		set
		{
			__pbn__seedId = value;
		}
	}

	[ProtoMember(2, Name = "build_guid")]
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

	[ProtoMember(3, Name = "follower_build_guids")]
	public uint[] followerBuildGuids { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSeedId(uint seedId)
	{
		if (!ProtoPoolBase.CheckDefault(seedId))
		{
			this.seedId = seedId;
		}
	}

	public bool ShouldSerializeSeedId()
	{
		return __pbn__seedId.HasValue;
	}

	public void ResetSeedId()
	{
		__pbn__seedId = null;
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
		ResetSeedId();
		ResetBuildGuid();
		followerBuildGuids = null;
	}
}
