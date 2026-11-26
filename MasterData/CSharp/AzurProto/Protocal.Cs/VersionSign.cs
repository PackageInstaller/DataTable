using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class VersionSign : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__count;

	private uint? __pbn__time;

	private uint? __pbn__rewardCount;

	[ProtoMember(1, Name = "count")]
	public uint count
	{
		get
		{
			return __pbn__count.GetValueOrDefault();
		}
		set
		{
			__pbn__count = value;
		}
	}

	[ProtoMember(2, Name = "time")]
	public uint time
	{
		get
		{
			return __pbn__time.GetValueOrDefault();
		}
		set
		{
			__pbn__time = value;
		}
	}

	[ProtoMember(3, Name = "reward_count")]
	public uint rewardCount
	{
		get
		{
			return __pbn__rewardCount.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetCount(uint count)
	{
		if (!ProtoPoolBase.CheckDefault(count))
		{
			this.count = count;
		}
	}

	public bool ShouldSerializeCount()
	{
		return __pbn__count.HasValue;
	}

	public void ResetCount()
	{
		__pbn__count = null;
	}

	public void SetTime(uint time)
	{
		if (!ProtoPoolBase.CheckDefault(time))
		{
			this.time = time;
		}
	}

	public bool ShouldSerializeTime()
	{
		return __pbn__time.HasValue;
	}

	public void ResetTime()
	{
		__pbn__time = null;
	}

	public void SetRewardCount(uint rewardCount)
	{
		if (!ProtoPoolBase.CheckDefault(rewardCount))
		{
			this.rewardCount = rewardCount;
		}
	}

	public bool ShouldSerializeRewardCount()
	{
		return __pbn__rewardCount.HasValue;
	}

	public void ResetRewardCount()
	{
		__pbn__rewardCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetCount();
		ResetTime();
		ResetRewardCount();
	}
}
