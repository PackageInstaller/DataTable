using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSTechnologyFirstOpen : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__type;

	private uint? __pbn__subType;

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

	[ProtoMember(2)]
	public uint subType
	{
		get
		{
			return __pbn__subType.GetValueOrDefault();
		}
		set
		{
			__pbn__subType = value;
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

	public void SetSubType(uint subType)
	{
		if (!ProtoPoolBase.CheckDefault(subType))
		{
			this.subType = subType;
		}
	}

	public bool ShouldSerializeSubType()
	{
		return __pbn__subType.HasValue;
	}

	public void ResetSubType()
	{
		__pbn__subType = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetType();
		ResetSubType();
	}
}
