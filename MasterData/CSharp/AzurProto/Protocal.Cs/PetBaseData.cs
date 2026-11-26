using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetBaseData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__sourcePetGuid;

	private bool? __pbn__inFight;

	private uint? __pbn__skinId;

	[ProtoMember(1, Name = "source_pet_guid")]
	public ulong sourcePetGuid
	{
		get
		{
			return __pbn__sourcePetGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__sourcePetGuid = value;
		}
	}

	[ProtoMember(2, Name = "in_fight")]
	public bool inFight
	{
		get
		{
			return __pbn__inFight == true;
		}
		set
		{
			__pbn__inFight = value;
		}
	}

	[ProtoMember(3, Name = "skin_id")]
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

	public void SetSourcePetGuid(ulong sourcePetGuid)
	{
		if (!ProtoPoolBase.CheckDefault(sourcePetGuid))
		{
			this.sourcePetGuid = sourcePetGuid;
		}
	}

	public bool ShouldSerializeSourcePetGuid()
	{
		return __pbn__sourcePetGuid.HasValue;
	}

	public void ResetSourcePetGuid()
	{
		__pbn__sourcePetGuid = null;
	}

	public void SetInFight(bool inFight)
	{
		if (!ProtoPoolBase.CheckDefault(inFight))
		{
			this.inFight = inFight;
		}
	}

	public bool ShouldSerializeInFight()
	{
		return __pbn__inFight.HasValue;
	}

	public void ResetInFight()
	{
		__pbn__inFight = null;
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
		ResetSourcePetGuid();
		ResetInFight();
		ResetSkinId();
	}
}
