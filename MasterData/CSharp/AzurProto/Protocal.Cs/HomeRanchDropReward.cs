using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeRanchDropReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private ulong? __pbn__petGuid;

	private uint? __pbn__dropId;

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

	[ProtoMember(2, Name = "item")]
	public CommonItem item { get; set; }

	[ProtoMember(3, Name = "pet_guid")]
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

	[ProtoMember(4, Name = "drop_id")]
	public uint dropId
	{
		get
		{
			return __pbn__dropId.GetValueOrDefault();
		}
		set
		{
			__pbn__dropId = value;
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

	public void SetDropId(uint dropId)
	{
		if (!ProtoPoolBase.CheckDefault(dropId))
		{
			this.dropId = dropId;
		}
	}

	public bool ShouldSerializeDropId()
	{
		return __pbn__dropId.HasValue;
	}

	public void ResetDropId()
	{
		__pbn__dropId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		if (item != null)
		{
			ProtoFactory.Recycle(item);
			item = null;
		}
		ResetPetGuid();
		ResetDropId();
	}
}
