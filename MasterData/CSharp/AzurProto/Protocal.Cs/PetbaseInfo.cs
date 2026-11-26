using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class PetbaseInfo : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private byte[] __pbn__petName;

	private ulong? __pbn__guid;

	private uint? __pbn__feature;

	private uint? __pbn__lv;

	private uint? __pbn__configId;

	private uint? __pbn__exp;

	private uint? __pbn__rank;

	private ulong? __pbn__heroId;

	private uint? __pbn__vitality;

	private uint? __pbn__vitalityTime;

	private uint? __pbn__geneticRecombinationTimes;

	private bool? __pbn__isLock;

	private uint? __pbn__geneState;

	private uint? __pbn__urPos;

	private uint? __pbn__speed;

	private uint? __pbn__workStatus;

	private uint? __pbn__workBuild;

	private uint? __pbn__capacityId;

	private uint? __pbn__roulettePos;

	private uint? __pbn__satietyVal;

	private uint? __pbn__canteenId;

	private uint? __pbn__workStartTime;

	private bool? __pbn__workPause;

	private uint? __pbn__boxId;

	private uint? __pbn__grade;

	private uint? __pbn__special;

	private uint? __pbn__baseLv;

	private uint? __pbn__catchItem;

	private uint? __pbn__autoState;

	private uint? __pbn__stationTime;

	private uint? __pbn__favorVal;

	private uint? __pbn__favorLv;

	private uint? __pbn__dailyFavorTime;

	private uint? __pbn__type;

	private uint? __pbn__color;

	private bool? __pbn__stationLock;

	private uint? __pbn__customizedId;

	private uint? __pbn__dailyFavorCount;

	private uint? __pbn__suppressLv;

	private uint? __pbn__originalType;

	private uint? __pbn__tourState;

	private uint? __pbn__colorful;

	private uint? __pbn__wearSkinId;

	private bool? __pbn__workHungry;

	private uint? __pbn__mutationTimes;

	private bool? __pbn__canNotRelease;

	private ulong? __pbn__soulLinkLevel;

	private bool? __pbn__isInitialPartner;

	private uint? __pbn__talentGrade;

	private uint? __pbn__showBuildGuid;

	private uint? __pbn__opsId;

	[ProtoMember(1, Name = "pet_name")]
	public byte[] petName
	{
		get
		{
			return __pbn__petName;
		}
		set
		{
			__pbn__petName = value;
		}
	}

	[ProtoMember(2, Name = "guid")]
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

	[ProtoMember(3, Name = "feature")]
	public uint feature
	{
		get
		{
			return __pbn__feature.GetValueOrDefault();
		}
		set
		{
			__pbn__feature = value;
		}
	}

	[ProtoMember(4, Name = "comprehension")]
	public List<Comprehension> comprehensions { get; } = new List<Comprehension>();

	[ProtoMember(5, Name = "inherent_skills")]
	public List<PetSkillInfo> inherentSkills { get; } = new List<PetSkillInfo>();

	[ProtoMember(6, Name = "lv")]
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

	[ProtoMember(7, Name = "config_id")]
	public uint configId
	{
		get
		{
			return __pbn__configId.GetValueOrDefault();
		}
		set
		{
			__pbn__configId = value;
		}
	}

	[ProtoMember(8, Name = "exp")]
	public uint exp
	{
		get
		{
			return __pbn__exp.GetValueOrDefault();
		}
		set
		{
			__pbn__exp = value;
		}
	}

	[ProtoMember(9, Name = "rank")]
	public uint rank
	{
		get
		{
			return __pbn__rank.GetValueOrDefault();
		}
		set
		{
			__pbn__rank = value;
		}
	}

	[ProtoMember(11, Name = "hero_id")]
	public ulong heroId
	{
		get
		{
			return __pbn__heroId.GetValueOrDefault();
		}
		set
		{
			__pbn__heroId = value;
		}
	}

	[ProtoMember(12, Name = "vitality")]
	public uint vitality
	{
		get
		{
			return __pbn__vitality.GetValueOrDefault();
		}
		set
		{
			__pbn__vitality = value;
		}
	}

	[ProtoMember(13, Name = "vitality_time")]
	public uint vitalityTime
	{
		get
		{
			return __pbn__vitalityTime.GetValueOrDefault();
		}
		set
		{
			__pbn__vitalityTime = value;
		}
	}

	[ProtoMember(14, Name = "genetic_recombination_times")]
	public uint geneticRecombinationTimes
	{
		get
		{
			return __pbn__geneticRecombinationTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__geneticRecombinationTimes = value;
		}
	}

	[ProtoMember(15, Name = "is_lock")]
	public bool isLock
	{
		get
		{
			return __pbn__isLock == true;
		}
		set
		{
			__pbn__isLock = value;
		}
	}

	[ProtoMember(16, Name = "gene_state")]
	public uint geneState
	{
		get
		{
			return __pbn__geneState.GetValueOrDefault();
		}
		set
		{
			__pbn__geneState = value;
		}
	}

	[ProtoMember(17, Name = "gene_infos")]
	public List<NewGeneInfo> geneInfos { get; } = new List<NewGeneInfo>();

	[ProtoMember(18, Name = "ur_pos")]
	public uint urPos
	{
		get
		{
			return __pbn__urPos.GetValueOrDefault();
		}
		set
		{
			__pbn__urPos = value;
		}
	}

	[ProtoMember(19, Name = "speed")]
	public uint speed
	{
		get
		{
			return __pbn__speed.GetValueOrDefault();
		}
		set
		{
			__pbn__speed = value;
		}
	}

	[ProtoMember(21, Name = "work_status")]
	public uint workStatus
	{
		get
		{
			return __pbn__workStatus.GetValueOrDefault();
		}
		set
		{
			__pbn__workStatus = value;
		}
	}

	[ProtoMember(20, Name = "work_build")]
	public uint workBuild
	{
		get
		{
			return __pbn__workBuild.GetValueOrDefault();
		}
		set
		{
			__pbn__workBuild = value;
		}
	}

	[ProtoMember(22, Name = "talent_id")]
	public uint[] talentIds { get; set; }

	[ProtoMember(23, Name = "capacity_id")]
	public uint capacityId
	{
		get
		{
			return __pbn__capacityId.GetValueOrDefault();
		}
		set
		{
			__pbn__capacityId = value;
		}
	}

	[ProtoMember(24, Name = "roulette_pos")]
	public uint roulettePos
	{
		get
		{
			return __pbn__roulettePos.GetValueOrDefault();
		}
		set
		{
			__pbn__roulettePos = value;
		}
	}

	[ProtoMember(25, Name = "satiety_val")]
	public uint satietyVal
	{
		get
		{
			return __pbn__satietyVal.GetValueOrDefault();
		}
		set
		{
			__pbn__satietyVal = value;
		}
	}

	[ProtoMember(26, Name = "canteen_id")]
	public uint canteenId
	{
		get
		{
			return __pbn__canteenId.GetValueOrDefault();
		}
		set
		{
			__pbn__canteenId = value;
		}
	}

	[ProtoMember(27, Name = "work_start_time")]
	public uint workStartTime
	{
		get
		{
			return __pbn__workStartTime.GetValueOrDefault();
		}
		set
		{
			__pbn__workStartTime = value;
		}
	}

	[ProtoMember(28, Name = "work_pause")]
	public bool workPause
	{
		get
		{
			return __pbn__workPause == true;
		}
		set
		{
			__pbn__workPause = value;
		}
	}

	[ProtoMember(29, Name = "box_id")]
	public uint boxId
	{
		get
		{
			return __pbn__boxId.GetValueOrDefault();
		}
		set
		{
			__pbn__boxId = value;
		}
	}

	[ProtoMember(30, Name = "grade")]
	public uint grade
	{
		get
		{
			return __pbn__grade.GetValueOrDefault();
		}
		set
		{
			__pbn__grade = value;
		}
	}

	[ProtoMember(32, Name = "special")]
	public uint special
	{
		get
		{
			return __pbn__special.GetValueOrDefault();
		}
		set
		{
			__pbn__special = value;
		}
	}

	[ProtoMember(33, Name = "base_lv")]
	public uint baseLv
	{
		get
		{
			return __pbn__baseLv.GetValueOrDefault();
		}
		set
		{
			__pbn__baseLv = value;
		}
	}

	[ProtoMember(34, Name = "catch_item")]
	public uint catchItem
	{
		get
		{
			return __pbn__catchItem.GetValueOrDefault();
		}
		set
		{
			__pbn__catchItem = value;
		}
	}

	[ProtoMember(35, Name = "auto_state")]
	public uint autoState
	{
		get
		{
			return __pbn__autoState.GetValueOrDefault();
		}
		set
		{
			__pbn__autoState = value;
		}
	}

	[ProtoMember(36, Name = "station_time")]
	public uint stationTime
	{
		get
		{
			return __pbn__stationTime.GetValueOrDefault();
		}
		set
		{
			__pbn__stationTime = value;
		}
	}

	[ProtoMember(37, Name = "favor_val")]
	public uint favorVal
	{
		get
		{
			return __pbn__favorVal.GetValueOrDefault();
		}
		set
		{
			__pbn__favorVal = value;
		}
	}

	[ProtoMember(38, Name = "favor_lv")]
	public uint favorLv
	{
		get
		{
			return __pbn__favorLv.GetValueOrDefault();
		}
		set
		{
			__pbn__favorLv = value;
		}
	}

	[ProtoMember(39, Name = "daily_favor_time")]
	public uint dailyFavorTime
	{
		get
		{
			return __pbn__dailyFavorTime.GetValueOrDefault();
		}
		set
		{
			__pbn__dailyFavorTime = value;
		}
	}

	[ProtoMember(40, Name = "daily_favor_val")]
	public List<DailyFavorInfo> dailyFavorVals { get; } = new List<DailyFavorInfo>();

	[ProtoMember(41, Name = "type")]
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

	[ProtoMember(42, Name = "color")]
	public uint color
	{
		get
		{
			return __pbn__color.GetValueOrDefault();
		}
		set
		{
			__pbn__color = value;
		}
	}

	[ProtoMember(43, Name = "labor_infos")]
	public List<laborInfo> laborInfos { get; } = new List<laborInfo>();

	[ProtoMember(44, Name = "mutation_info")]
	public MutationGeneInfo mutationInfo { get; set; }

	[ProtoMember(45, Name = "station_lock")]
	public bool stationLock
	{
		get
		{
			return __pbn__stationLock == true;
		}
		set
		{
			__pbn__stationLock = value;
		}
	}

	[ProtoMember(46, Name = "customized_id")]
	public uint customizedId
	{
		get
		{
			return __pbn__customizedId.GetValueOrDefault();
		}
		set
		{
			__pbn__customizedId = value;
		}
	}

	[ProtoMember(47, Name = "daily_favor_count")]
	public uint dailyFavorCount
	{
		get
		{
			return __pbn__dailyFavorCount.GetValueOrDefault();
		}
		set
		{
			__pbn__dailyFavorCount = value;
		}
	}

	[ProtoMember(48, Name = "suppress_lv")]
	public uint suppressLv
	{
		get
		{
			return __pbn__suppressLv.GetValueOrDefault();
		}
		set
		{
			__pbn__suppressLv = value;
		}
	}

	[ProtoMember(49, Name = "original_type")]
	public uint originalType
	{
		get
		{
			return __pbn__originalType.GetValueOrDefault();
		}
		set
		{
			__pbn__originalType = value;
		}
	}

	[ProtoMember(50, Name = "tour_state")]
	public uint tourState
	{
		get
		{
			return __pbn__tourState.GetValueOrDefault();
		}
		set
		{
			__pbn__tourState = value;
		}
	}

	[ProtoMember(51, Name = "colorful")]
	public uint colorful
	{
		get
		{
			return __pbn__colorful.GetValueOrDefault();
		}
		set
		{
			__pbn__colorful = value;
		}
	}

	[ProtoMember(52, Name = "wear_skin_id")]
	public uint wearSkinId
	{
		get
		{
			return __pbn__wearSkinId.GetValueOrDefault();
		}
		set
		{
			__pbn__wearSkinId = value;
		}
	}

	[ProtoMember(53, Name = "work_hungry")]
	public bool workHungry
	{
		get
		{
			return __pbn__workHungry == true;
		}
		set
		{
			__pbn__workHungry = value;
		}
	}

	[ProtoMember(54, Name = "mutation_times")]
	public uint mutationTimes
	{
		get
		{
			return __pbn__mutationTimes.GetValueOrDefault();
		}
		set
		{
			__pbn__mutationTimes = value;
		}
	}

	[ProtoMember(55, Name = "can_not_release")]
	public bool canNotRelease
	{
		get
		{
			return __pbn__canNotRelease == true;
		}
		set
		{
			__pbn__canNotRelease = value;
		}
	}

	[ProtoMember(56, Name = "soul_link_level")]
	public ulong soulLinkLevel
	{
		get
		{
			return __pbn__soulLinkLevel.GetValueOrDefault();
		}
		set
		{
			__pbn__soulLinkLevel = value;
		}
	}

	[ProtoMember(57, Name = "is_initial_partner")]
	public bool isInitialPartner
	{
		get
		{
			return __pbn__isInitialPartner == true;
		}
		set
		{
			__pbn__isInitialPartner = value;
		}
	}

	[ProtoMember(58, Name = "talent_grade")]
	public uint talentGrade
	{
		get
		{
			return __pbn__talentGrade.GetValueOrDefault();
		}
		set
		{
			__pbn__talentGrade = value;
		}
	}

	[ProtoMember(59, Name = "show_build_guid")]
	public uint showBuildGuid
	{
		get
		{
			return __pbn__showBuildGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__showBuildGuid = value;
		}
	}

	[ProtoMember(60, Name = "ops_id")]
	public uint opsId
	{
		get
		{
			return __pbn__opsId.GetValueOrDefault();
		}
		set
		{
			__pbn__opsId = value;
		}
	}

	[ProtoMember(61, Name = "kibo_comprehension")]
	public List<Comprehension> kiboComprehensions { get; } = new List<Comprehension>();

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetPetName(byte[] petName)
	{
		if (!ProtoPoolBase.CheckDefault(petName))
		{
			this.petName = petName;
		}
	}

	public bool ShouldSerializePetName()
	{
		return __pbn__petName != null;
	}

	public void ResetPetName()
	{
		__pbn__petName = null;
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

	public void SetFeature(uint feature)
	{
		if (!ProtoPoolBase.CheckDefault(feature))
		{
			this.feature = feature;
		}
	}

	public bool ShouldSerializeFeature()
	{
		return __pbn__feature.HasValue;
	}

	public void ResetFeature()
	{
		__pbn__feature = null;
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

	public void SetConfigId(uint configId)
	{
		if (!ProtoPoolBase.CheckDefault(configId))
		{
			this.configId = configId;
		}
	}

	public bool ShouldSerializeConfigId()
	{
		return __pbn__configId.HasValue;
	}

	public void ResetConfigId()
	{
		__pbn__configId = null;
	}

	public void SetExp(uint exp)
	{
		if (!ProtoPoolBase.CheckDefault(exp))
		{
			this.exp = exp;
		}
	}

	public bool ShouldSerializeExp()
	{
		return __pbn__exp.HasValue;
	}

	public void ResetExp()
	{
		__pbn__exp = null;
	}

	public void SetRank(uint rank)
	{
		if (!ProtoPoolBase.CheckDefault(rank))
		{
			this.rank = rank;
		}
	}

	public bool ShouldSerializeRank()
	{
		return __pbn__rank.HasValue;
	}

	public void ResetRank()
	{
		__pbn__rank = null;
	}

	public void SetHeroId(ulong heroId)
	{
		if (!ProtoPoolBase.CheckDefault(heroId))
		{
			this.heroId = heroId;
		}
	}

	public bool ShouldSerializeHeroId()
	{
		return __pbn__heroId.HasValue;
	}

	public void ResetHeroId()
	{
		__pbn__heroId = null;
	}

	public void SetVitality(uint vitality)
	{
		if (!ProtoPoolBase.CheckDefault(vitality))
		{
			this.vitality = vitality;
		}
	}

	public bool ShouldSerializeVitality()
	{
		return __pbn__vitality.HasValue;
	}

	public void ResetVitality()
	{
		__pbn__vitality = null;
	}

	public void SetVitalityTime(uint vitalityTime)
	{
		if (!ProtoPoolBase.CheckDefault(vitalityTime))
		{
			this.vitalityTime = vitalityTime;
		}
	}

	public bool ShouldSerializeVitalityTime()
	{
		return __pbn__vitalityTime.HasValue;
	}

	public void ResetVitalityTime()
	{
		__pbn__vitalityTime = null;
	}

	public void SetGeneticRecombinationTimes(uint geneticRecombinationTimes)
	{
		if (!ProtoPoolBase.CheckDefault(geneticRecombinationTimes))
		{
			this.geneticRecombinationTimes = geneticRecombinationTimes;
		}
	}

	public bool ShouldSerializeGeneticRecombinationTimes()
	{
		return __pbn__geneticRecombinationTimes.HasValue;
	}

	public void ResetGeneticRecombinationTimes()
	{
		__pbn__geneticRecombinationTimes = null;
	}

	public void SetIsLock(bool isLock)
	{
		if (!ProtoPoolBase.CheckDefault(isLock))
		{
			this.isLock = isLock;
		}
	}

	public bool ShouldSerializeIsLock()
	{
		return __pbn__isLock.HasValue;
	}

	public void ResetIsLock()
	{
		__pbn__isLock = null;
	}

	public void SetGeneState(uint geneState)
	{
		if (!ProtoPoolBase.CheckDefault(geneState))
		{
			this.geneState = geneState;
		}
	}

	public bool ShouldSerializeGeneState()
	{
		return __pbn__geneState.HasValue;
	}

	public void ResetGeneState()
	{
		__pbn__geneState = null;
	}

	public void SetUrPos(uint urPos)
	{
		if (!ProtoPoolBase.CheckDefault(urPos))
		{
			this.urPos = urPos;
		}
	}

	public bool ShouldSerializeUrPos()
	{
		return __pbn__urPos.HasValue;
	}

	public void ResetUrPos()
	{
		__pbn__urPos = null;
	}

	public void SetSpeed(uint speed)
	{
		if (!ProtoPoolBase.CheckDefault(speed))
		{
			this.speed = speed;
		}
	}

	public bool ShouldSerializeSpeed()
	{
		return __pbn__speed.HasValue;
	}

	public void ResetSpeed()
	{
		__pbn__speed = null;
	}

	public void SetWorkStatus(uint workStatus)
	{
		if (!ProtoPoolBase.CheckDefault(workStatus))
		{
			this.workStatus = workStatus;
		}
	}

	public bool ShouldSerializeWorkStatus()
	{
		return __pbn__workStatus.HasValue;
	}

	public void ResetWorkStatus()
	{
		__pbn__workStatus = null;
	}

	public void SetWorkBuild(uint workBuild)
	{
		if (!ProtoPoolBase.CheckDefault(workBuild))
		{
			this.workBuild = workBuild;
		}
	}

	public bool ShouldSerializeWorkBuild()
	{
		return __pbn__workBuild.HasValue;
	}

	public void ResetWorkBuild()
	{
		__pbn__workBuild = null;
	}

	public void SetCapacityId(uint capacityId)
	{
		if (!ProtoPoolBase.CheckDefault(capacityId))
		{
			this.capacityId = capacityId;
		}
	}

	public bool ShouldSerializeCapacityId()
	{
		return __pbn__capacityId.HasValue;
	}

	public void ResetCapacityId()
	{
		__pbn__capacityId = null;
	}

	public void SetRoulettePos(uint roulettePos)
	{
		if (!ProtoPoolBase.CheckDefault(roulettePos))
		{
			this.roulettePos = roulettePos;
		}
	}

	public bool ShouldSerializeRoulettePos()
	{
		return __pbn__roulettePos.HasValue;
	}

	public void ResetRoulettePos()
	{
		__pbn__roulettePos = null;
	}

	public void SetSatietyVal(uint satietyVal)
	{
		if (!ProtoPoolBase.CheckDefault(satietyVal))
		{
			this.satietyVal = satietyVal;
		}
	}

	public bool ShouldSerializeSatietyVal()
	{
		return __pbn__satietyVal.HasValue;
	}

	public void ResetSatietyVal()
	{
		__pbn__satietyVal = null;
	}

	public void SetCanteenId(uint canteenId)
	{
		if (!ProtoPoolBase.CheckDefault(canteenId))
		{
			this.canteenId = canteenId;
		}
	}

	public bool ShouldSerializeCanteenId()
	{
		return __pbn__canteenId.HasValue;
	}

	public void ResetCanteenId()
	{
		__pbn__canteenId = null;
	}

	public void SetWorkStartTime(uint workStartTime)
	{
		if (!ProtoPoolBase.CheckDefault(workStartTime))
		{
			this.workStartTime = workStartTime;
		}
	}

	public bool ShouldSerializeWorkStartTime()
	{
		return __pbn__workStartTime.HasValue;
	}

	public void ResetWorkStartTime()
	{
		__pbn__workStartTime = null;
	}

	public void SetWorkPause(bool workPause)
	{
		if (!ProtoPoolBase.CheckDefault(workPause))
		{
			this.workPause = workPause;
		}
	}

	public bool ShouldSerializeWorkPause()
	{
		return __pbn__workPause.HasValue;
	}

	public void ResetWorkPause()
	{
		__pbn__workPause = null;
	}

	public void SetBoxId(uint boxId)
	{
		if (!ProtoPoolBase.CheckDefault(boxId))
		{
			this.boxId = boxId;
		}
	}

	public bool ShouldSerializeBoxId()
	{
		return __pbn__boxId.HasValue;
	}

	public void ResetBoxId()
	{
		__pbn__boxId = null;
	}

	public void SetGrade(uint grade)
	{
		if (!ProtoPoolBase.CheckDefault(grade))
		{
			this.grade = grade;
		}
	}

	public bool ShouldSerializeGrade()
	{
		return __pbn__grade.HasValue;
	}

	public void ResetGrade()
	{
		__pbn__grade = null;
	}

	public void SetSpecial(uint special)
	{
		if (!ProtoPoolBase.CheckDefault(special))
		{
			this.special = special;
		}
	}

	public bool ShouldSerializeSpecial()
	{
		return __pbn__special.HasValue;
	}

	public void ResetSpecial()
	{
		__pbn__special = null;
	}

	public void SetBaseLv(uint baseLv)
	{
		if (!ProtoPoolBase.CheckDefault(baseLv))
		{
			this.baseLv = baseLv;
		}
	}

	public bool ShouldSerializeBaseLv()
	{
		return __pbn__baseLv.HasValue;
	}

	public void ResetBaseLv()
	{
		__pbn__baseLv = null;
	}

	public void SetCatchItem(uint catchItem)
	{
		if (!ProtoPoolBase.CheckDefault(catchItem))
		{
			this.catchItem = catchItem;
		}
	}

	public bool ShouldSerializeCatchItem()
	{
		return __pbn__catchItem.HasValue;
	}

	public void ResetCatchItem()
	{
		__pbn__catchItem = null;
	}

	public void SetAutoState(uint autoState)
	{
		if (!ProtoPoolBase.CheckDefault(autoState))
		{
			this.autoState = autoState;
		}
	}

	public bool ShouldSerializeAutoState()
	{
		return __pbn__autoState.HasValue;
	}

	public void ResetAutoState()
	{
		__pbn__autoState = null;
	}

	public void SetStationTime(uint stationTime)
	{
		if (!ProtoPoolBase.CheckDefault(stationTime))
		{
			this.stationTime = stationTime;
		}
	}

	public bool ShouldSerializeStationTime()
	{
		return __pbn__stationTime.HasValue;
	}

	public void ResetStationTime()
	{
		__pbn__stationTime = null;
	}

	public void SetFavorVal(uint favorVal)
	{
		if (!ProtoPoolBase.CheckDefault(favorVal))
		{
			this.favorVal = favorVal;
		}
	}

	public bool ShouldSerializeFavorVal()
	{
		return __pbn__favorVal.HasValue;
	}

	public void ResetFavorVal()
	{
		__pbn__favorVal = null;
	}

	public void SetFavorLv(uint favorLv)
	{
		if (!ProtoPoolBase.CheckDefault(favorLv))
		{
			this.favorLv = favorLv;
		}
	}

	public bool ShouldSerializeFavorLv()
	{
		return __pbn__favorLv.HasValue;
	}

	public void ResetFavorLv()
	{
		__pbn__favorLv = null;
	}

	public void SetDailyFavorTime(uint dailyFavorTime)
	{
		if (!ProtoPoolBase.CheckDefault(dailyFavorTime))
		{
			this.dailyFavorTime = dailyFavorTime;
		}
	}

	public bool ShouldSerializeDailyFavorTime()
	{
		return __pbn__dailyFavorTime.HasValue;
	}

	public void ResetDailyFavorTime()
	{
		__pbn__dailyFavorTime = null;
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

	public void SetColor(uint color)
	{
		if (!ProtoPoolBase.CheckDefault(color))
		{
			this.color = color;
		}
	}

	public bool ShouldSerializeColor()
	{
		return __pbn__color.HasValue;
	}

	public void ResetColor()
	{
		__pbn__color = null;
	}

	public void SetStationLock(bool stationLock)
	{
		if (!ProtoPoolBase.CheckDefault(stationLock))
		{
			this.stationLock = stationLock;
		}
	}

	public bool ShouldSerializeStationLock()
	{
		return __pbn__stationLock.HasValue;
	}

	public void ResetStationLock()
	{
		__pbn__stationLock = null;
	}

	public void SetCustomizedId(uint customizedId)
	{
		if (!ProtoPoolBase.CheckDefault(customizedId))
		{
			this.customizedId = customizedId;
		}
	}

	public bool ShouldSerializeCustomizedId()
	{
		return __pbn__customizedId.HasValue;
	}

	public void ResetCustomizedId()
	{
		__pbn__customizedId = null;
	}

	public void SetDailyFavorCount(uint dailyFavorCount)
	{
		if (!ProtoPoolBase.CheckDefault(dailyFavorCount))
		{
			this.dailyFavorCount = dailyFavorCount;
		}
	}

	public bool ShouldSerializeDailyFavorCount()
	{
		return __pbn__dailyFavorCount.HasValue;
	}

	public void ResetDailyFavorCount()
	{
		__pbn__dailyFavorCount = null;
	}

	public void SetSuppressLv(uint suppressLv)
	{
		if (!ProtoPoolBase.CheckDefault(suppressLv))
		{
			this.suppressLv = suppressLv;
		}
	}

	public bool ShouldSerializeSuppressLv()
	{
		return __pbn__suppressLv.HasValue;
	}

	public void ResetSuppressLv()
	{
		__pbn__suppressLv = null;
	}

	public void SetOriginalType(uint originalType)
	{
		if (!ProtoPoolBase.CheckDefault(originalType))
		{
			this.originalType = originalType;
		}
	}

	public bool ShouldSerializeOriginalType()
	{
		return __pbn__originalType.HasValue;
	}

	public void ResetOriginalType()
	{
		__pbn__originalType = null;
	}

	public void SetTourState(uint tourState)
	{
		if (!ProtoPoolBase.CheckDefault(tourState))
		{
			this.tourState = tourState;
		}
	}

	public bool ShouldSerializeTourState()
	{
		return __pbn__tourState.HasValue;
	}

	public void ResetTourState()
	{
		__pbn__tourState = null;
	}

	public void SetColorful(uint colorful)
	{
		if (!ProtoPoolBase.CheckDefault(colorful))
		{
			this.colorful = colorful;
		}
	}

	public bool ShouldSerializeColorful()
	{
		return __pbn__colorful.HasValue;
	}

	public void ResetColorful()
	{
		__pbn__colorful = null;
	}

	public void SetWearSkinId(uint wearSkinId)
	{
		if (!ProtoPoolBase.CheckDefault(wearSkinId))
		{
			this.wearSkinId = wearSkinId;
		}
	}

	public bool ShouldSerializeWearSkinId()
	{
		return __pbn__wearSkinId.HasValue;
	}

	public void ResetWearSkinId()
	{
		__pbn__wearSkinId = null;
	}

	public void SetWorkHungry(bool workHungry)
	{
		if (!ProtoPoolBase.CheckDefault(workHungry))
		{
			this.workHungry = workHungry;
		}
	}

	public bool ShouldSerializeWorkHungry()
	{
		return __pbn__workHungry.HasValue;
	}

	public void ResetWorkHungry()
	{
		__pbn__workHungry = null;
	}

	public void SetMutationTimes(uint mutationTimes)
	{
		if (!ProtoPoolBase.CheckDefault(mutationTimes))
		{
			this.mutationTimes = mutationTimes;
		}
	}

	public bool ShouldSerializeMutationTimes()
	{
		return __pbn__mutationTimes.HasValue;
	}

	public void ResetMutationTimes()
	{
		__pbn__mutationTimes = null;
	}

	public void SetCanNotRelease(bool canNotRelease)
	{
		if (!ProtoPoolBase.CheckDefault(canNotRelease))
		{
			this.canNotRelease = canNotRelease;
		}
	}

	public bool ShouldSerializeCanNotRelease()
	{
		return __pbn__canNotRelease.HasValue;
	}

	public void ResetCanNotRelease()
	{
		__pbn__canNotRelease = null;
	}

	public void SetSoulLinkLevel(ulong soulLinkLevel)
	{
		if (!ProtoPoolBase.CheckDefault(soulLinkLevel))
		{
			this.soulLinkLevel = soulLinkLevel;
		}
	}

	public bool ShouldSerializeSoulLinkLevel()
	{
		return __pbn__soulLinkLevel.HasValue;
	}

	public void ResetSoulLinkLevel()
	{
		__pbn__soulLinkLevel = null;
	}

	public void SetIsInitialPartner(bool isInitialPartner)
	{
		if (!ProtoPoolBase.CheckDefault(isInitialPartner))
		{
			this.isInitialPartner = isInitialPartner;
		}
	}

	public bool ShouldSerializeIsInitialPartner()
	{
		return __pbn__isInitialPartner.HasValue;
	}

	public void ResetIsInitialPartner()
	{
		__pbn__isInitialPartner = null;
	}

	public void SetTalentGrade(uint talentGrade)
	{
		if (!ProtoPoolBase.CheckDefault(talentGrade))
		{
			this.talentGrade = talentGrade;
		}
	}

	public bool ShouldSerializeTalentGrade()
	{
		return __pbn__talentGrade.HasValue;
	}

	public void ResetTalentGrade()
	{
		__pbn__talentGrade = null;
	}

	public void SetShowBuildGuid(uint showBuildGuid)
	{
		if (!ProtoPoolBase.CheckDefault(showBuildGuid))
		{
			this.showBuildGuid = showBuildGuid;
		}
	}

	public bool ShouldSerializeShowBuildGuid()
	{
		return __pbn__showBuildGuid.HasValue;
	}

	public void ResetShowBuildGuid()
	{
		__pbn__showBuildGuid = null;
	}

	public void SetOpsId(uint opsId)
	{
		if (!ProtoPoolBase.CheckDefault(opsId))
		{
			this.opsId = opsId;
		}
	}

	public bool ShouldSerializeOpsId()
	{
		return __pbn__opsId.HasValue;
	}

	public void ResetOpsId()
	{
		__pbn__opsId = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetPetName();
		ResetGuid();
		ResetFeature();
		foreach (Comprehension comprehension in comprehensions)
		{
			if (comprehension != null)
			{
				ProtoFactory.Recycle(comprehension);
			}
		}
		comprehensions.Clear();
		foreach (PetSkillInfo inherentSkill in inherentSkills)
		{
			if (inherentSkill != null)
			{
				ProtoFactory.Recycle(inherentSkill);
			}
		}
		inherentSkills.Clear();
		ResetLv();
		ResetConfigId();
		ResetExp();
		ResetRank();
		ResetHeroId();
		ResetVitality();
		ResetVitalityTime();
		ResetGeneticRecombinationTimes();
		ResetIsLock();
		ResetGeneState();
		foreach (NewGeneInfo geneInfo in geneInfos)
		{
			if (geneInfo != null)
			{
				ProtoFactory.Recycle(geneInfo);
			}
		}
		geneInfos.Clear();
		ResetUrPos();
		ResetSpeed();
		ResetWorkStatus();
		ResetWorkBuild();
		talentIds = null;
		ResetCapacityId();
		ResetRoulettePos();
		ResetSatietyVal();
		ResetCanteenId();
		ResetWorkStartTime();
		ResetWorkPause();
		ResetBoxId();
		ResetGrade();
		ResetSpecial();
		ResetBaseLv();
		ResetCatchItem();
		ResetAutoState();
		ResetStationTime();
		ResetFavorVal();
		ResetFavorLv();
		ResetDailyFavorTime();
		foreach (DailyFavorInfo dailyFavorVal in dailyFavorVals)
		{
			if (dailyFavorVal != null)
			{
				ProtoFactory.Recycle(dailyFavorVal);
			}
		}
		dailyFavorVals.Clear();
		ResetType();
		ResetColor();
		foreach (laborInfo laborInfo in laborInfos)
		{
			if (laborInfo != null)
			{
				ProtoFactory.Recycle(laborInfo);
			}
		}
		laborInfos.Clear();
		if (mutationInfo != null)
		{
			ProtoFactory.Recycle(mutationInfo);
			mutationInfo = null;
		}
		ResetStationLock();
		ResetCustomizedId();
		ResetDailyFavorCount();
		ResetSuppressLv();
		ResetOriginalType();
		ResetTourState();
		ResetColorful();
		ResetWearSkinId();
		ResetWorkHungry();
		ResetMutationTimes();
		ResetCanNotRelease();
		ResetSoulLinkLevel();
		ResetIsInitialPartner();
		ResetTalentGrade();
		ResetShowBuildGuid();
		ResetOpsId();
		foreach (Comprehension kiboComprehension in kiboComprehensions)
		{
			if (kiboComprehension != null)
			{
				ProtoFactory.Recycle(kiboComprehension);
			}
		}
		kiboComprehensions.Clear();
	}
}
