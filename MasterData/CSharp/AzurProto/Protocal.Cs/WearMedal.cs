using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WearMedal : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__pos;

	private uint? __pbn__kindid;

	[ProtoMember(1, Name = "pos")]
	public uint pos
	{
		get
		{
			return __pbn__pos.GetValueOrDefault();
		}
		set
		{
			__pbn__pos = value;
		}
	}

	[ProtoMember(2, Name = "kindid")]
	public uint kindid
	{
		get
		{
			return __pbn__kindid.GetValueOrDefault();
		}
		set
		{
			__pbn__kindid = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPos(uint pos)
	{
		if (!ProtoPoolBase.CheckDefault(pos))
		{
			this.pos = pos;
		}
	}

	public bool ShouldSerializePos()
	{
		return __pbn__pos.HasValue;
	}

	public void ResetPos()
	{
		__pbn__pos = null;
	}

	public void SetKindid(uint kindid)
	{
		if (!ProtoPoolBase.CheckDefault(kindid))
		{
			this.kindid = kindid;
		}
	}

	public bool ShouldSerializeKindid()
	{
		return __pbn__kindid.HasValue;
	}

	public void ResetKindid()
	{
		__pbn__kindid = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPos();
		ResetKindid();
	}
}
