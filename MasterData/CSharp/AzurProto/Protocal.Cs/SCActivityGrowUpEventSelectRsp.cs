using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCActivityGrowUpEventSelectRsp : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__activityId;

	private uint? __pbn__eventId;

	private uint? __pbn__optionalId;

	private bool? __pbn__isIdentifySuccess;

	[ProtoMember(1, Name = "activity_id")]
	public uint activityId
	{
		get
		{
			return __pbn__activityId.GetValueOrDefault();
		}
		set
		{
			__pbn__activityId = value;
		}
	}

	[ProtoMember(2, Name = "event_id")]
	public uint eventId
	{
		get
		{
			return __pbn__eventId.GetValueOrDefault();
		}
		set
		{
			__pbn__eventId = value;
		}
	}

	[ProtoMember(3, Name = "optional_id")]
	public uint optionalId
	{
		get
		{
			return __pbn__optionalId.GetValueOrDefault();
		}
		set
		{
			__pbn__optionalId = value;
		}
	}

	[ProtoMember(4, Name = "is_identify_success")]
	public bool isIdentifySuccess
	{
		get
		{
			return __pbn__isIdentifySuccess == true;
		}
		set
		{
			__pbn__isIdentifySuccess = value;
		}
	}

	[ProtoMember(5, Name = "check_result")]
	public ATCheckResult checkResult { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetActivityId(uint activityId)
	{
		if (!ProtoPoolBase.CheckDefault(activityId))
		{
			this.activityId = activityId;
		}
	}

	public bool ShouldSerializeActivityId()
	{
		return __pbn__activityId.HasValue;
	}

	public void ResetActivityId()
	{
		__pbn__activityId = null;
	}

	public void SetEventId(uint eventId)
	{
		if (!ProtoPoolBase.CheckDefault(eventId))
		{
			this.eventId = eventId;
		}
	}

	public bool ShouldSerializeEventId()
	{
		return __pbn__eventId.HasValue;
	}

	public void ResetEventId()
	{
		__pbn__eventId = null;
	}

	public void SetOptionalId(uint optionalId)
	{
		if (!ProtoPoolBase.CheckDefault(optionalId))
		{
			this.optionalId = optionalId;
		}
	}

	public bool ShouldSerializeOptionalId()
	{
		return __pbn__optionalId.HasValue;
	}

	public void ResetOptionalId()
	{
		__pbn__optionalId = null;
	}

	public void SetIsIdentifySuccess(bool isIdentifySuccess)
	{
		if (!ProtoPoolBase.CheckDefault(isIdentifySuccess))
		{
			this.isIdentifySuccess = isIdentifySuccess;
		}
	}

	public bool ShouldSerializeIsIdentifySuccess()
	{
		return __pbn__isIdentifySuccess.HasValue;
	}

	public void ResetIsIdentifySuccess()
	{
		__pbn__isIdentifySuccess = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetActivityId();
		ResetEventId();
		ResetOptionalId();
		ResetIsIdentifySuccess();
		if (checkResult != null)
		{
			ProtoFactory.Recycle(checkResult);
			checkResult = null;
		}
	}
}
