using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class MapRefreshProgress : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__conditionId;

	private uint? __pbn__conditionVal;

	[ProtoMember(1, Name = "condition_id")]
	public uint conditionId
	{
		get
		{
			return __pbn__conditionId.GetValueOrDefault();
		}
		set
		{
			__pbn__conditionId = value;
		}
	}

	[ProtoMember(2, Name = "condition_val")]
	public uint conditionVal
	{
		get
		{
			return __pbn__conditionVal.GetValueOrDefault();
		}
		set
		{
			__pbn__conditionVal = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetConditionId(uint conditionId)
	{
		if (!ProtoPoolBase.CheckDefault(conditionId))
		{
			this.conditionId = conditionId;
		}
	}

	public bool ShouldSerializeConditionId()
	{
		return __pbn__conditionId.HasValue;
	}

	public void ResetConditionId()
	{
		__pbn__conditionId = null;
	}

	public void SetConditionVal(uint conditionVal)
	{
		if (!ProtoPoolBase.CheckDefault(conditionVal))
		{
			this.conditionVal = conditionVal;
		}
	}

	public bool ShouldSerializeConditionVal()
	{
		return __pbn__conditionVal.HasValue;
	}

	public void ResetConditionVal()
	{
		__pbn__conditionVal = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetConditionId();
		ResetConditionVal();
	}
}
