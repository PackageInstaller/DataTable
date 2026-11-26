using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TypeItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemId;

	private uint? __pbn__itemNum;

	private uint? __pbn__itemType;

	[ProtoMember(1, Name = "item_id")]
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

	[ProtoMember(2, Name = "item_num")]
	public uint itemNum
	{
		get
		{
			return __pbn__itemNum.GetValueOrDefault();
		}
		set
		{
			__pbn__itemNum = value;
		}
	}

	[ProtoMember(3, Name = "item_type")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetItemNum(uint itemNum)
	{
		if (!ProtoPoolBase.CheckDefault(itemNum))
		{
			this.itemNum = itemNum;
		}
	}

	public bool ShouldSerializeItemNum()
	{
		return __pbn__itemNum.HasValue;
	}

	public void ResetItemNum()
	{
		__pbn__itemNum = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetItemNum();
		ResetItemType();
	}
}
