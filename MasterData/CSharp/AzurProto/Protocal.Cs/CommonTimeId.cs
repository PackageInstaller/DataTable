using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CommonTimeId : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__timeId;

	private ulong? __pbn__startTime;

	private ulong? __pbn__endTime;

	[ProtoMember(1, Name = "time_id")]
	public uint timeId
	{
		get
		{
			return __pbn__timeId.GetValueOrDefault();
		}
		set
		{
			__pbn__timeId = value;
		}
	}

	[ProtoMember(2, Name = "start_time")]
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

	[ProtoMember(3, Name = "end_time")]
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

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTimeId(uint timeId)
	{
		if (!ProtoPoolBase.CheckDefault(timeId))
		{
			this.timeId = timeId;
		}
	}

	public bool ShouldSerializeTimeId()
	{
		return __pbn__timeId.HasValue;
	}

	public void ResetTimeId()
	{
		__pbn__timeId = null;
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

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetTimeId();
		ResetStartTime();
		ResetEndTime();
	}
}
