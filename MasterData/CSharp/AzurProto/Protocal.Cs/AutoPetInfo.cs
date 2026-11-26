using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AutoPetInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petGuid;

	private uint? __pbn__lastWorkTime;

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

	[ProtoMember(2, Name = "last_work_time")]
	public uint lastWorkTime
	{
		get
		{
			return __pbn__lastWorkTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastWorkTime = value;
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

	public void SetLastWorkTime(uint lastWorkTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastWorkTime))
		{
			this.lastWorkTime = lastWorkTime;
		}
	}

	public bool ShouldSerializeLastWorkTime()
	{
		return __pbn__lastWorkTime.HasValue;
	}

	public void ResetLastWorkTime()
	{
		__pbn__lastWorkTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetGuid();
		ResetLastWorkTime();
	}
}
