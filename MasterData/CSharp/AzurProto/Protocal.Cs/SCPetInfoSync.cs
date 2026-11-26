using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class SCPetInfoSync : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__freeRewardNum;

	private uint? __pbn__lastFreeTime;

	private uint? __pbn__wPetLen;

	private uint? __pbn__firstChoosePet;

	[ProtoMember(1, Name = "pet_infos")]
	public PetBagInfo petInfos { get; set; }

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

	[ProtoMember(5, Name = "record_pets")]
	public uint[] recordPets { get; set; }

	[ProtoMember(6, Name = "lock_box_id")]
	public uint[] lockBoxIds { get; set; }

	[ProtoMember(7, Name = "w_pet_len")]
	public uint wPetLen
	{
		get
		{
			return __pbn__wPetLen.GetValueOrDefault();
		}
		set
		{
			__pbn__wPetLen = value;
		}
	}

	[ProtoMember(8, Name = "first_choose_pet")]
	public uint firstChoosePet
	{
		get
		{
			return __pbn__firstChoosePet.GetValueOrDefault();
		}
		set
		{
			__pbn__firstChoosePet = value;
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

	public void SetWPetLen(uint wPetLen)
	{
		if (!ProtoPoolBase.CheckDefault(wPetLen))
		{
			this.wPetLen = wPetLen;
		}
	}

	public bool ShouldSerializeWPetLen()
	{
		return __pbn__wPetLen.HasValue;
	}

	public void ResetWPetLen()
	{
		__pbn__wPetLen = null;
	}

	public void SetFirstChoosePet(uint firstChoosePet)
	{
		if (!ProtoPoolBase.CheckDefault(firstChoosePet))
		{
			this.firstChoosePet = firstChoosePet;
		}
	}

	public bool ShouldSerializeFirstChoosePet()
	{
		return __pbn__firstChoosePet.HasValue;
	}

	public void ResetFirstChoosePet()
	{
		__pbn__firstChoosePet = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		if (petInfos != null)
		{
			ProtoFactory.Recycle(petInfos);
			petInfos = null;
		}
		ResetFreeRewardNum();
		ResetLastFreeTime();
		recordPets = null;
		lockBoxIds = null;
		ResetWPetLen();
		ResetFirstChoosePet();
	}
}
