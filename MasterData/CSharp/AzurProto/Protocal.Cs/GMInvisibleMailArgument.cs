using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GMInvisibleMailArgument : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__attributeId;

	private ulong? __pbn__numberValue;

	private byte[] __pbn__stringValue;

	[ProtoMember(1, Name = "attribute_id")]
	public uint attributeId
	{
		get
		{
			return __pbn__attributeId.GetValueOrDefault();
		}
		set
		{
			__pbn__attributeId = value;
		}
	}

	[ProtoMember(2, Name = "number_value")]
	public ulong numberValue
	{
		get
		{
			return __pbn__numberValue.GetValueOrDefault();
		}
		set
		{
			__pbn__numberValue = value;
		}
	}

	[ProtoMember(3, Name = "string_value")]
	public byte[] stringValue
	{
		get
		{
			return __pbn__stringValue;
		}
		set
		{
			__pbn__stringValue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttributeId(uint attributeId)
	{
		if (!ProtoPoolBase.CheckDefault(attributeId))
		{
			this.attributeId = attributeId;
		}
	}

	public bool ShouldSerializeAttributeId()
	{
		return __pbn__attributeId.HasValue;
	}

	public void ResetAttributeId()
	{
		__pbn__attributeId = null;
	}

	public void SetNumberValue(ulong numberValue)
	{
		if (!ProtoPoolBase.CheckDefault(numberValue))
		{
			this.numberValue = numberValue;
		}
	}

	public bool ShouldSerializeNumberValue()
	{
		return __pbn__numberValue.HasValue;
	}

	public void ResetNumberValue()
	{
		__pbn__numberValue = null;
	}

	public void SetStringValue(byte[] stringValue)
	{
		if (!ProtoPoolBase.CheckDefault(stringValue))
		{
			this.stringValue = stringValue;
		}
	}

	public bool ShouldSerializeStringValue()
	{
		return __pbn__stringValue != null;
	}

	public void ResetStringValue()
	{
		__pbn__stringValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttributeId();
		ResetNumberValue();
		ResetStringValue();
	}
}
