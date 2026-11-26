using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class HeroItemInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private ulong? __pbn__guid;

	private uint? __pbn__heroLv;

	private uint? __pbn__heroExp;

	private uint? __pbn__heroRank;

	private uint? __pbn__wguid;

	private uint? __pbn__heroStar;

	private uint? __pbn__waguid;

	private ulong? __pbn__petId;

	private uint? __pbn__favorabilityExp;

	private uint? __pbn__favorabilityLv;

	private bool? __pbn__trail;

	private uint? __pbn__confId;

	private uint? __pbn__type;

	private ulong? __pbn__trialPet;

	private ulong? __pbn__heroRankReward;

	private uint? __pbn__fightFavorabilityExp;

	private uint? __pbn__dormId;

	private uint? __pbn__dailyGiftNum;

	private uint? __pbn__heroGrade;

	private uint? __pbn__heroSkin;

	private uint? __pbn__charKiboState;

	private ulong? __pbn__ornamentSetId;

	private long? __pbn__ornamentSetDay;

	[ProtoMember(1, Name = "guid")]
	public ulong guid
	{
		get
		{
			return __pbn__guid.GetValueOrDefault();
		}
		set
		{
			__pbn__guid = value;
		}
	}

	[ProtoMember(2, Name = "hero_lv")]
	public uint heroLv
	{
		get
		{
			return __pbn__heroLv.GetValueOrDefault();
		}
		set
		{
			__pbn__heroLv = value;
		}
	}

	[ProtoMember(3, Name = "hero_exp")]
	public uint heroExp
	{
		get
		{
			return __pbn__heroExp.GetValueOrDefault();
		}
		set
		{
			__pbn__heroExp = value;
		}
	}

	[ProtoMember(4, Name = "hero_rank")]
	public uint heroRank
	{
		get
		{
			return __pbn__heroRank.GetValueOrDefault();
		}
		set
		{
			__pbn__heroRank = value;
		}
	}

	[ProtoMember(5, Name = "wguid")]
	public uint wguid
	{
		get
		{
			return __pbn__wguid.GetValueOrDefault();
		}
		set
		{
			__pbn__wguid = value;
		}
	}

	[ProtoMember(6, Name = "system_skill_levels")]
	public uint[] systemSkillLevels { get; set; }

	[ProtoMember(7, Name = "hero_star")]
	public uint heroStar
	{
		get
		{
			return __pbn__heroStar.GetValueOrDefault();
		}
		set
		{
			__pbn__heroStar = value;
		}
	}

	[ProtoMember(9, Name = "oguid")]
	public uint[] oguids { get; set; }

	[ProtoMember(10, Name = "waguid")]
	public uint waguid
	{
		get
		{
			return __pbn__waguid.GetValueOrDefault();
		}
		set
		{
			__pbn__waguid = value;
		}
	}

	[ProtoMember(12, Name = "pet_id")]
	public ulong petId
	{
		get
		{
			return __pbn__petId.GetValueOrDefault();
		}
		set
		{
			__pbn__petId = value;
		}
	}

	[ProtoMember(13, Name = "favorability_exp")]
	public uint favorabilityExp
	{
		get
		{
			return __pbn__favorabilityExp.GetValueOrDefault();
		}
		set
		{
			__pbn__favorabilityExp = value;
		}
	}

	[ProtoMember(14, Name = "favorability_lv")]
	public uint favorabilityLv
	{
		get
		{
			return __pbn__favorabilityLv.GetValueOrDefault();
		}
		set
		{
			__pbn__favorabilityLv = value;
		}
	}

	[ProtoMember(15, Name = "trail")]
	public bool trail
	{
		get
		{
			return __pbn__trail == true;
		}
		set
		{
			__pbn__trail = value;
		}
	}

	[ProtoMember(16, Name = "conf_id")]
	public uint confId
	{
		get
		{
			return __pbn__confId.GetValueOrDefault();
		}
		set
		{
			__pbn__confId = value;
		}
	}

	[ProtoMember(17, Name = "store_favor_rewards")]
	public uint[] storeFavorRewards { get; set; }

	[ProtoMember(18, Name = "rune_ids")]
	public uint[] runeIds { get; set; }

	[ProtoMember(19, Name = "type")]
	public uint type
	{
		get
		{
			return __pbn__type.GetValueOrDefault();
		}
		set
		{
			__pbn__type = value;
		}
	}

	[ProtoMember(20, Name = "trial_pet")]
	public ulong trialPet
	{
		get
		{
			return __pbn__trialPet.GetValueOrDefault();
		}
		set
		{
			__pbn__trialPet = value;
		}
	}

	[ProtoMember(21, Name = "hero_rank_reward")]
	public ulong heroRankReward
	{
		get
		{
			return __pbn__heroRankReward.GetValueOrDefault();
		}
		set
		{
			__pbn__heroRankReward = value;
		}
	}

	[ProtoMember(22, Name = "furnitures")]
	public uint[] furnitures { get; set; }

	[ProtoMember(23, Name = "fight_favorability_exp")]
	public uint fightFavorabilityExp
	{
		get
		{
			return __pbn__fightFavorabilityExp.GetValueOrDefault();
		}
		set
		{
			__pbn__fightFavorabilityExp = value;
		}
	}

	[ProtoMember(24, Name = "dorm_id")]
	public uint dormId
	{
		get
		{
			return __pbn__dormId.GetValueOrDefault();
		}
		set
		{
			__pbn__dormId = value;
		}
	}

	[ProtoMember(25, Name = "daily_gift_num")]
	public uint dailyGiftNum
	{
		get
		{
			return __pbn__dailyGiftNum.GetValueOrDefault();
		}
		set
		{
			__pbn__dailyGiftNum = value;
		}
	}

	[ProtoMember(26, Name = "hero_grade")]
	public uint heroGrade
	{
		get
		{
			return __pbn__heroGrade.GetValueOrDefault();
		}
		set
		{
			__pbn__heroGrade = value;
		}
	}

	[ProtoMember(27, Name = "hero_skin")]
	public uint heroSkin
	{
		get
		{
			return __pbn__heroSkin.GetValueOrDefault();
		}
		set
		{
			__pbn__heroSkin = value;
		}
	}

	[ProtoMember(28, Name = "char_kibo_state")]
	public uint charKiboState
	{
		get
		{
			return __pbn__charKiboState.GetValueOrDefault();
		}
		set
		{
			__pbn__charKiboState = value;
		}
	}

	[ProtoMember(29, Name = "ornament_set_id")]
	public ulong ornamentSetId
	{
		get
		{
			return __pbn__ornamentSetId.GetValueOrDefault();
		}
		set
		{
			__pbn__ornamentSetId = value;
		}
	}

	[ProtoMember(30, Name = "ornament_set_day")]
	public long ornamentSetDay
	{
		get
		{
			return __pbn__ornamentSetDay.GetValueOrDefault();
		}
		set
		{
			__pbn__ornamentSetDay = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetGuid(ulong guid)
	{
		if (!ProtoPoolBase.CheckDefault(guid))
		{
			this.guid = guid;
		}
	}

	public bool ShouldSerializeGuid()
	{
		return __pbn__guid.HasValue;
	}

	public void ResetGuid()
	{
		__pbn__guid = null;
	}

	public void SetHeroLv(uint heroLv)
	{
		if (!ProtoPoolBase.CheckDefault(heroLv))
		{
			this.heroLv = heroLv;
		}
	}

	public bool ShouldSerializeHeroLv()
	{
		return __pbn__heroLv.HasValue;
	}

	public void ResetHeroLv()
	{
		__pbn__heroLv = null;
	}

	public void SetHeroExp(uint heroExp)
	{
		if (!ProtoPoolBase.CheckDefault(heroExp))
		{
			this.heroExp = heroExp;
		}
	}

	public bool ShouldSerializeHeroExp()
	{
		return __pbn__heroExp.HasValue;
	}

	public void ResetHeroExp()
	{
		__pbn__heroExp = null;
	}

	public void SetHeroRank(uint heroRank)
	{
		if (!ProtoPoolBase.CheckDefault(heroRank))
		{
			this.heroRank = heroRank;
		}
	}

	public bool ShouldSerializeHeroRank()
	{
		return __pbn__heroRank.HasValue;
	}

	public void ResetHeroRank()
	{
		__pbn__heroRank = null;
	}

	public void SetWguid(uint wguid)
	{
		if (!ProtoPoolBase.CheckDefault(wguid))
		{
			this.wguid = wguid;
		}
	}

	public bool ShouldSerializeWguid()
	{
		return __pbn__wguid.HasValue;
	}

	public void ResetWguid()
	{
		__pbn__wguid = null;
	}

	public void SetHeroStar(uint heroStar)
	{
		if (!ProtoPoolBase.CheckDefault(heroStar))
		{
			this.heroStar = heroStar;
		}
	}

	public bool ShouldSerializeHeroStar()
	{
		return __pbn__heroStar.HasValue;
	}

	public void ResetHeroStar()
	{
		__pbn__heroStar = null;
	}

	public void SetWaguid(uint waguid)
	{
		if (!ProtoPoolBase.CheckDefault(waguid))
		{
			this.waguid = waguid;
		}
	}

	public bool ShouldSerializeWaguid()
	{
		return __pbn__waguid.HasValue;
	}

	public void ResetWaguid()
	{
		__pbn__waguid = null;
	}

	public void SetPetId(ulong petId)
	{
		if (!ProtoPoolBase.CheckDefault(petId))
		{
			this.petId = petId;
		}
	}

	public bool ShouldSerializePetId()
	{
		return __pbn__petId.HasValue;
	}

	public void ResetPetId()
	{
		__pbn__petId = null;
	}

	public void SetFavorabilityExp(uint favorabilityExp)
	{
		if (!ProtoPoolBase.CheckDefault(favorabilityExp))
		{
			this.favorabilityExp = favorabilityExp;
		}
	}

	public bool ShouldSerializeFavorabilityExp()
	{
		return __pbn__favorabilityExp.HasValue;
	}

	public void ResetFavorabilityExp()
	{
		__pbn__favorabilityExp = null;
	}

	public void SetFavorabilityLv(uint favorabilityLv)
	{
		if (!ProtoPoolBase.CheckDefault(favorabilityLv))
		{
			this.favorabilityLv = favorabilityLv;
		}
	}

	public bool ShouldSerializeFavorabilityLv()
	{
		return __pbn__favorabilityLv.HasValue;
	}

	public void ResetFavorabilityLv()
	{
		__pbn__favorabilityLv = null;
	}

	public void SetTrail(bool trail)
	{
		if (!ProtoPoolBase.CheckDefault(trail))
		{
			this.trail = trail;
		}
	}

	public bool ShouldSerializeTrail()
	{
		return __pbn__trail.HasValue;
	}

	public void ResetTrail()
	{
		__pbn__trail = null;
	}

	public void SetConfId(uint confId)
	{
		if (!ProtoPoolBase.CheckDefault(confId))
		{
			this.confId = confId;
		}
	}

	public bool ShouldSerializeConfId()
	{
		return __pbn__confId.HasValue;
	}

	public void ResetConfId()
	{
		__pbn__confId = null;
	}

	public void SetType(uint type)
	{
		if (!ProtoPoolBase.CheckDefault(type))
		{
			this.type = type;
		}
	}

	public bool ShouldSerializeType()
	{
		return __pbn__type.HasValue;
	}

	public void ResetType()
	{
		__pbn__type = null;
	}

	public void SetTrialPet(ulong trialPet)
	{
		if (!ProtoPoolBase.CheckDefault(trialPet))
		{
			this.trialPet = trialPet;
		}
	}

	public bool ShouldSerializeTrialPet()
	{
		return __pbn__trialPet.HasValue;
	}

	public void ResetTrialPet()
	{
		__pbn__trialPet = null;
	}

	public void SetHeroRankReward(ulong heroRankReward)
	{
		if (!ProtoPoolBase.CheckDefault(heroRankReward))
		{
			this.heroRankReward = heroRankReward;
		}
	}

	public bool ShouldSerializeHeroRankReward()
	{
		return __pbn__heroRankReward.HasValue;
	}

	public void ResetHeroRankReward()
	{
		__pbn__heroRankReward = null;
	}

	public void SetFightFavorabilityExp(uint fightFavorabilityExp)
	{
		if (!ProtoPoolBase.CheckDefault(fightFavorabilityExp))
		{
			this.fightFavorabilityExp = fightFavorabilityExp;
		}
	}

	public bool ShouldSerializeFightFavorabilityExp()
	{
		return __pbn__fightFavorabilityExp.HasValue;
	}

	public void ResetFightFavorabilityExp()
	{
		__pbn__fightFavorabilityExp = null;
	}

	public void SetDormId(uint dormId)
	{
		if (!ProtoPoolBase.CheckDefault(dormId))
		{
			this.dormId = dormId;
		}
	}

	public bool ShouldSerializeDormId()
	{
		return __pbn__dormId.HasValue;
	}

	public void ResetDormId()
	{
		__pbn__dormId = null;
	}

	public void SetDailyGiftNum(uint dailyGiftNum)
	{
		if (!ProtoPoolBase.CheckDefault(dailyGiftNum))
		{
			this.dailyGiftNum = dailyGiftNum;
		}
	}

	public bool ShouldSerializeDailyGiftNum()
	{
		return __pbn__dailyGiftNum.HasValue;
	}

	public void ResetDailyGiftNum()
	{
		__pbn__dailyGiftNum = null;
	}

	public void SetHeroGrade(uint heroGrade)
	{
		if (!ProtoPoolBase.CheckDefault(heroGrade))
		{
			this.heroGrade = heroGrade;
		}
	}

	public bool ShouldSerializeHeroGrade()
	{
		return __pbn__heroGrade.HasValue;
	}

	public void ResetHeroGrade()
	{
		__pbn__heroGrade = null;
	}

	public void SetHeroSkin(uint heroSkin)
	{
		if (!ProtoPoolBase.CheckDefault(heroSkin))
		{
			this.heroSkin = heroSkin;
		}
	}

	public bool ShouldSerializeHeroSkin()
	{
		return __pbn__heroSkin.HasValue;
	}

	public void ResetHeroSkin()
	{
		__pbn__heroSkin = null;
	}

	public void SetCharKiboState(uint charKiboState)
	{
		if (!ProtoPoolBase.CheckDefault(charKiboState))
		{
			this.charKiboState = charKiboState;
		}
	}

	public bool ShouldSerializeCharKiboState()
	{
		return __pbn__charKiboState.HasValue;
	}

	public void ResetCharKiboState()
	{
		__pbn__charKiboState = null;
	}

	public void SetOrnamentSetId(ulong ornamentSetId)
	{
		if (!ProtoPoolBase.CheckDefault(ornamentSetId))
		{
			this.ornamentSetId = ornamentSetId;
		}
	}

	public bool ShouldSerializeOrnamentSetId()
	{
		return __pbn__ornamentSetId.HasValue;
	}

	public void ResetOrnamentSetId()
	{
		__pbn__ornamentSetId = null;
	}

	public void SetOrnamentSetDay(long ornamentSetDay)
	{
		if (!ProtoPoolBase.CheckDefault(ornamentSetDay))
		{
			this.ornamentSetDay = ornamentSetDay;
		}
	}

	public bool ShouldSerializeOrnamentSetDay()
	{
		return __pbn__ornamentSetDay.HasValue;
	}

	public void ResetOrnamentSetDay()
	{
		__pbn__ornamentSetDay = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetGuid();
		ResetHeroLv();
		ResetHeroExp();
		ResetHeroRank();
		ResetWguid();
		systemSkillLevels = null;
		ResetHeroStar();
		oguids = null;
		ResetWaguid();
		ResetPetId();
		ResetFavorabilityExp();
		ResetFavorabilityLv();
		ResetTrail();
		ResetConfId();
		storeFavorRewards = null;
		runeIds = null;
		ResetType();
		ResetTrialPet();
		ResetHeroRankReward();
		furnitures = null;
		ResetFightFavorabilityExp();
		ResetDormId();
		ResetDailyGiftNum();
		ResetHeroGrade();
		ResetHeroSkin();
		ResetCharKiboState();
		ResetOrnamentSetId();
		ResetOrnamentSetDay();
	}
}
