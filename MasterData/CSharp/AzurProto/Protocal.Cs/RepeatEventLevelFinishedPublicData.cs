using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RepeatEventLevelFinishedPublicData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__date;

	private uint? __pbn__dailyCount;

	private bool? __pbn__fristPassRewardFetched;

	[ProtoMember(1, Name = "date")]
	public uint date
	{
		get
		{
			return __pbn__date.GetValueOrDefault();
		}
		set
		{
			__pbn__date = value;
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

	[ProtoMember(3, Name = "frist_pass_reward_fetched")]
	public bool fristPassRewardFetched
	{
		get
		{
			return __pbn__fristPassRewardFetched == true;
		}
		set
		{
			__pbn__fristPassRewardFetched = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetDate(uint date)
	{
		if (!ProtoPoolBase.CheckDefault(date))
		{
			this.date = date;
		}
	}

	public bool ShouldSerializeDate()
	{
		return __pbn__date.HasValue;
	}

	public void ResetDate()
	{
		__pbn__date = null;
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

	public void SetFristPassRewardFetched(bool fristPassRewardFetched)
	{
		if (!ProtoPoolBase.CheckDefault(fristPassRewardFetched))
		{
			this.fristPassRewardFetched = fristPassRewardFetched;
		}
	}

	public bool ShouldSerializeFristPassRewardFetched()
	{
		return __pbn__fristPassRewardFetched.HasValue;
	}

	public void ResetFristPassRewardFetched()
	{
		__pbn__fristPassRewardFetched = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetDate();
		ResetDailyCount();
		ResetFristPassRewardFetched();
	}
}
