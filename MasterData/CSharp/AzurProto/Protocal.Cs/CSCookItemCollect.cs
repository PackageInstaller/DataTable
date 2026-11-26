using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCookItemCollect : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemId;

	private bool? __pbn__collect;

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

	[ProtoMember(2, Name = "collect")]
	public bool collect
	{
		get
		{
			return __pbn__collect == true;
		}
		set
		{
			__pbn__collect = value;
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

	public void SetCollect(bool collect)
	{
		if (!ProtoPoolBase.CheckDefault(collect))
		{
			this.collect = collect;
		}
	}

	public bool ShouldSerializeCollect()
	{
		return __pbn__collect.HasValue;
	}

	public void ResetCollect()
	{
		__pbn__collect = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetCollect();
	}
}
