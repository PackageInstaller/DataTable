using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AttrResult : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__attrType;

	private float? __pbn__base;

	private float? __pbn__finalValue;

	private float? __pbn__totalMultiplier;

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

	[ProtoMember(2, Name = "base")]
	public float @base
	{
		get
		{
			return __pbn__base.GetValueOrDefault();
		}
		set
		{
			__pbn__base = value;
		}
	}

	[ProtoMember(3, Name = "final_value")]
	public float finalValue
	{
		get
		{
			return __pbn__finalValue.GetValueOrDefault();
		}
		set
		{
			__pbn__finalValue = value;
		}
	}

	[ProtoMember(4, Name = "total_multiplier")]
	public float totalMultiplier
	{
		get
		{
			return __pbn__totalMultiplier.GetValueOrDefault();
		}
		set
		{
			__pbn__totalMultiplier = value;
		}
	}

	[ProtoMember(5, Name = "details")]
	public List<CultivateModDetail> details { get; } = new List<CultivateModDetail>();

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

	public void SetBase(float @base)
	{
		if (!ProtoPoolBase.CheckDefault(@base))
		{
			this.@base = @base;
		}
	}

	public bool ShouldSerializeBase()
	{
		return __pbn__base.HasValue;
	}

	public void ResetBase()
	{
		__pbn__base = null;
	}

	public void SetFinalValue(float finalValue)
	{
		if (!ProtoPoolBase.CheckDefault(finalValue))
		{
			this.finalValue = finalValue;
		}
	}

	public bool ShouldSerializeFinalValue()
	{
		return __pbn__finalValue.HasValue;
	}

	public void ResetFinalValue()
	{
		__pbn__finalValue = null;
	}

	public void SetTotalMultiplier(float totalMultiplier)
	{
		if (!ProtoPoolBase.CheckDefault(totalMultiplier))
		{
			this.totalMultiplier = totalMultiplier;
		}
	}

	public bool ShouldSerializeTotalMultiplier()
	{
		return __pbn__totalMultiplier.HasValue;
	}

	public void ResetTotalMultiplier()
	{
		__pbn__totalMultiplier = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrType();
		ResetBase();
		ResetFinalValue();
		ResetTotalMultiplier();
		foreach (CultivateModDetail detail in details)
		{
			if (detail != null)
			{
				ProtoFactory.Recycle(detail);
			}
		}
		details.Clear();
	}
}
