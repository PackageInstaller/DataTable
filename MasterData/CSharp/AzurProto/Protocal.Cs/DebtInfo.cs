using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class DebtInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemType;

	private uint? __pbn__itemId;

	private ulong? __pbn__itemDebt;

	[ProtoMember(1, Name = "item_type")]
	public uint itemType
	{
		get
		{
			return __pbn__itemType.GetValueOrDefault();
		}
		set
		{
			__pbn__itemType = value;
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

	[ProtoMember(3, Name = "item_debt")]
	public ulong itemDebt
	{
		get
		{
			return __pbn__itemDebt.GetValueOrDefault();
		}
		set
		{
			__pbn__itemDebt = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetItemType(uint itemType)
	{
		if (!ProtoPoolBase.CheckDefault(itemType))
		{
			this.itemType = itemType;
		}
	}

	public bool ShouldSerializeItemType()
	{
		return __pbn__itemType.HasValue;
	}

	public void ResetItemType()
	{
		__pbn__itemType = null;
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

	public void SetItemDebt(ulong itemDebt)
	{
		if (!ProtoPoolBase.CheckDefault(itemDebt))
		{
			this.itemDebt = itemDebt;
		}
	}

	public bool ShouldSerializeItemDebt()
	{
		return __pbn__itemDebt.HasValue;
	}

	public void ResetItemDebt()
	{
		__pbn__itemDebt = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemType();
		ResetItemId();
		ResetItemDebt();
	}
}
