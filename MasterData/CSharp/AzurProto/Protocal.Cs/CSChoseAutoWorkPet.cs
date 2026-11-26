using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChoseAutoWorkPet : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petGuid;

	private uint? __pbn__workType;

	private uint? __pbn__operateType;

	private uint? __pbn__buildGuid;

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

	[ProtoMember(2, Name = "work_type")]
	public uint workType
	{
		get
		{
			return __pbn__workType.GetValueOrDefault();
		}
		set
		{
			__pbn__workType = value;
		}
	}

	[ProtoMember(3, Name = "operate_type")]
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

	[ProtoMember(4, Name = "build_guid")]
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

	[ProtoMember(5, Name = "out_hub")]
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

	public void SetWorkType(uint workType)
	{
		if (!ProtoPoolBase.CheckDefault(workType))
		{
			this.workType = workType;
		}
	}

	public bool ShouldSerializeWorkType()
	{
		return __pbn__workType.HasValue;
	}

	public void ResetWorkType()
	{
		__pbn__workType = null;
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
		ResetWorkType();
		ResetOperateType();
		ResetBuildGuid();
		ResetOutHub();
	}
}
