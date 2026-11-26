using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class FightAttrOne : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private int? __pbn__attrId;

	private long? __pbn__attrVal;

	[ProtoMember(1, Name = "attr_id")]
	public int attrId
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

	[ProtoMember(2, Name = "attr_val", DataFormat = DataFormat.ZigZag)]
	public long attrVal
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

	public void SetAttrId(int attrId)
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

	public void SetAttrVal(long attrVal)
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
