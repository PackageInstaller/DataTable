using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ItemState : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__itemId;

	private uint? __pbn__itemType;

	private uint? __pbn__itemCount;

	[ProtoMember(1, Name = "item_id")]
	public ulong itemId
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

	[ProtoMember(4, Name = "position")]
	public Position position { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetItemId(ulong itemId)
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetItemType();
		ResetItemCount();
		if (position != null)
		{
			ProtoFactory.Recycle(position);
			position = null;
		}
	}
}
