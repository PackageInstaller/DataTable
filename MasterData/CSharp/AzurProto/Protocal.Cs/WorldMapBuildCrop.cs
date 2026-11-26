using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class WorldMapBuildCrop : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__seedId;

	private uint? __pbn__state;

	private uint? __pbn__stateStartTime;

	private uint? __pbn__waterNum;

	private uint? __pbn__waterMax;

	private uint? __pbn__stateFinishTime;

	private ulong? __pbn__waterPet;

	private bool? __pbn__isPlayerWater;

	private uint? __pbn__growCostTime;

	private uint? __pbn__preCostTime;

	private bool? __pbn__isFixed;

	private uint? __pbn__fruitTreeExp;

	private uint? __pbn__fruitGrowWaterNum;

	private uint? __pbn__fruitGrowFinishWaterTime;

	private uint? __pbn__dnaFruitExp;

	private uint? __pbn__dnaFruitDropIndex;

	private uint? __pbn__fieldType;

	private uint? __pbn__mainBuildGuid;

	private uint? __pbn__fruitGrowStartWaterTime;

	private uint? __pbn__growLessReductionBp;

	private uint? __pbn__plantingGrowCostTime;

	private uint? __pbn__plantingPreCostTime;

	private bool? __pbn__waterGrowTimeApplied;

	private uint? __pbn__waterNormalGrowCostTime;

	private uint? __pbn__waterNormalPreCostTime;

	private bool? __pbn__fruitWaterPenaltyApplied;

	[ProtoMember(1, Name = "seed_id")]
	public uint seedId
	{
		get
		{
			return __pbn__seedId.GetValueOrDefault();
		}
		set
		{
			__pbn__seedId = value;
		}
	}

	[ProtoMember(2, Name = "state")]
	public uint state
	{
		get
		{
			return __pbn__state.GetValueOrDefault();
		}
		set
		{
			__pbn__state = value;
		}
	}

	[ProtoMember(3, Name = "state_start_time")]
	public uint stateStartTime
	{
		get
		{
			return __pbn__stateStartTime.GetValueOrDefault();
		}
		set
		{
			__pbn__stateStartTime = value;
		}
	}

	[ProtoMember(4, Name = "water_num")]
	public uint waterNum
	{
		get
		{
			return __pbn__waterNum.GetValueOrDefault();
		}
		set
		{
			__pbn__waterNum = value;
		}
	}

	[ProtoMember(5, Name = "water_max")]
	public uint waterMax
	{
		get
		{
			return __pbn__waterMax.GetValueOrDefault();
		}
		set
		{
			__pbn__waterMax = value;
		}
	}

	[ProtoMember(6, Name = "state_finish_time")]
	public uint stateFinishTime
	{
		get
		{
			return __pbn__stateFinishTime.GetValueOrDefault();
		}
		set
		{
			__pbn__stateFinishTime = value;
		}
	}

	[ProtoMember(7, Name = "water_pet")]
	public ulong waterPet
	{
		get
		{
			return __pbn__waterPet.GetValueOrDefault();
		}
		set
		{
			__pbn__waterPet = value;
		}
	}

	[ProtoMember(8, Name = "is_player_water")]
	public bool isPlayerWater
	{
		get
		{
			return __pbn__isPlayerWater == true;
		}
		set
		{
			__pbn__isPlayerWater = value;
		}
	}

	[ProtoMember(9, Name = "grow_cost_time")]
	public uint growCostTime
	{
		get
		{
			return __pbn__growCostTime.GetValueOrDefault();
		}
		set
		{
			__pbn__growCostTime = value;
		}
	}

	[ProtoMember(10, Name = "pre_cost_time")]
	public uint preCostTime
	{
		get
		{
			return __pbn__preCostTime.GetValueOrDefault();
		}
		set
		{
			__pbn__preCostTime = value;
		}
	}

	[ProtoMember(11, Name = "is_fixed")]
	public bool isFixed
	{
		get
		{
			return __pbn__isFixed == true;
		}
		set
		{
			__pbn__isFixed = value;
		}
	}

	[ProtoMember(12, Name = "fruit_tree_exp")]
	public uint fruitTreeExp
	{
		get
		{
			return __pbn__fruitTreeExp.GetValueOrDefault();
		}
		set
		{
			__pbn__fruitTreeExp = value;
		}
	}

	[ProtoMember(13, Name = "fruit_grow_water_num")]
	public uint fruitGrowWaterNum
	{
		get
		{
			return __pbn__fruitGrowWaterNum.GetValueOrDefault();
		}
		set
		{
			__pbn__fruitGrowWaterNum = value;
		}
	}

	[ProtoMember(14, Name = "fruit_grow_finish_water_time")]
	public uint fruitGrowFinishWaterTime
	{
		get
		{
			return __pbn__fruitGrowFinishWaterTime.GetValueOrDefault();
		}
		set
		{
			__pbn__fruitGrowFinishWaterTime = value;
		}
	}

	[ProtoMember(15, Name = "dna_fruit_exp")]
	public uint dnaFruitExp
	{
		get
		{
			return __pbn__dnaFruitExp.GetValueOrDefault();
		}
		set
		{
			__pbn__dnaFruitExp = value;
		}
	}

	[ProtoMember(16, Name = "dna_fruit_drop_index")]
	public uint dnaFruitDropIndex
	{
		get
		{
			return __pbn__dnaFruitDropIndex.GetValueOrDefault();
		}
		set
		{
			__pbn__dnaFruitDropIndex = value;
		}
	}

	[ProtoMember(17, Name = "dna_fruit_drop_result")]
	public CSHomeHarvestResult dnaFruitDropResult { get; set; }

	[ProtoMember(18, Name = "field_type")]
	public uint fieldType
	{
		get
		{
			return __pbn__fieldType.GetValueOrDefault();
		}
		set
		{
			__pbn__fieldType = value;
		}
	}

	[ProtoMember(19, Name = "main_build_guid")]
	public uint mainBuildGuid
	{
		get
		{
			return __pbn__mainBuildGuid.GetValueOrDefault();
		}
		set
		{
			__pbn__mainBuildGuid = value;
		}
	}

	[ProtoMember(20, Name = "follower_build_guids")]
	public uint[] followerBuildGuids { get; set; }

	[ProtoMember(21, Name = "fruit_grow_start_water_time")]
	public uint fruitGrowStartWaterTime
	{
		get
		{
			return __pbn__fruitGrowStartWaterTime.GetValueOrDefault();
		}
		set
		{
			__pbn__fruitGrowStartWaterTime = value;
		}
	}

	[ProtoMember(22, Name = "drop_result")]
	public CSHomeHarvestResult dropResult { get; set; }

	[ProtoMember(23, Name = "grow_less_reduction_bp")]
	public uint growLessReductionBp
	{
		get
		{
			return __pbn__growLessReductionBp.GetValueOrDefault();
		}
		set
		{
			__pbn__growLessReductionBp = value;
		}
	}

	[ProtoMember(24, Name = "planting_grow_cost_time")]
	public uint plantingGrowCostTime
	{
		get
		{
			return __pbn__plantingGrowCostTime.GetValueOrDefault();
		}
		set
		{
			__pbn__plantingGrowCostTime = value;
		}
	}

	[ProtoMember(25, Name = "planting_pre_cost_time")]
	public uint plantingPreCostTime
	{
		get
		{
			return __pbn__plantingPreCostTime.GetValueOrDefault();
		}
		set
		{
			__pbn__plantingPreCostTime = value;
		}
	}

	[ProtoMember(26, Name = "water_grow_time_applied")]
	public bool waterGrowTimeApplied
	{
		get
		{
			return __pbn__waterGrowTimeApplied == true;
		}
		set
		{
			__pbn__waterGrowTimeApplied = value;
		}
	}

	[ProtoMember(27, Name = "water_normal_grow_cost_time")]
	public uint waterNormalGrowCostTime
	{
		get
		{
			return __pbn__waterNormalGrowCostTime.GetValueOrDefault();
		}
		set
		{
			__pbn__waterNormalGrowCostTime = value;
		}
	}

	[ProtoMember(28, Name = "water_normal_pre_cost_time")]
	public uint waterNormalPreCostTime
	{
		get
		{
			return __pbn__waterNormalPreCostTime.GetValueOrDefault();
		}
		set
		{
			__pbn__waterNormalPreCostTime = value;
		}
	}

	[ProtoMember(29, Name = "fruit_water_penalty_applied")]
	public bool fruitWaterPenaltyApplied
	{
		get
		{
			return __pbn__fruitWaterPenaltyApplied == true;
		}
		set
		{
			__pbn__fruitWaterPenaltyApplied = value;
		}
	}

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetSeedId(uint seedId)
	{
		if (!ProtoPoolBase.CheckDefault(seedId))
		{
			this.seedId = seedId;
		}
	}

	public bool ShouldSerializeSeedId()
	{
		return __pbn__seedId.HasValue;
	}

	public void ResetSeedId()
	{
		__pbn__seedId = null;
	}

	public void SetState(uint state)
	{
		if (!ProtoPoolBase.CheckDefault(state))
		{
			this.state = state;
		}
	}

	public bool ShouldSerializeState()
	{
		return __pbn__state.HasValue;
	}

	public void ResetState()
	{
		__pbn__state = null;
	}

	public void SetStateStartTime(uint stateStartTime)
	{
		if (!ProtoPoolBase.CheckDefault(stateStartTime))
		{
			this.stateStartTime = stateStartTime;
		}
	}

	public bool ShouldSerializeStateStartTime()
	{
		return __pbn__stateStartTime.HasValue;
	}

	public void ResetStateStartTime()
	{
		__pbn__stateStartTime = null;
	}

	public void SetWaterNum(uint waterNum)
	{
		if (!ProtoPoolBase.CheckDefault(waterNum))
		{
			this.waterNum = waterNum;
		}
	}

	public bool ShouldSerializeWaterNum()
	{
		return __pbn__waterNum.HasValue;
	}

	public void ResetWaterNum()
	{
		__pbn__waterNum = null;
	}

	public void SetWaterMax(uint waterMax)
	{
		if (!ProtoPoolBase.CheckDefault(waterMax))
		{
			this.waterMax = waterMax;
		}
	}

	public bool ShouldSerializeWaterMax()
	{
		return __pbn__waterMax.HasValue;
	}

	public void ResetWaterMax()
	{
		__pbn__waterMax = null;
	}

	public void SetStateFinishTime(uint stateFinishTime)
	{
		if (!ProtoPoolBase.CheckDefault(stateFinishTime))
		{
			this.stateFinishTime = stateFinishTime;
		}
	}

	public bool ShouldSerializeStateFinishTime()
	{
		return __pbn__stateFinishTime.HasValue;
	}

	public void ResetStateFinishTime()
	{
		__pbn__stateFinishTime = null;
	}

	public void SetWaterPet(ulong waterPet)
	{
		if (!ProtoPoolBase.CheckDefault(waterPet))
		{
			this.waterPet = waterPet;
		}
	}

	public bool ShouldSerializeWaterPet()
	{
		return __pbn__waterPet.HasValue;
	}

	public void ResetWaterPet()
	{
		__pbn__waterPet = null;
	}

	public void SetIsPlayerWater(bool isPlayerWater)
	{
		if (!ProtoPoolBase.CheckDefault(isPlayerWater))
		{
			this.isPlayerWater = isPlayerWater;
		}
	}

	public bool ShouldSerializeIsPlayerWater()
	{
		return __pbn__isPlayerWater.HasValue;
	}

	public void ResetIsPlayerWater()
	{
		__pbn__isPlayerWater = null;
	}

	public void SetGrowCostTime(uint growCostTime)
	{
		if (!ProtoPoolBase.CheckDefault(growCostTime))
		{
			this.growCostTime = growCostTime;
		}
	}

	public bool ShouldSerializeGrowCostTime()
	{
		return __pbn__growCostTime.HasValue;
	}

	public void ResetGrowCostTime()
	{
		__pbn__growCostTime = null;
	}

	public void SetPreCostTime(uint preCostTime)
	{
		if (!ProtoPoolBase.CheckDefault(preCostTime))
		{
			this.preCostTime = preCostTime;
		}
	}

	public bool ShouldSerializePreCostTime()
	{
		return __pbn__preCostTime.HasValue;
	}

	public void ResetPreCostTime()
	{
		__pbn__preCostTime = null;
	}

	public void SetIsFixed(bool isFixed)
	{
		if (!ProtoPoolBase.CheckDefault(isFixed))
		{
			this.isFixed = isFixed;
		}
	}

	public bool ShouldSerializeIsFixed()
	{
		return __pbn__isFixed.HasValue;
	}

	public void ResetIsFixed()
	{
		__pbn__isFixed = null;
	}

	public void SetFruitTreeExp(uint fruitTreeExp)
	{
		if (!ProtoPoolBase.CheckDefault(fruitTreeExp))
		{
			this.fruitTreeExp = fruitTreeExp;
		}
	}

	public bool ShouldSerializeFruitTreeExp()
	{
		return __pbn__fruitTreeExp.HasValue;
	}

	public void ResetFruitTreeExp()
	{
		__pbn__fruitTreeExp = null;
	}

	public void SetFruitGrowWaterNum(uint fruitGrowWaterNum)
	{
		if (!ProtoPoolBase.CheckDefault(fruitGrowWaterNum))
		{
			this.fruitGrowWaterNum = fruitGrowWaterNum;
		}
	}

	public bool ShouldSerializeFruitGrowWaterNum()
	{
		return __pbn__fruitGrowWaterNum.HasValue;
	}

	public void ResetFruitGrowWaterNum()
	{
		__pbn__fruitGrowWaterNum = null;
	}

	public void SetFruitGrowFinishWaterTime(uint fruitGrowFinishWaterTime)
	{
		if (!ProtoPoolBase.CheckDefault(fruitGrowFinishWaterTime))
		{
			this.fruitGrowFinishWaterTime = fruitGrowFinishWaterTime;
		}
	}

	public bool ShouldSerializeFruitGrowFinishWaterTime()
	{
		return __pbn__fruitGrowFinishWaterTime.HasValue;
	}

	public void ResetFruitGrowFinishWaterTime()
	{
		__pbn__fruitGrowFinishWaterTime = null;
	}

	public void SetDnaFruitExp(uint dnaFruitExp)
	{
		if (!ProtoPoolBase.CheckDefault(dnaFruitExp))
		{
			this.dnaFruitExp = dnaFruitExp;
		}
	}

	public bool ShouldSerializeDnaFruitExp()
	{
		return __pbn__dnaFruitExp.HasValue;
	}

	public void ResetDnaFruitExp()
	{
		__pbn__dnaFruitExp = null;
	}

	public void SetDnaFruitDropIndex(uint dnaFruitDropIndex)
	{
		if (!ProtoPoolBase.CheckDefault(dnaFruitDropIndex))
		{
			this.dnaFruitDropIndex = dnaFruitDropIndex;
		}
	}

	public bool ShouldSerializeDnaFruitDropIndex()
	{
		return __pbn__dnaFruitDropIndex.HasValue;
	}

	public void ResetDnaFruitDropIndex()
	{
		__pbn__dnaFruitDropIndex = null;
	}

	public void SetFieldType(uint fieldType)
	{
		if (!ProtoPoolBase.CheckDefault(fieldType))
		{
			this.fieldType = fieldType;
		}
	}

	public bool ShouldSerializeFieldType()
	{
		return __pbn__fieldType.HasValue;
	}

	public void ResetFieldType()
	{
		__pbn__fieldType = null;
	}

	public void SetMainBuildGuid(uint mainBuildGuid)
	{
		if (!ProtoPoolBase.CheckDefault(mainBuildGuid))
		{
			this.mainBuildGuid = mainBuildGuid;
		}
	}

	public bool ShouldSerializeMainBuildGuid()
	{
		return __pbn__mainBuildGuid.HasValue;
	}

	public void ResetMainBuildGuid()
	{
		__pbn__mainBuildGuid = null;
	}

	public void SetFruitGrowStartWaterTime(uint fruitGrowStartWaterTime)
	{
		if (!ProtoPoolBase.CheckDefault(fruitGrowStartWaterTime))
		{
			this.fruitGrowStartWaterTime = fruitGrowStartWaterTime;
		}
	}

	public bool ShouldSerializeFruitGrowStartWaterTime()
	{
		return __pbn__fruitGrowStartWaterTime.HasValue;
	}

	public void ResetFruitGrowStartWaterTime()
	{
		__pbn__fruitGrowStartWaterTime = null;
	}

	public void SetGrowLessReductionBp(uint growLessReductionBp)
	{
		if (!ProtoPoolBase.CheckDefault(growLessReductionBp))
		{
			this.growLessReductionBp = growLessReductionBp;
		}
	}

	public bool ShouldSerializeGrowLessReductionBp()
	{
		return __pbn__growLessReductionBp.HasValue;
	}

	public void ResetGrowLessReductionBp()
	{
		__pbn__growLessReductionBp = null;
	}

	public void SetPlantingGrowCostTime(uint plantingGrowCostTime)
	{
		if (!ProtoPoolBase.CheckDefault(plantingGrowCostTime))
		{
			this.plantingGrowCostTime = plantingGrowCostTime;
		}
	}

	public bool ShouldSerializePlantingGrowCostTime()
	{
		return __pbn__plantingGrowCostTime.HasValue;
	}

	public void ResetPlantingGrowCostTime()
	{
		__pbn__plantingGrowCostTime = null;
	}

	public void SetPlantingPreCostTime(uint plantingPreCostTime)
	{
		if (!ProtoPoolBase.CheckDefault(plantingPreCostTime))
		{
			this.plantingPreCostTime = plantingPreCostTime;
		}
	}

	public bool ShouldSerializePlantingPreCostTime()
	{
		return __pbn__plantingPreCostTime.HasValue;
	}

	public void ResetPlantingPreCostTime()
	{
		__pbn__plantingPreCostTime = null;
	}

	public void SetWaterGrowTimeApplied(bool waterGrowTimeApplied)
	{
		if (!ProtoPoolBase.CheckDefault(waterGrowTimeApplied))
		{
			this.waterGrowTimeApplied = waterGrowTimeApplied;
		}
	}

	public bool ShouldSerializeWaterGrowTimeApplied()
	{
		return __pbn__waterGrowTimeApplied.HasValue;
	}

	public void ResetWaterGrowTimeApplied()
	{
		__pbn__waterGrowTimeApplied = null;
	}

	public void SetWaterNormalGrowCostTime(uint waterNormalGrowCostTime)
	{
		if (!ProtoPoolBase.CheckDefault(waterNormalGrowCostTime))
		{
			this.waterNormalGrowCostTime = waterNormalGrowCostTime;
		}
	}

	public bool ShouldSerializeWaterNormalGrowCostTime()
	{
		return __pbn__waterNormalGrowCostTime.HasValue;
	}

	public void ResetWaterNormalGrowCostTime()
	{
		__pbn__waterNormalGrowCostTime = null;
	}

	public void SetWaterNormalPreCostTime(uint waterNormalPreCostTime)
	{
		if (!ProtoPoolBase.CheckDefault(waterNormalPreCostTime))
		{
			this.waterNormalPreCostTime = waterNormalPreCostTime;
		}
	}

	public bool ShouldSerializeWaterNormalPreCostTime()
	{
		return __pbn__waterNormalPreCostTime.HasValue;
	}

	public void ResetWaterNormalPreCostTime()
	{
		__pbn__waterNormalPreCostTime = null;
	}

	public void SetFruitWaterPenaltyApplied(bool fruitWaterPenaltyApplied)
	{
		if (!ProtoPoolBase.CheckDefault(fruitWaterPenaltyApplied))
		{
			this.fruitWaterPenaltyApplied = fruitWaterPenaltyApplied;
		}
	}

	public bool ShouldSerializeFruitWaterPenaltyApplied()
	{
		return __pbn__fruitWaterPenaltyApplied.HasValue;
	}

	public void ResetFruitWaterPenaltyApplied()
	{
		__pbn__fruitWaterPenaltyApplied = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		ResetSeedId();
		ResetState();
		ResetStateStartTime();
		ResetWaterNum();
		ResetWaterMax();
		ResetStateFinishTime();
		ResetWaterPet();
		ResetIsPlayerWater();
		ResetGrowCostTime();
		ResetPreCostTime();
		ResetIsFixed();
		ResetFruitTreeExp();
		ResetFruitGrowWaterNum();
		ResetFruitGrowFinishWaterTime();
		ResetDnaFruitExp();
		ResetDnaFruitDropIndex();
		if (dnaFruitDropResult != null)
		{
			ProtoFactory.Recycle(dnaFruitDropResult);
			dnaFruitDropResult = null;
		}
		ResetFieldType();
		ResetMainBuildGuid();
		followerBuildGuids = null;
		ResetFruitGrowStartWaterTime();
		if (dropResult != null)
		{
			ProtoFactory.Recycle(dropResult);
			dropResult = null;
		}
		ResetGrowLessReductionBp();
		ResetPlantingGrowCostTime();
		ResetPlantingPreCostTime();
		ResetWaterGrowTimeApplied();
		ResetWaterNormalGrowCostTime();
		ResetWaterNormalPreCostTime();
		ResetFruitWaterPenaltyApplied();
	}
}
