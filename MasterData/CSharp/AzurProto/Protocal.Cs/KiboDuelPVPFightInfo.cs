using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class KiboDuelPVPFightInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private KiboDuelPVPStatus? __pbn__status;

	private KiboDuelFinType? __pbn__finType;

	private KiboDuelPVPFinReason? __pbn__result;

	private ulong? __pbn__startTime;

	private ulong? __pbn__endTime;

	private ulong? __pbn__stateStartTime;

	private ulong? __pbn__stateEndTime;

	[ProtoMember(1, Name = "status")]
	[DefaultValue(KiboDuelPVPStatus.KiboDuelStatusNone)]
	public KiboDuelPVPStatus status
	{
		get
		{
			return __pbn__status.GetValueOrDefault();
		}
		set
		{
			__pbn__status = value;
		}
	}

	[ProtoMember(2, Name = "fin_type")]
	[DefaultValue(KiboDuelFinType.KiboDuelFinInvalid)]
	public KiboDuelFinType finType
	{
		get
		{
			return __pbn__finType.GetValueOrDefault();
		}
		set
		{
			__pbn__finType = value;
		}
	}

	[ProtoMember(3, Name = "result")]
	[DefaultValue(KiboDuelPVPFinReason.KiboDuelFinReasonInvalid)]
	public KiboDuelPVPFinReason result
	{
		get
		{
			return __pbn__result.GetValueOrDefault();
		}
		set
		{
			__pbn__result = value;
		}
	}

	[ProtoMember(4, Name = "start_time")]
	public ulong startTime
	{
		get
		{
			return __pbn__startTime.GetValueOrDefault();
		}
		set
		{
			__pbn__startTime = value;
		}
	}

	[ProtoMember(5, Name = "end_time")]
	public ulong endTime
	{
		get
		{
			return __pbn__endTime.GetValueOrDefault();
		}
		set
		{
			__pbn__endTime = value;
		}
	}

	[ProtoMember(6, Name = "state_start_time")]
	public ulong stateStartTime
	{
		get
		{
			return __pbn__stateStartTime.GetValueOrDefault();
		}
		set
		{
			__pbn__stateStartTime = value;
		}
	}

	[ProtoMember(7, Name = "state_end_time")]
	public ulong stateEndTime
	{
		get
		{
			return __pbn__stateEndTime.GetValueOrDefault();
		}
		set
		{
			__pbn__stateEndTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStatus(KiboDuelPVPStatus status)
	{
		if (!ProtoPoolBase.CheckDefault(in status))
		{
			this.status = status;
		}
	}

	public bool ShouldSerializeStatus()
	{
		return __pbn__status.HasValue;
	}

	public void ResetStatus()
	{
		__pbn__status = null;
	}

	public void SetFinType(KiboDuelFinType finType)
	{
		if (!ProtoPoolBase.CheckDefault(in finType))
		{
			this.finType = finType;
		}
	}

	public bool ShouldSerializeFinType()
	{
		return __pbn__finType.HasValue;
	}

	public void ResetFinType()
	{
		__pbn__finType = null;
	}

	public void SetResult(KiboDuelPVPFinReason result)
	{
		if (!ProtoPoolBase.CheckDefault(in result))
		{
			this.result = result;
		}
	}

	public bool ShouldSerializeResult()
	{
		return __pbn__result.HasValue;
	}

	public void ResetResult()
	{
		__pbn__result = null;
	}

	public void SetStartTime(ulong startTime)
	{
		if (!ProtoPoolBase.CheckDefault(startTime))
		{
			this.startTime = startTime;
		}
	}

	public bool ShouldSerializeStartTime()
	{
		return __pbn__startTime.HasValue;
	}

	public void ResetStartTime()
	{
		__pbn__startTime = null;
	}

	public void SetEndTime(ulong endTime)
	{
		if (!ProtoPoolBase.CheckDefault(endTime))
		{
			this.endTime = endTime;
		}
	}

	public bool ShouldSerializeEndTime()
	{
		return __pbn__endTime.HasValue;
	}

	public void ResetEndTime()
	{
		__pbn__endTime = null;
	}

	public void SetStateStartTime(ulong stateStartTime)
	{
		if (!ProtoPoolBase.CheckDefault(stateStartTime))
		{
			this.stateStartTime = stateStartTime;
		}
	}

	public bool ShouldSerializeStateStartTime()
	{
		return __pbn__stateStartTime.HasValue;
	}

	public void ResetStateStartTime()
	{
		__pbn__stateStartTime = null;
	}

	public void SetStateEndTime(ulong stateEndTime)
	{
		if (!ProtoPoolBase.CheckDefault(stateEndTime))
		{
			this.stateEndTime = stateEndTime;
		}
	}

	public bool ShouldSerializeStateEndTime()
	{
		return __pbn__stateEndTime.HasValue;
	}

	public void ResetStateEndTime()
	{
		__pbn__stateEndTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStatus();
		ResetFinType();
		ResetResult();
		ResetStartTime();
		ResetEndTime();
		ResetStateStartTime();
		ResetStateEndTime();
	}
}
