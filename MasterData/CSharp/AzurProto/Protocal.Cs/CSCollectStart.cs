using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSCollectStart : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__guid;

	private uint? __pbn__planTime;

	[ProtoMember(1, Name = "guid")]
	public uint guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "plan_time")]
	public uint planTime
	{
		get
		{
			return __pbn__planTime.GetValueOrDefault();
		}
		set
		{
			__pbn__planTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(uint guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetPlanTime(uint planTime)
	{
		if (!ProtoPoolBase.CheckDefault(planTime))
		{
			this.planTime = planTime;
		}
	}

	public bool ShouldSerializePlanTime()
	{
		return __pbn__planTime.HasValue;
	}

	public void ResetPlanTime()
	{
		__pbn__planTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetPlanTime();
	}
}
