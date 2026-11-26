using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPetStationed : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petGuid;

	private uint? __pbn__buildType;

	private uint? __pbn__buildGuid;

	private uint? __pbn__sourceBuild;

	private uint? __pbn__subWorkType;

	private bool? __pbn__outHub;

	[ProtoMember(1, Name = "pet_guid")]
	public ulong petGuid
	{
		get
		{
			return __pbn__petGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__petGuid = value;
		}
	}

	[ProtoMember(2, Name = "build_type")]
	public uint buildType
	{
		get
		{
			return __pbn__buildType.GetValueOrDefault();
		}
		set
		{
			__pbn__buildType = value;
		}
	}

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

	[ProtoMember(4, Name = "source_build")]
	public uint sourceBuild
	{
		get
		{
			return __pbn__sourceBuild.GetValueOrDefault();
		}
		set
		{
			__pbn__sourceBuild = value;
		}
	}

	[ProtoMember(5, Name = "sub_work_type")]
	public uint subWorkType
	{
		get
		{
			return __pbn__subWorkType.GetValueOrDefault();
		}
		set
		{
			__pbn__subWorkType = value;
		}
	}

	[ProtoMember(6, Name = "out_hub")]
	public bool outHub
	{
		get
		{
			return __pbn__outHub == true;
		}
		set
		{
			__pbn__outHub = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPetGuid(ulong petGuid)
	{
		if (!ProtoPoolBase.CheckDefault(petGuid))
		{
			this.petGuid = petGuid;
		}
	}

	public bool ShouldSerializePetGuid()
	{
		return __pbn__petGuid.HasValue;
	}

	public void ResetPetGuid()
	{
		__pbn__petGuid = null;
	}

	public void SetBuildType(uint buildType)
	{
		if (!ProtoPoolBase.CheckDefault(buildType))
		{
			this.buildType = buildType;
		}
	}

	public bool ShouldSerializeBuildType()
	{
		return __pbn__buildType.HasValue;
	}

	public void ResetBuildType()
	{
		__pbn__buildType = null;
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

	public void SetSourceBuild(uint sourceBuild)
	{
		if (!ProtoPoolBase.CheckDefault(sourceBuild))
		{
			this.sourceBuild = sourceBuild;
		}
	}

	public bool ShouldSerializeSourceBuild()
	{
		return __pbn__sourceBuild.HasValue;
	}

	public void ResetSourceBuild()
	{
		__pbn__sourceBuild = null;
	}

	public void SetSubWorkType(uint subWorkType)
	{
		if (!ProtoPoolBase.CheckDefault(subWorkType))
		{
			this.subWorkType = subWorkType;
		}
	}

	public bool ShouldSerializeSubWorkType()
	{
		return __pbn__subWorkType.HasValue;
	}

	public void ResetSubWorkType()
	{
		__pbn__subWorkType = null;
	}

	public void SetOutHub(bool outHub)
	{
		if (!ProtoPoolBase.CheckDefault(outHub))
		{
			this.outHub = outHub;
		}
	}

	public bool ShouldSerializeOutHub()
	{
		return __pbn__outHub.HasValue;
	}

	public void ResetOutHub()
	{
		__pbn__outHub = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetGuid();
		ResetBuildType();
		ResetBuildGuid();
		ResetSourceBuild();
		ResetSubWorkType();
		ResetOutHub();
	}
}
