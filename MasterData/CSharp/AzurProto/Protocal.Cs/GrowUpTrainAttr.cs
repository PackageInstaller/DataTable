using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpTrainAttr : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ActivityGrowUpTrainAttrType? __pbn__attrId;

	private uint? __pbn__attrValue;

	private uint? __pbn__curNode;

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
	public uint attrValue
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

	[ProtoMember(3, Name = "cur_node")]
	public uint curNode
	{
		get
		{
			return __pbn__curNode.GetValueOrDefault();
		}
		set
		{
			__pbn__curNode = value;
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

	public void SetAttrValue(uint attrValue)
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

	public void SetCurNode(uint curNode)
	{
		if (!ProtoPoolBase.CheckDefault(curNode))
		{
			this.curNode = curNode;
		}
	}

	public bool ShouldSerializeCurNode()
	{
		return __pbn__curNode.HasValue;
	}

	public void ResetCurNode()
	{
		__pbn__curNode = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrId();
		ResetAttrValue();
		ResetCurNode();
	}
}
