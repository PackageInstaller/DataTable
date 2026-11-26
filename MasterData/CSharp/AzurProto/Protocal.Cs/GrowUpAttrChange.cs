using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpAttrChange : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ActivityGrowUpTrainAttrType? __pbn__attrId;

	private int? __pbn__attrValue;

	[ProtoMember(1, Name = "attr_id")]
	[DefaultValue(ActivityGrowUpTrainAttrType.AttrStrength)]
	public ActivityGrowUpTrainAttrType attrId
	{
		get
		{
			return __pbn__attrId ?? ActivityGrowUpTrainAttrType.AttrStrength;
		}
		set
		{
			__pbn__attrId = value;
		}
	}

	[ProtoMember(2, Name = "attr_value")]
	public int attrValue
	{
		get
		{
			return __pbn__attrValue.GetValueOrDefault();
		}
		set
		{
			__pbn__attrValue = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetAttrId(ActivityGrowUpTrainAttrType attrId)
	{
		if (!ProtoPoolBase.CheckDefault(in attrId))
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

	public void SetAttrValue(int attrValue)
	{
		if (!ProtoPoolBase.CheckDefault(attrValue))
		{
			this.attrValue = attrValue;
		}
	}

	public bool ShouldSerializeAttrValue()
	{
		return __pbn__attrValue.HasValue;
	}

	public void ResetAttrValue()
	{
		__pbn__attrValue = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrId();
		ResetAttrValue();
	}
}
