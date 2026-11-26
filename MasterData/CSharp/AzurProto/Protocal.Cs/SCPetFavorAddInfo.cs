using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPetFavorAddInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petGuid;

	private uint? __pbn__favorExpAdd;

	private uint? __pbn__favorLvAdd;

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

	[ProtoMember(2, Name = "favor_exp_add")]
	public uint favorExpAdd
	{
		get
		{
			return __pbn__favorExpAdd.GetValueOrDefault();
		}
		set
		{
			__pbn__favorExpAdd = value;
		}
	}

	[ProtoMember(3, Name = "favor_lv_add")]
	public uint favorLvAdd
	{
		get
		{
			return __pbn__favorLvAdd.GetValueOrDefault();
		}
		set
		{
			__pbn__favorLvAdd = value;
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

	public void SetFavorExpAdd(uint favorExpAdd)
	{
		if (!ProtoPoolBase.CheckDefault(favorExpAdd))
		{
			this.favorExpAdd = favorExpAdd;
		}
	}

	public bool ShouldSerializeFavorExpAdd()
	{
		return __pbn__favorExpAdd.HasValue;
	}

	public void ResetFavorExpAdd()
	{
		__pbn__favorExpAdd = null;
	}

	public void SetFavorLvAdd(uint favorLvAdd)
	{
		if (!ProtoPoolBase.CheckDefault(favorLvAdd))
		{
			this.favorLvAdd = favorLvAdd;
		}
	}

	public bool ShouldSerializeFavorLvAdd()
	{
		return __pbn__favorLvAdd.HasValue;
	}

	public void ResetFavorLvAdd()
	{
		__pbn__favorLvAdd = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetGuid();
		ResetFavorExpAdd();
		ResetFavorLvAdd();
	}
}
