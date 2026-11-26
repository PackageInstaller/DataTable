using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class ExtraInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__attrId;

	private uint? __pbn__val;

	private string __pbn__strVal;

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

	[ProtoMember(2, Name = "val")]
	public uint val
	{
		get
		{
			return __pbn__val.GetValueOrDefault();
		}
		set
		{
			__pbn__val = value;
		}
	}

	[ProtoMember(3, Name = "str_val")]
	[DefaultValue("")]
	public string strVal
	{
		get
		{
			return __pbn__strVal ?? "";
		}
		set
		{
			__pbn__strVal = value;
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

	public void SetVal(uint val)
	{
		if (!ProtoPoolBase.CheckDefault(val))
		{
			this.val = val;
		}
	}

	public bool ShouldSerializeVal()
	{
		return __pbn__val.HasValue;
	}

	public void ResetVal()
	{
		__pbn__val = null;
	}

	public void SetStrVal(string strVal)
	{
		if (!ProtoPoolBase.CheckDefault(strVal))
		{
			this.strVal = strVal;
		}
	}

	public bool ShouldSerializeStrVal()
	{
		return __pbn__strVal != null;
	}

	public void ResetStrVal()
	{
		__pbn__strVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrId();
		ResetVal();
		ResetStrVal();
	}
}
