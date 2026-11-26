using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class TaskSubmitItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemId;

	private uint? __pbn__itemType;

	private uint? __pbn__itemCount;

	private ulong? __pbn__itemGuid;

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

	[ProtoMember(2, Name = "item_type")]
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

	[ProtoMember(3, Name = "item_count")]
	public uint itemCount
	{
		get
		{
			return __pbn__itemCount.GetValueOrDefault();
		}
		set
		{
			__pbn__itemCount = value;
		}
	}

	[ProtoMember(4, Name = "item_guid")]
	public ulong itemGuid
	{
		get
		{
			return __pbn__itemGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__itemGuid = value;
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

	public void SetItemCount(uint itemCount)
	{
		if (!ProtoPoolBase.CheckDefault(itemCount))
		{
			this.itemCount = itemCount;
		}
	}

	public bool ShouldSerializeItemCount()
	{
		return __pbn__itemCount.HasValue;
	}

	public void ResetItemCount()
	{
		__pbn__itemCount = null;
	}

	public void SetItemGuid(ulong itemGuid)
	{
		if (!ProtoPoolBase.CheckDefault(itemGuid))
		{
			this.itemGuid = itemGuid;
		}
	}

	public bool ShouldSerializeItemGuid()
	{
		return __pbn__itemGuid.HasValue;
	}

	public void ResetItemGuid()
	{
		__pbn__itemGuid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetItemType();
		ResetItemCount();
		ResetItemGuid();
	}
}
