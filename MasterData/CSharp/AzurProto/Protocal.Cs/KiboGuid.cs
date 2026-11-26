using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboGuid : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__kibo_guid;

	private ulong? __pbn__sourcePetGuid;

	[ProtoMember(1)]
	public ulong kibo_guid
	{
		get
		{
			return __pbn__kibo_guid.GetValueOrDefault();
		}
		set
		{
			__pbn__kibo_guid = value;
		}
	}

	[ProtoMember(2, Name = "source_pet_guid")]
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

	public void SetKibo_guid(ulong kibo_guid)
	{
		if (!ProtoPoolBase.CheckDefault(kibo_guid))
		{
			this.kibo_guid = kibo_guid;
		}
	}

	public bool ShouldSerializeKibo_guid()
	{
		return __pbn__kibo_guid.HasValue;
	}

	public void ResetKibo_guid()
	{
		__pbn__kibo_guid = null;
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
		ResetKibo_guid();
		ResetSourcePetGuid();
	}
}
