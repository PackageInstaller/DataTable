using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCKiboDuelArenaFirstInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private ulong? __pbn__petGuid;

	private uint? __pbn__catchItem;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
		}
	}

	[ProtoMember(2, Name = "pet_guid")]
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

	[ProtoMember(3, Name = "catch_item")]
	public uint catchItem
	{
		get
		{
			return __pbn__catchItem.GetValueOrDefault();
		}
		set
		{
			__pbn__catchItem = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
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

	public void SetCatchItem(uint catchItem)
	{
		if (!ProtoPoolBase.CheckDefault(catchItem))
		{
			this.catchItem = catchItem;
		}
	}

	public bool ShouldSerializeCatchItem()
	{
		return __pbn__catchItem.HasValue;
	}

	public void ResetCatchItem()
	{
		__pbn__catchItem = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetId();
		ResetPetGuid();
		ResetCatchItem();
	}
}
