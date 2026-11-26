using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPetWearPetSkinRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petGuid;

	private uint? __pbn__skinId;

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

	[ProtoMember(2, Name = "skin_id")]
	public uint skinId
	{
		get
		{
			return __pbn__skinId.GetValueOrDefault();
		}
		set
		{
			__pbn__skinId = value;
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

	public void SetSkinId(uint skinId)
	{
		if (!ProtoPoolBase.CheckDefault(skinId))
		{
			this.skinId = skinId;
		}
	}

	public bool ShouldSerializeSkinId()
	{
		return __pbn__skinId.HasValue;
	}

	public void ResetSkinId()
	{
		__pbn__skinId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetGuid();
		ResetSkinId();
	}
}
