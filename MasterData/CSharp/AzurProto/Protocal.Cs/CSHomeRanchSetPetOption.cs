using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHomeRanchSetPetOption : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__blockId;

	private uint? __pbn__slot;

	private ulong? __pbn__petGuid;

	private uint? __pbn__workType;

	private bool? __pbn__outHub;

	[ProtoMember(1, Name = "block_id")]
	public uint blockId
	{
		get
		{
			return __pbn__blockId.GetValueOrDefault();
		}
		set
		{
			__pbn__blockId = value;
		}
	}

	[ProtoMember(2, Name = "slot")]
	public uint slot
	{
		get
		{
			return __pbn__slot.GetValueOrDefault();
		}
		set
		{
			__pbn__slot = value;
		}
	}

	[ProtoMember(3, Name = "pet_guid")]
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

	[ProtoMember(4, Name = "work_type")]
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

	public void SetBlockId(uint blockId)
	{
		if (!ProtoPoolBase.CheckDefault(blockId))
		{
			this.blockId = blockId;
		}
	}

	public bool ShouldSerializeBlockId()
	{
		return __pbn__blockId.HasValue;
	}

	public void ResetBlockId()
	{
		__pbn__blockId = null;
	}

	public void SetSlot(uint slot)
	{
		if (!ProtoPoolBase.CheckDefault(slot))
		{
			this.slot = slot;
		}
	}

	public bool ShouldSerializeSlot()
	{
		return __pbn__slot.HasValue;
	}

	public void ResetSlot()
	{
		__pbn__slot = null;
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
		ResetBlockId();
		ResetSlot();
		ResetPetGuid();
		ResetWorkType();
		ResetOutHub();
	}
}
