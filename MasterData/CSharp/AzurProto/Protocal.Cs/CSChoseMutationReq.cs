using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSChoseMutationReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petGuid;

	private bool? __pbn__isAccept;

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

	[ProtoMember(2, Name = "is_accept")]
	public bool isAccept
	{
		get
		{
			return __pbn__isAccept == true;
		}
		set
		{
			__pbn__isAccept = value;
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

	public void SetIsAccept(bool isAccept)
	{
		if (!ProtoPoolBase.CheckDefault(isAccept))
		{
			this.isAccept = isAccept;
		}
	}

	public bool ShouldSerializeIsAccept()
	{
		return __pbn__isAccept.HasValue;
	}

	public void ResetIsAccept()
	{
		__pbn__isAccept = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetGuid();
		ResetIsAccept();
	}
}
