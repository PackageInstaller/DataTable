using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ExchangeObjInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__id;

	private uint? __pbn__num;

	[ProtoMember(1, Name = "id")]
	public uint id
	{
		get
		{
			return __pbn__id.GetValueOrDefault();
		}
		set
		{
			__pbn__id = value;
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

	[ProtoMember(3, Name = "orname")]
	public Ornament orname { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetId(uint id)
	{
		if (!ProtoPoolBase.CheckDefault(id))
		{
			this.id = id;
		}
	}

	public bool ShouldSerializeId()
	{
		return __pbn__id.HasValue;
	}

	public void ResetId()
	{
		__pbn__id = null;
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
		ResetId();
		ResetNum();
		if (orname != null)
		{
			ProtoFactory.Recycle(orname);
			orname = null;
		}
	}
}
