using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSUseGeneFruitReq : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__petId;

	private uint? __pbn__itemId;

	private uint? __pbn__slotPos;

	[ProtoMember(1, Name = "pet_id")]
	public ulong petId
	{
		get
		{
			return __pbn__petId.GetValueOrDefault();
		}
		set
		{
			__pbn__petId = value;
		}
	}

	[ProtoMember(2, Name = "item_id")]
	public uint itemId
	{
		get
		{
			return __pbn__itemId.GetValueOrDefault();
		}
		set
		{
			__pbn__itemId = value;
		}
	}

	[ProtoMember(3, Name = "slot_pos")]
	public uint slotPos
	{
		get
		{
			return __pbn__slotPos.GetValueOrDefault();
		}
		set
		{
			__pbn__slotPos = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPetId(ulong petId)
	{
		if (!ProtoPoolBase.CheckDefault(petId))
		{
			this.petId = petId;
		}
	}

	public bool ShouldSerializePetId()
	{
		return __pbn__petId.HasValue;
	}

	public void ResetPetId()
	{
		__pbn__petId = null;
	}

	public void SetItemId(uint itemId)
	{
		if (!ProtoPoolBase.CheckDefault(itemId))
		{
			this.itemId = itemId;
		}
	}

	public bool ShouldSerializeItemId()
	{
		return __pbn__itemId.HasValue;
	}

	public void ResetItemId()
	{
		__pbn__itemId = null;
	}

	public void SetSlotPos(uint slotPos)
	{
		if (!ProtoPoolBase.CheckDefault(slotPos))
		{
			this.slotPos = slotPos;
		}
	}

	public bool ShouldSerializeSlotPos()
	{
		return __pbn__slotPos.HasValue;
	}

	public void ResetSlotPos()
	{
		__pbn__slotPos = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetId();
		ResetItemId();
		ResetSlotPos();
	}
}
