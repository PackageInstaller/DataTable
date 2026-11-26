using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HomeRanchPetWorkInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__blockId;

	private ulong? __pbn__harvestPet;

	private uint? __pbn__lv;

	private uint? __pbn__dailyBuffEggCount;

	private uint? __pbn__dailyBuffEggResetTime;

	private uint? __pbn__buffProbExtraAccum;

	private uint? __pbn__buffDropEggAccum;

	[ProtoMember(1, Name = "block_id")]
	public uint blockId
	{
		get
		{
			return __pbn__blockId.GetValueOrDefault();
		}
		set
		{
			__pbn__blockId = value;
		}
	}

	[ProtoMember(2, Name = "product_pets")]
	public List<HomeRanchProductPetInfo> productPets { get; } = new List<HomeRanchProductPetInfo>();

	[ProtoMember(3, Name = "harvest_pet")]
	public ulong harvestPet
	{
		get
		{
			return __pbn__harvestPet.GetValueOrDefault();
		}
		set
		{
			__pbn__harvestPet = value;
		}
	}

	[ProtoMember(4, Name = "drops")]
	public List<HomeRanchDropReward> drops { get; } = new List<HomeRanchDropReward>();

	[ProtoMember(5, Name = "eggs")]
	public List<PetEggbaseInfo> eggs { get; } = new List<PetEggbaseInfo>();

	[ProtoMember(6, Name = "stores")]
	public List<CommonItem> stores { get; } = new List<CommonItem>();

	[ProtoMember(7, Name = "lv")]
	public uint lv
	{
		get
		{
			return __pbn__lv.GetValueOrDefault();
		}
		set
		{
			__pbn__lv = value;
		}
	}

	[ProtoMember(8, Name = "daily_buff_egg_count")]
	public uint dailyBuffEggCount
	{
		get
		{
			return __pbn__dailyBuffEggCount.GetValueOrDefault();
		}
		set
		{
			__pbn__dailyBuffEggCount = value;
		}
	}

	[ProtoMember(9, Name = "daily_buff_egg_reset_time")]
	public uint dailyBuffEggResetTime
	{
		get
		{
			return __pbn__dailyBuffEggResetTime.GetValueOrDefault();
		}
		set
		{
			__pbn__dailyBuffEggResetTime = value;
		}
	}

	[ProtoMember(10, Name = "buff_prob_extra_accum")]
	public uint buffProbExtraAccum
	{
		get
		{
			return __pbn__buffProbExtraAccum.GetValueOrDefault();
		}
		set
		{
			__pbn__buffProbExtraAccum = value;
		}
	}

	[ProtoMember(11, Name = "buff_drop_egg_accum")]
	public uint buffDropEggAccum
	{
		get
		{
			return __pbn__buffDropEggAccum.GetValueOrDefault();
		}
		set
		{
			__pbn__buffDropEggAccum = value;
		}
	}

	[ProtoMember(12, Name = "daily_buff_limits")]
	public List<HomeRanchDailyBuffLimit> dailyBuffLimits { get; } = new List<HomeRanchDailyBuffLimit>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetBlockId(uint blockId)
	{
		if (!ProtoPoolBase.CheckDefault(blockId))
		{
			this.blockId = blockId;
		}
	}

	public bool ShouldSerializeBlockId()
	{
		return __pbn__blockId.HasValue;
	}

	public void ResetBlockId()
	{
		__pbn__blockId = null;
	}

	public void SetHarvestPet(ulong harvestPet)
	{
		if (!ProtoPoolBase.CheckDefault(harvestPet))
		{
			this.harvestPet = harvestPet;
		}
	}

	public bool ShouldSerializeHarvestPet()
	{
		return __pbn__harvestPet.HasValue;
	}

	public void ResetHarvestPet()
	{
		__pbn__harvestPet = null;
	}

	public void SetLv(uint lv)
	{
		if (!ProtoPoolBase.CheckDefault(lv))
		{
			this.lv = lv;
		}
	}

	public bool ShouldSerializeLv()
	{
		return __pbn__lv.HasValue;
	}

	public void ResetLv()
	{
		__pbn__lv = null;
	}

	public void SetDailyBuffEggCount(uint dailyBuffEggCount)
	{
		if (!ProtoPoolBase.CheckDefault(dailyBuffEggCount))
		{
			this.dailyBuffEggCount = dailyBuffEggCount;
		}
	}

	public bool ShouldSerializeDailyBuffEggCount()
	{
		return __pbn__dailyBuffEggCount.HasValue;
	}

	public void ResetDailyBuffEggCount()
	{
		__pbn__dailyBuffEggCount = null;
	}

	public void SetDailyBuffEggResetTime(uint dailyBuffEggResetTime)
	{
		if (!ProtoPoolBase.CheckDefault(dailyBuffEggResetTime))
		{
			this.dailyBuffEggResetTime = dailyBuffEggResetTime;
		}
	}

	public bool ShouldSerializeDailyBuffEggResetTime()
	{
		return __pbn__dailyBuffEggResetTime.HasValue;
	}

	public void ResetDailyBuffEggResetTime()
	{
		__pbn__dailyBuffEggResetTime = null;
	}

	public void SetBuffProbExtraAccum(uint buffProbExtraAccum)
	{
		if (!ProtoPoolBase.CheckDefault(buffProbExtraAccum))
		{
			this.buffProbExtraAccum = buffProbExtraAccum;
		}
	}

	public bool ShouldSerializeBuffProbExtraAccum()
	{
		return __pbn__buffProbExtraAccum.HasValue;
	}

	public void ResetBuffProbExtraAccum()
	{
		__pbn__buffProbExtraAccum = null;
	}

	public void SetBuffDropEggAccum(uint buffDropEggAccum)
	{
		if (!ProtoPoolBase.CheckDefault(buffDropEggAccum))
		{
			this.buffDropEggAccum = buffDropEggAccum;
		}
	}

	public bool ShouldSerializeBuffDropEggAccum()
	{
		return __pbn__buffDropEggAccum.HasValue;
	}

	public void ResetBuffDropEggAccum()
	{
		__pbn__buffDropEggAccum = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetBlockId();
		foreach (HomeRanchProductPetInfo productPet in productPets)
		{
			if (productPet != null)
			{
				ProtoFactory.Recycle(productPet);
			}
		}
		productPets.Clear();
		ResetHarvestPet();
		foreach (HomeRanchDropReward drop in drops)
		{
			if (drop != null)
			{
				ProtoFactory.Recycle(drop);
			}
		}
		drops.Clear();
		foreach (PetEggbaseInfo egg in eggs)
		{
			if (egg != null)
			{
				ProtoFactory.Recycle(egg);
			}
		}
		eggs.Clear();
		foreach (CommonItem store in stores)
		{
			if (store != null)
			{
				ProtoFactory.Recycle(store);
			}
		}
		stores.Clear();
		ResetLv();
		ResetDailyBuffEggCount();
		ResetDailyBuffEggResetTime();
		ResetBuffProbExtraAccum();
		ResetBuffDropEggAccum();
		foreach (HomeRanchDailyBuffLimit dailyBuffLimit in dailyBuffLimits)
		{
			if (dailyBuffLimit != null)
			{
				ProtoFactory.Recycle(dailyBuffLimit);
			}
		}
		dailyBuffLimits.Clear();
	}
}
