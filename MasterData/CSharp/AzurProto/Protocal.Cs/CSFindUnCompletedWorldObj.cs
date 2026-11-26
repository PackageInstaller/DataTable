using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSFindUnCompletedWorldObj : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemId;

	private uint? __pbn__filter;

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

	[ProtoMember(2, Name = "filter")]
	public uint filter
	{
		get
		{
			return __pbn__filter.GetValueOrDefault();
		}
		set
		{
			__pbn__filter = value;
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

	public void SetFilter(uint filter)
	{
		if (!ProtoPoolBase.CheckDefault(filter))
		{
			this.filter = filter;
		}
	}

	public bool ShouldSerializeFilter()
	{
		return __pbn__filter.HasValue;
	}

	public void ResetFilter()
	{
		__pbn__filter = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetFilter();
	}
}
