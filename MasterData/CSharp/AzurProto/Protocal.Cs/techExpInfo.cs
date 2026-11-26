using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class techExpInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private uint? __pbn__exp;

	[ProtoMember(1, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(2, Name = "exp")]
	public uint exp
	{
		get
		{
			return __pbn__exp.GetValueOrDefault();
		}
		set
		{
			__pbn__exp = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetExp(uint exp)
	{
		if (!ProtoPoolBase.CheckDefault(exp))
		{
			this.exp = exp;
		}
	}

	public bool ShouldSerializeExp()
	{
		return __pbn__exp.HasValue;
	}

	public void ResetExp()
	{
		__pbn__exp = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetExp();
	}
}
