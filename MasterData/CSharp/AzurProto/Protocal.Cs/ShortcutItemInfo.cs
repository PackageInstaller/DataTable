using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ShortcutItemInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__slotId;

	private uint? __pbn__itemId;

	[ProtoMember(1, Name = "slot_id")]
	public uint slotId
	{
		get
		{
			return __pbn__slotId.GetValueOrDefault();
		}
		set
		{
			__pbn__slotId = value;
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSlotId(uint slotId)
	{
		if (!ProtoPoolBase.CheckDefault(slotId))
		{
			this.slotId = slotId;
		}
	}

	public bool ShouldSerializeSlotId()
	{
		return __pbn__slotId.HasValue;
	}

	public void ResetSlotId()
	{
		__pbn__slotId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSlotId();
		ResetItemId();
	}
}
