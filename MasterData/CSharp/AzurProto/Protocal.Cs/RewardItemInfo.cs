using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RewardItemInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemType;

	private uint? __pbn__itemId;

	private uint? __pbn__itemNum;

	private bool? __pbn__firstGet;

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

	[ProtoMember(3, Name = "item_num")]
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

	[ProtoMember(4, Name = "first_get")]
	public bool firstGet
	{
		get
		{
			return __pbn__firstGet == true;
		}
		set
		{
			__pbn__firstGet = value;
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

	public void SetFirstGet(bool firstGet)
	{
		if (!ProtoPoolBase.CheckDefault(firstGet))
		{
			this.firstGet = firstGet;
		}
	}

	public bool ShouldSerializeFirstGet()
	{
		return __pbn__firstGet.HasValue;
	}

	public void ResetFirstGet()
	{
		__pbn__firstGet = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemType();
		ResetItemId();
		ResetItemNum();
		ResetFirstGet();
	}
}
