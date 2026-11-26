using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class BattleAttrbuteChangeInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__attrId;

	[ProtoMember(1)]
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

	[ProtoMember(2, Name = "attr_values")]
	public List<BattleAttrValue> attrValues { get; } = new List<BattleAttrValue>();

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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrId();
		foreach (BattleAttrValue attrValue in attrValues)
		{
			if (attrValue != null)
			{
				ProtoFactory.Recycle(attrValue);
			}
		}
		attrValues.Clear();
	}
}
