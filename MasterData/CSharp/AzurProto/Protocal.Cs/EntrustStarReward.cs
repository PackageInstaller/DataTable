using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class EntrustStarReward : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__rewardId;

	private uint? __pbn__rewardTime;

	[ProtoMember(1, Name = "reward_id")]
	public uint rewardId
	{
		get
		{
			return __pbn__rewardId.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardId = value;
		}
	}

	[ProtoMember(2, Name = "reward_time")]
	public uint rewardTime
	{
		get
		{
			return __pbn__rewardTime.GetValueOrDefault();
		}
		set
		{
			__pbn__rewardTime = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetRewardId(uint rewardId)
	{
		if (!ProtoPoolBase.CheckDefault(rewardId))
		{
			this.rewardId = rewardId;
		}
	}

	public bool ShouldSerializeRewardId()
	{
		return __pbn__rewardId.HasValue;
	}

	public void ResetRewardId()
	{
		__pbn__rewardId = null;
	}

	public void SetRewardTime(uint rewardTime)
	{
		if (!ProtoPoolBase.CheckDefault(rewardTime))
		{
			this.rewardTime = rewardTime;
		}
	}

	public bool ShouldSerializeRewardTime()
	{
		return __pbn__rewardTime.HasValue;
	}

	public void ResetRewardTime()
	{
		__pbn__rewardTime = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetRewardId();
		ResetRewardTime();
	}
}
