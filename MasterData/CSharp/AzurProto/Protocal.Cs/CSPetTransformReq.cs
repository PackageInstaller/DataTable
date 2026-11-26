using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPetTransformReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petGuid;

	private uint? __pbn__pettransformconfigId;

	private bool? __pbn__isAdd;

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

	[ProtoMember(2, Name = "pet_transform_configId")]
	public uint pettransformconfigId
	{
		get
		{
			return __pbn__pettransformconfigId.GetValueOrDefault();
		}
		set
		{
			__pbn__pettransformconfigId = value;
		}
	}

	[ProtoMember(3, Name = "is_add")]
	public bool isAdd
	{
		get
		{
			return __pbn__isAdd == true;
		}
		set
		{
			__pbn__isAdd = value;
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

	public void SetPettransformconfigId(uint pettransformconfigId)
	{
		if (!ProtoPoolBase.CheckDefault(pettransformconfigId))
		{
			this.pettransformconfigId = pettransformconfigId;
		}
	}

	public bool ShouldSerializePettransformconfigId()
	{
		return __pbn__pettransformconfigId.HasValue;
	}

	public void ResetPettransformconfigId()
	{
		__pbn__pettransformconfigId = null;
	}

	public void SetIsAdd(bool isAdd)
	{
		if (!ProtoPoolBase.CheckDefault(isAdd))
		{
			this.isAdd = isAdd;
		}
	}

	public bool ShouldSerializeIsAdd()
	{
		return __pbn__isAdd.HasValue;
	}

	public void ResetIsAdd()
	{
		__pbn__isAdd = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetGuid();
		ResetPettransformconfigId();
		ResetIsAdd();
	}
}
