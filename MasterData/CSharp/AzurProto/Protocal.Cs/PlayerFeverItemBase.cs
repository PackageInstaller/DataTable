using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PlayerFeverItemBase : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemid;

	private uint? __pbn__weargroup;

	[ProtoMember(1, Name = "itemid")]
	public uint itemid
	{
		get
		{
			return __pbn__itemid.GetValueOrDefault();
		}
		set
		{
			__pbn__itemid = value;
		}
	}

	[ProtoMember(2, Name = "weargroup")]
	public uint weargroup
	{
		get
		{
			return __pbn__weargroup.GetValueOrDefault();
		}
		set
		{
			__pbn__weargroup = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetItemid(uint itemid)
	{
		if (!ProtoPoolBase.CheckDefault(itemid))
		{
			this.itemid = itemid;
		}
	}

	public bool ShouldSerializeItemid()
	{
		return __pbn__itemid.HasValue;
	}

	public void ResetItemid()
	{
		__pbn__itemid = null;
	}

	public void SetWeargroup(uint weargroup)
	{
		if (!ProtoPoolBase.CheckDefault(weargroup))
		{
			this.weargroup = weargroup;
		}
	}

	public bool ShouldSerializeWeargroup()
	{
		return __pbn__weargroup.HasValue;
	}

	public void ResetWeargroup()
	{
		__pbn__weargroup = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemid();
		ResetWeargroup();
	}
}
