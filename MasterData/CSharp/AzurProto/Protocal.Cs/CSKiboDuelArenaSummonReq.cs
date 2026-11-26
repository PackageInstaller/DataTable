using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSKiboDuelArenaSummonReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petGuid;

	private int? __pbn__angle;

	private ulong? __pbn__sourcePetGuid;

	private ulong? __pbn__replaceKiboGuid;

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

	[ProtoMember(2, Name = "pos")]
	public Position pos { get; set; }

	[ProtoMember(3, Name = "angle")]
	public int angle
	{
		get
		{
			return __pbn__angle.GetValueOrDefault();
		}
		set
		{
			__pbn__angle = value;
		}
	}

	[ProtoMember(4, Name = "source_pet_guid")]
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

	[ProtoMember(5, Name = "replace_kibo_guid")]
	public ulong replaceKiboGuid
	{
		get
		{
			return __pbn__replaceKiboGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__replaceKiboGuid = value;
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

	public void SetAngle(int angle)
	{
		if (!ProtoPoolBase.CheckDefault(angle))
		{
			this.angle = angle;
		}
	}

	public bool ShouldSerializeAngle()
	{
		return __pbn__angle.HasValue;
	}

	public void ResetAngle()
	{
		__pbn__angle = null;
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

	public void SetReplaceKiboGuid(ulong replaceKiboGuid)
	{
		if (!ProtoPoolBase.CheckDefault(replaceKiboGuid))
		{
			this.replaceKiboGuid = replaceKiboGuid;
		}
	}

	public bool ShouldSerializeReplaceKiboGuid()
	{
		return __pbn__replaceKiboGuid.HasValue;
	}

	public void ResetReplaceKiboGuid()
	{
		__pbn__replaceKiboGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetGuid();
		if (pos != null)
		{
			ProtoFactory.Recycle(pos);
			pos = null;
		}
		ResetAngle();
		ResetSourcePetGuid();
		ResetReplaceKiboGuid();
	}
}
