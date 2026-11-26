using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSUseItem : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__itemid;

	private uint? __pbn__num;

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

	[ProtoMember(2, Name = "num")]
	public uint num
	{
		get
		{
			return __pbn__num.GetValueOrDefault();
		}
		set
		{
			__pbn__num = value;
		}
	}

	[ProtoMember(3, Name = "args")]
	public ulong[] args { get; set; }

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

	public void SetNum(uint num)
	{
		if (!ProtoPoolBase.CheckDefault(num))
		{
			this.num = num;
		}
	}

	public bool ShouldSerializeNum()
	{
		return __pbn__num.HasValue;
	}

	public void ResetNum()
	{
		__pbn__num = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetItemid();
		ResetNum();
		args = null;
	}
}
