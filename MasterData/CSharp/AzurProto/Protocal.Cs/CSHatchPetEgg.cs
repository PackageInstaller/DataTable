using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSHatchPetEgg : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__eggGuid;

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

	[ProtoMember(2, Name = "egg_guid")]
	public uint eggGuid
	{
		get
		{
			return __pbn__eggGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__eggGuid = value;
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

	public void SetEggGuid(uint eggGuid)
	{
		if (!ProtoPoolBase.CheckDefault(eggGuid))
		{
			this.eggGuid = eggGuid;
		}
	}

	public bool ShouldSerializeEggGuid()
	{
		return __pbn__eggGuid.HasValue;
	}

	public void ResetEggGuid()
	{
		__pbn__eggGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetEggGuid();
	}
}
