using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class AttrInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__attrId;

	private ulong? __pbn__attrVal;

	private uint? __pbn__deadtime;

	private ulong? __pbn__extraLimit;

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
	public ulong attrVal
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

	[ProtoMember(3, Name = "deadtime")]
	public uint deadtime
	{
		get
		{
			return __pbn__deadtime.GetValueOrDefault();
		}
		set
		{
			__pbn__deadtime = value;
		}
	}

	[ProtoMember(4, Name = "extra_limit")]
	public ulong extraLimit
	{
		get
		{
			return __pbn__extraLimit.GetValueOrDefault();
		}
		set
		{
			__pbn__extraLimit = value;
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

	public void SetAttrVal(ulong attrVal)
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

	public void SetDeadtime(uint deadtime)
	{
		if (!ProtoPoolBase.CheckDefault(deadtime))
		{
			this.deadtime = deadtime;
		}
	}

	public bool ShouldSerializeDeadtime()
	{
		return __pbn__deadtime.HasValue;
	}

	public void ResetDeadtime()
	{
		__pbn__deadtime = null;
	}

	public void SetExtraLimit(ulong extraLimit)
	{
		if (!ProtoPoolBase.CheckDefault(extraLimit))
		{
			this.extraLimit = extraLimit;
		}
	}

	public bool ShouldSerializeExtraLimit()
	{
		return __pbn__extraLimit.HasValue;
	}

	public void ResetExtraLimit()
	{
		__pbn__extraLimit = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetAttrId();
		ResetAttrVal();
		ResetDeadtime();
		ResetExtraLimit();
	}
}
