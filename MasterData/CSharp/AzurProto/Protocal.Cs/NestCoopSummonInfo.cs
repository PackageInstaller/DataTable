using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class NestCoopSummonInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private ulong? __pbn__sourcePetGuid;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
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

	[ProtoMember(6, Name = "source_pet_guid")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetSourcePetGuid();
	}
}
