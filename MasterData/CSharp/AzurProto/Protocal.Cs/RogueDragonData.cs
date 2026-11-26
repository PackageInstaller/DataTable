using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RogueDragonData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemId;

	private uint? __pbn__itemLevel;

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

	[ProtoMember(2, Name = "item_level")]
	public uint itemLevel
	{
		get
		{
			return __pbn__itemLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__itemLevel = value;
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

	public void SetItemLevel(uint itemLevel)
	{
		if (!ProtoPoolBase.CheckDefault(itemLevel))
		{
			this.itemLevel = itemLevel;
		}
	}

	public bool ShouldSerializeItemLevel()
	{
		return __pbn__itemLevel.HasValue;
	}

	public void ResetItemLevel()
	{
		__pbn__itemLevel = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemId();
		ResetItemLevel();
	}
}
