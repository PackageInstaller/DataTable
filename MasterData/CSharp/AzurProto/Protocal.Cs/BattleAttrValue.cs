using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleAttrValue : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__attrType;

	private float? __pbn__value;

	private uint? __pbn__attrTag;

	[ProtoMember(1, Name = "attr_type")]
	public uint attrType
	{
		get
		{
			return __pbn__attrType.GetValueOrDefault();
		}
		set
		{
			__pbn__attrType = value;
		}
	}

	[ProtoMember(2, Name = "value")]
	public float value
	{
		get
		{
			return __pbn__value.GetValueOrDefault();
		}
		set
		{
			__pbn__value = value;
		}
	}

	[ProtoMember(3, Name = "attr_tag")]
	public uint attrTag
	{
		get
		{
			return __pbn__attrTag.GetValueOrDefault();
		}
		set
		{
			__pbn__attrTag = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttrType(uint attrType)
	{
		if (!ProtoPoolBase.CheckDefault(attrType))
		{
			this.attrType = attrType;
		}
	}

	public bool ShouldSerializeAttrType()
	{
		return __pbn__attrType.HasValue;
	}

	public void ResetAttrType()
	{
		__pbn__attrType = null;
	}

	public void SetValue(float value)
	{
		if (!ProtoPoolBase.CheckDefault(value))
		{
			this.value = value;
		}
	}

	public bool ShouldSerializeValue()
	{
		return __pbn__value.HasValue;
	}

	public void ResetValue()
	{
		__pbn__value = null;
	}

	public void SetAttrTag(uint attrTag)
	{
		if (!ProtoPoolBase.CheckDefault(attrTag))
		{
			this.attrTag = attrTag;
		}
	}

	public bool ShouldSerializeAttrTag()
	{
		return __pbn__attrTag.HasValue;
	}

	public void ResetAttrTag()
	{
		__pbn__attrTag = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrType();
		ResetValue();
		ResetAttrTag();
	}
}
