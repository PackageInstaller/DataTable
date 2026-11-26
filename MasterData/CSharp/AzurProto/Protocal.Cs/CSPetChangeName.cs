using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSPetChangeName : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__petName;

	private ulong? __pbn__guid;

	private uint? __pbn__cr;

	[ProtoMember(1, Name = "pet_name")]
	public byte[] petName
	{
		get
		{
			return __pbn__petName;
		}
		set
		{
			__pbn__petName = value;
		}
	}

	[ProtoMember(2, Name = "guid")]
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

	[ProtoMember(3, Name = "cr")]
	public uint cr
	{
		get
		{
			return __pbn__cr.GetValueOrDefault();
		}
		set
		{
			__pbn__cr = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPetName(byte[] petName)
	{
		if (!ProtoPoolBase.CheckDefault(petName))
		{
			this.petName = petName;
		}
	}

	public bool ShouldSerializePetName()
	{
		return __pbn__petName != null;
	}

	public void ResetPetName()
	{
		__pbn__petName = null;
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

	public void SetCr(uint cr)
	{
		if (!ProtoPoolBase.CheckDefault(cr))
		{
			this.cr = cr;
		}
	}

	public bool ShouldSerializeCr()
	{
		return __pbn__cr.HasValue;
	}

	public void ResetCr()
	{
		__pbn__cr = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetName();
		ResetGuid();
		ResetCr();
	}
}
