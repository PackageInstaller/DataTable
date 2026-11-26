using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class GrowUpStatus : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__statusId;

	private uint? __pbn__curDurationTime;

	private uint? __pbn__curEnableTime;

	private uint? __pbn__curCount;

	[ProtoMember(1, Name = "status_id")]
	public uint statusId
	{
		get
		{
			return __pbn__statusId.GetValueOrDefault();
		}
		set
		{
			__pbn__statusId = value;
		}
	}

	[ProtoMember(2, Name = "cur_duration_time")]
	public uint curDurationTime
	{
		get
		{
			return __pbn__curDurationTime.GetValueOrDefault();
		}
		set
		{
			__pbn__curDurationTime = value;
		}
	}

	[ProtoMember(3, Name = "cur_enable_time")]
	public uint curEnableTime
	{
		get
		{
			return __pbn__curEnableTime.GetValueOrDefault();
		}
		set
		{
			__pbn__curEnableTime = value;
		}
	}

	[ProtoMember(4, Name = "cur_count")]
	public uint curCount
	{
		get
		{
			return __pbn__curCount.GetValueOrDefault();
		}
		set
		{
			__pbn__curCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetStatusId(uint statusId)
	{
		if (!ProtoPoolBase.CheckDefault(statusId))
		{
			this.statusId = statusId;
		}
	}

	public bool ShouldSerializeStatusId()
	{
		return __pbn__statusId.HasValue;
	}

	public void ResetStatusId()
	{
		__pbn__statusId = null;
	}

	public void SetCurDurationTime(uint curDurationTime)
	{
		if (!ProtoPoolBase.CheckDefault(curDurationTime))
		{
			this.curDurationTime = curDurationTime;
		}
	}

	public bool ShouldSerializeCurDurationTime()
	{
		return __pbn__curDurationTime.HasValue;
	}

	public void ResetCurDurationTime()
	{
		__pbn__curDurationTime = null;
	}

	public void SetCurEnableTime(uint curEnableTime)
	{
		if (!ProtoPoolBase.CheckDefault(curEnableTime))
		{
			this.curEnableTime = curEnableTime;
		}
	}

	public bool ShouldSerializeCurEnableTime()
	{
		return __pbn__curEnableTime.HasValue;
	}

	public void ResetCurEnableTime()
	{
		__pbn__curEnableTime = null;
	}

	public void SetCurCount(uint curCount)
	{
		if (!ProtoPoolBase.CheckDefault(curCount))
		{
			this.curCount = curCount;
		}
	}

	public bool ShouldSerializeCurCount()
	{
		return __pbn__curCount.HasValue;
	}

	public void ResetCurCount()
	{
		__pbn__curCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetStatusId();
		ResetCurDurationTime();
		ResetCurEnableTime();
		ResetCurCount();
	}
}
