using System;
using System.ComponentModel;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class RepeatEventLevelFinishedModeSavedData : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__mode;

	private uint? __pbn__starCount;

	private uint? __pbn__passTime;

	private uint? __pbn__bonusRewardDailyCount;

	private uint? __pbn__bonusRewardFetchTime;

	private bool? __pbn__freeStaminaUsed;

	private uint? __pbn__winCount;

	private uint? __pbn__chestCount;

	[ProtoMember(1, Name = "mode")]
	public uint mode
	{
		get
		{
			return __pbn__mode.GetValueOrDefault();
		}
		set
		{
			__pbn__mode = value;
		}
	}

	[ProtoMember(2, Name = "star_count")]
	public uint starCount
	{
		get
		{
			return __pbn__starCount.GetValueOrDefault();
		}
		set
		{
			__pbn__starCount = value;
		}
	}

	[ProtoMember(3, Name = "pass_time")]
	public uint passTime
	{
		get
		{
			return __pbn__passTime.GetValueOrDefault();
		}
		set
		{
			__pbn__passTime = value;
		}
	}

	[ProtoMember(4, Name = "bonus_reward_daily_count")]
	[Obsolete]
	public uint bonusRewardDailyCount
	{
		get
		{
			return __pbn__bonusRewardDailyCount.GetValueOrDefault();
		}
		set
		{
			__pbn__bonusRewardDailyCount = value;
		}
	}

	[ProtoMember(5, Name = "bonus_reward_fetch_time")]
	[Obsolete]
	public uint bonusRewardFetchTime
	{
		get
		{
			return __pbn__bonusRewardFetchTime.GetValueOrDefault();
		}
		set
		{
			__pbn__bonusRewardFetchTime = value;
		}
	}

	[ProtoMember(6, Name = "free_stamina_used")]
	[DefaultValue(false)]
	public bool freeStaminaUsed
	{
		get
		{
			return __pbn__freeStaminaUsed == true;
		}
		set
		{
			__pbn__freeStaminaUsed = value;
		}
	}

	[ProtoMember(7, Name = "win_count")]
	public uint winCount
	{
		get
		{
			return __pbn__winCount.GetValueOrDefault();
		}
		set
		{
			__pbn__winCount = value;
		}
	}

	[ProtoMember(8, Name = "chest_count")]
	public uint chestCount
	{
		get
		{
			return __pbn__chestCount.GetValueOrDefault();
		}
		set
		{
			__pbn__chestCount = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetMode(uint mode)
	{
		if (!ProtoPoolBase.CheckDefault(mode))
		{
			this.mode = mode;
		}
	}

	public bool ShouldSerializeMode()
	{
		return __pbn__mode.HasValue;
	}

	public void ResetMode()
	{
		__pbn__mode = null;
	}

	public void SetStarCount(uint starCount)
	{
		if (!ProtoPoolBase.CheckDefault(starCount))
		{
			this.starCount = starCount;
		}
	}

	public bool ShouldSerializeStarCount()
	{
		return __pbn__starCount.HasValue;
	}

	public void ResetStarCount()
	{
		__pbn__starCount = null;
	}

	public void SetPassTime(uint passTime)
	{
		if (!ProtoPoolBase.CheckDefault(passTime))
		{
			this.passTime = passTime;
		}
	}

	public bool ShouldSerializePassTime()
	{
		return __pbn__passTime.HasValue;
	}

	public void ResetPassTime()
	{
		__pbn__passTime = null;
	}

	public void SetBonusRewardDailyCount(uint bonusRewardDailyCount)
	{
		if (!ProtoPoolBase.CheckDefault(bonusRewardDailyCount))
		{
			this.bonusRewardDailyCount = bonusRewardDailyCount;
		}
	}

	public bool ShouldSerializeBonusRewardDailyCount()
	{
		return __pbn__bonusRewardDailyCount.HasValue;
	}

	public void ResetBonusRewardDailyCount()
	{
		__pbn__bonusRewardDailyCount = null;
	}

	public void SetBonusRewardFetchTime(uint bonusRewardFetchTime)
	{
		if (!ProtoPoolBase.CheckDefault(bonusRewardFetchTime))
		{
			this.bonusRewardFetchTime = bonusRewardFetchTime;
		}
	}

	public bool ShouldSerializeBonusRewardFetchTime()
	{
		return __pbn__bonusRewardFetchTime.HasValue;
	}

	public void ResetBonusRewardFetchTime()
	{
		__pbn__bonusRewardFetchTime = null;
	}

	public void SetFreeStaminaUsed(bool freeStaminaUsed)
	{
		if (!ProtoPoolBase.CheckDefault(freeStaminaUsed))
		{
			this.freeStaminaUsed = freeStaminaUsed;
		}
	}

	public bool ShouldSerializeFreeStaminaUsed()
	{
		return __pbn__freeStaminaUsed.HasValue;
	}

	public void ResetFreeStaminaUsed()
	{
		__pbn__freeStaminaUsed = null;
	}

	public void SetWinCount(uint winCount)
	{
		if (!ProtoPoolBase.CheckDefault(winCount))
		{
			this.winCount = winCount;
		}
	}

	public bool ShouldSerializeWinCount()
	{
		return __pbn__winCount.HasValue;
	}

	public void ResetWinCount()
	{
		__pbn__winCount = null;
	}

	public void SetChestCount(uint chestCount)
	{
		if (!ProtoPoolBase.CheckDefault(chestCount))
		{
			this.chestCount = chestCount;
		}
	}

	public bool ShouldSerializeChestCount()
	{
		return __pbn__chestCount.HasValue;
	}

	public void ResetChestCount()
	{
		__pbn__chestCount = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetMode();
		ResetStarCount();
		ResetPassTime();
		ResetBonusRewardDailyCount();
		ResetBonusRewardFetchTime();
		ResetFreeStaminaUsed();
		ResetWinCount();
		ResetChestCount();
	}
}
