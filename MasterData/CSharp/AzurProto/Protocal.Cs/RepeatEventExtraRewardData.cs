using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RepeatEventExtraRewardData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__eventId;

	private uint? __pbn__dailyCount;

	private uint? __pbn__lastTime;

	[ProtoMember(1, Name = "event_id")]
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

	[ProtoMember(2, Name = "daily_count")]
	public uint dailyCount
	{
		get
		{
			return __pbn__dailyCount.GetValueOrDefault();
		}
		set
		{
			__pbn__dailyCount = value;
		}
	}

	[ProtoMember(3, Name = "last_time")]
	public uint lastTime
	{
		get
		{
			return __pbn__lastTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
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

	public void SetDailyCount(uint dailyCount)
	{
		if (!ProtoPoolBase.CheckDefault(dailyCount))
		{
			this.dailyCount = dailyCount;
		}
	}

	public bool ShouldSerializeDailyCount()
	{
		return __pbn__dailyCount.HasValue;
	}

	public void ResetDailyCount()
	{
		__pbn__dailyCount = null;
	}

	public void SetLastTime(uint lastTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastTime))
		{
			this.lastTime = lastTime;
		}
	}

	public bool ShouldSerializeLastTime()
	{
		return __pbn__lastTime.HasValue;
	}

	public void ResetLastTime()
	{
		__pbn__lastTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetEventId();
		ResetDailyCount();
		ResetLastTime();
	}
}
