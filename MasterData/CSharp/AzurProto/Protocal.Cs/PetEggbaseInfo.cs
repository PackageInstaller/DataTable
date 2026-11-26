using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetEggbaseInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__type;

	private uint? __pbn__weight;

	private uint? __pbn__odor;

	private uint? __pbn__configid;

	private uint? __pbn__hatchState;

	private bool? __pbn__lockState;

	private uint? __pbn__hatchBuildGuid;

	private uint? __pbn__petId;

	private uint? __pbn__catchCardId;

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

	[ProtoMember(2, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(3, Name = "weight")]
	public uint weight
	{
		get
		{
			return __pbn__weight.GetValueOrDefault();
		}
		set
		{
			__pbn__weight = value;
		}
	}

	[ProtoMember(4, Name = "odor")]
	public uint odor
	{
		get
		{
			return __pbn__odor.GetValueOrDefault();
		}
		set
		{
			__pbn__odor = value;
		}
	}

	[ProtoMember(5, Name = "configid")]
	public uint configid
	{
		get
		{
			return __pbn__configid.GetValueOrDefault();
		}
		set
		{
			__pbn__configid = value;
		}
	}

	[ProtoMember(6, Name = "hatch_state")]
	public uint hatchState
	{
		get
		{
			return __pbn__hatchState.GetValueOrDefault();
		}
		set
		{
			__pbn__hatchState = value;
		}
	}

	[ProtoMember(7, Name = "main_parents")]
	public PetSimpleInfo mainParents { get; set; }

	[ProtoMember(8, Name = "secondary_parents")]
	public PetSimpleInfo secondaryParents { get; set; }

	[ProtoMember(9, Name = "lock_state")]
	public bool lockState
	{
		get
		{
			return __pbn__lockState == true;
		}
		set
		{
			__pbn__lockState = value;
		}
	}

	[ProtoMember(10, Name = "hatch_build_guid")]
	public uint hatchBuildGuid
	{
		get
		{
			return __pbn__hatchBuildGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__hatchBuildGuid = value;
		}
	}

	[ProtoMember(11, Name = "egg_affix")]
	public uint[] eggAffixs { get; set; }

	[ProtoMember(12, Name = "pet_id")]
	public uint petId
	{
		get
		{
			return __pbn__petId.GetValueOrDefault();
		}
		set
		{
			__pbn__petId = value;
		}
	}

	[ProtoMember(13, Name = "catch_card_id")]
	public uint catchCardId
	{
		get
		{
			return __pbn__catchCardId.GetValueOrDefault();
		}
		set
		{
			__pbn__catchCardId = value;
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

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetWeight(uint weight)
	{
		if (!ProtoPoolBase.CheckDefault(weight))
		{
			this.weight = weight;
		}
	}

	public bool ShouldSerializeWeight()
	{
		return __pbn__weight.HasValue;
	}

	public void ResetWeight()
	{
		__pbn__weight = null;
	}

	public void SetOdor(uint odor)
	{
		if (!ProtoPoolBase.CheckDefault(odor))
		{
			this.odor = odor;
		}
	}

	public bool ShouldSerializeOdor()
	{
		return __pbn__odor.HasValue;
	}

	public void ResetOdor()
	{
		__pbn__odor = null;
	}

	public void SetConfigid(uint configid)
	{
		if (!ProtoPoolBase.CheckDefault(configid))
		{
			this.configid = configid;
		}
	}

	public bool ShouldSerializeConfigid()
	{
		return __pbn__configid.HasValue;
	}

	public void ResetConfigid()
	{
		__pbn__configid = null;
	}

	public void SetHatchState(uint hatchState)
	{
		if (!ProtoPoolBase.CheckDefault(hatchState))
		{
			this.hatchState = hatchState;
		}
	}

	public bool ShouldSerializeHatchState()
	{
		return __pbn__hatchState.HasValue;
	}

	public void ResetHatchState()
	{
		__pbn__hatchState = null;
	}

	public void SetLockState(bool lockState)
	{
		if (!ProtoPoolBase.CheckDefault(lockState))
		{
			this.lockState = lockState;
		}
	}

	public bool ShouldSerializeLockState()
	{
		return __pbn__lockState.HasValue;
	}

	public void ResetLockState()
	{
		__pbn__lockState = null;
	}

	public void SetHatchBuildGuid(uint hatchBuildGuid)
	{
		if (!ProtoPoolBase.CheckDefault(hatchBuildGuid))
		{
			this.hatchBuildGuid = hatchBuildGuid;
		}
	}

	public bool ShouldSerializeHatchBuildGuid()
	{
		return __pbn__hatchBuildGuid.HasValue;
	}

	public void ResetHatchBuildGuid()
	{
		__pbn__hatchBuildGuid = null;
	}

	public void SetPetId(uint petId)
	{
		if (!ProtoPoolBase.CheckDefault(petId))
		{
			this.petId = petId;
		}
	}

	public bool ShouldSerializePetId()
	{
		return __pbn__petId.HasValue;
	}

	public void ResetPetId()
	{
		__pbn__petId = null;
	}

	public void SetCatchCardId(uint catchCardId)
	{
		if (!ProtoPoolBase.CheckDefault(catchCardId))
		{
			this.catchCardId = catchCardId;
		}
	}

	public bool ShouldSerializeCatchCardId()
	{
		return __pbn__catchCardId.HasValue;
	}

	public void ResetCatchCardId()
	{
		__pbn__catchCardId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetType();
		ResetWeight();
		ResetOdor();
		ResetConfigid();
		ResetHatchState();
		if (mainParents != null)
		{
			ProtoFactory.Recycle(mainParents);
			mainParents = null;
		}
		if (secondaryParents != null)
		{
			ProtoFactory.Recycle(secondaryParents);
			secondaryParents = null;
		}
		ResetLockState();
		ResetHatchBuildGuid();
		eggAffixs = null;
		ResetPetId();
		ResetCatchCardId();
	}
}
