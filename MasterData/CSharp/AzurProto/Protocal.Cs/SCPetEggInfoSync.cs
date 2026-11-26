using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPetEggInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__freeRewardNum;

	private uint? __pbn__lastFreeTime;

	private uint? __pbn__defaultCatchCardId;

	[ProtoMember(1, Name = "egg_infos")]
	public PetEggBagInfo eggInfos { get; set; }

	[ProtoMember(2, Name = "free_reward_num")]
	public uint freeRewardNum
	{
		get
		{
			return __pbn__freeRewardNum.GetValueOrDefault();
		}
		set
		{
			__pbn__freeRewardNum = value;
		}
	}

	[ProtoMember(3, Name = "last_free_time")]
	public uint lastFreeTime
	{
		get
		{
			return __pbn__lastFreeTime.GetValueOrDefault();
		}
		set
		{
			__pbn__lastFreeTime = value;
		}
	}

	[ProtoMember(4, Name = "default_catch_card_id")]
	public uint defaultCatchCardId
	{
		get
		{
			return __pbn__defaultCatchCardId.GetValueOrDefault();
		}
		set
		{
			__pbn__defaultCatchCardId = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetFreeRewardNum(uint freeRewardNum)
	{
		if (!ProtoPoolBase.CheckDefault(freeRewardNum))
		{
			this.freeRewardNum = freeRewardNum;
		}
	}

	public bool ShouldSerializeFreeRewardNum()
	{
		return __pbn__freeRewardNum.HasValue;
	}

	public void ResetFreeRewardNum()
	{
		__pbn__freeRewardNum = null;
	}

	public void SetLastFreeTime(uint lastFreeTime)
	{
		if (!ProtoPoolBase.CheckDefault(lastFreeTime))
		{
			this.lastFreeTime = lastFreeTime;
		}
	}

	public bool ShouldSerializeLastFreeTime()
	{
		return __pbn__lastFreeTime.HasValue;
	}

	public void ResetLastFreeTime()
	{
		__pbn__lastFreeTime = null;
	}

	public void SetDefaultCatchCardId(uint defaultCatchCardId)
	{
		if (!ProtoPoolBase.CheckDefault(defaultCatchCardId))
		{
			this.defaultCatchCardId = defaultCatchCardId;
		}
	}

	public bool ShouldSerializeDefaultCatchCardId()
	{
		return __pbn__defaultCatchCardId.HasValue;
	}

	public void ResetDefaultCatchCardId()
	{
		__pbn__defaultCatchCardId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (eggInfos != null)
		{
			ProtoFactory.Recycle(eggInfos);
			eggInfos = null;
		}
		ResetFreeRewardNum();
		ResetLastFreeTime();
		ResetDefaultCatchCardId();
	}
}
