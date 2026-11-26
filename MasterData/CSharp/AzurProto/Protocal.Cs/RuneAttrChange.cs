using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RuneAttrChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__attrId;

	private uint? __pbn__attrVal;

	[ProtoMember(1, Name = "attr_id")]
	public uint attrId
	{
		get
		{
			return __pbn__attrId.GetValueOrDefault();
		}
		set
		{
			__pbn__attrId = value;
		}
	}

	[ProtoMember(2, Name = "attr_val")]
	public uint attrVal
	{
		get
		{
			return __pbn__attrVal.GetValueOrDefault();
		}
		set
		{
			__pbn__attrVal = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttrId(uint attrId)
	{
		if (!ProtoPoolBase.CheckDefault(attrId))
		{
			this.attrId = attrId;
		}
	}

	public bool ShouldSerializeAttrId()
	{
		return __pbn__attrId.HasValue;
	}

	public void ResetAttrId()
	{
		__pbn__attrId = null;
	}

	public void SetAttrVal(uint attrVal)
	{
		if (!ProtoPoolBase.CheckDefault(attrVal))
		{
			this.attrVal = attrVal;
		}
	}

	public bool ShouldSerializeAttrVal()
	{
		return __pbn__attrVal.HasValue;
	}

	public void ResetAttrVal()
	{
		__pbn__attrVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrId();
		ResetAttrVal();
	}
}
