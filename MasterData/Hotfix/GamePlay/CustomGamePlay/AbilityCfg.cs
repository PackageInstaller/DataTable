#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using Entitas;
using cfg.common;

namespace CustomGamePlay;

public class AbilityCfg : IResetable
{
	public int AbilityID;

	public int NetID;

	public AbilityLayer AbilityLayer;

	public uint AbilityPriority;

	public int Level;

	public EAbilityType AbilityType;

	public EAbilitySlotType SlotType;

	public EAbilityInputType InputType;

	public GamePlayTagContainerCfg AbilityTag;

	public GamePlayTagContainerCfg BlockTags;

	public List<int> InitPassiveGroupID = new List<int>();

	public List<int> OnRemovePassiveGroupID = new List<int>();

	public float CdTime;

	public List<int> InitGamePlayTagList = new List<int>();

	public int MaxUsageCount;

	public int InitialCount;

	public float MinUsageBetweenTime;

	public Dictionary<int, float> ActiveTriggerPublicCdForID = new Dictionary<int, float>();

	public Dictionary<EAbilitySlotType, float> ActiveTriggerPublicCdForSlot = new Dictionary<EAbilitySlotType, float>();

	public int PublicCdForSlotType;

	public List<int> SkillPhaseIDList = new List<int>();

	public int TriggerPassiveID;

	public List<int> AbilityRegisterSPCondition = new List<int>();

	public int AbilityListenSPCondition;

	public int AbilitySPConditionFallback;

	public int AbilitySPConditionSuccessLogic;

	public void Init(World world, int abilityID, int abilityLevel)
	{
		AbilityID = abilityID;
		TbAbilityConfig tbAbilityConfig = world.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables().TbAbilityConfig;
		if (tbAbilityConfig.Get(AbilityID, abilityLevel) == null)
		{
			Log.Error($"[AbilityCfg]AbilityCfg doesn't contains AbilityID{AbilityID},Level{abilityLevel},Please Check");
			return;
		}
		AbilityConfig abilityConfig = tbAbilityConfig.Get(AbilityID, abilityLevel);
		NetID = abilityConfig.IdNet;
		AbilityLayer = abilityConfig.AbilityLayer;
		AbilityPriority = (uint)abilityConfig.AbilityPriority;
		AbilityType = (EAbilityType)abilityConfig.AbilityType;
		SlotType = (EAbilitySlotType)abilityConfig.AbilitySlotType;
		InputType = (EAbilityInputType)abilityConfig.AbilityInputType;
		CdTime = (float)abilityConfig.CDTime / 1000f;
		MaxUsageCount = abilityConfig.MaxStoreCount;
		InitialCount = abilityConfig.InitialCount;
		MinUsageBetweenTime = (float)abilityConfig.MinActiveBetweenTime / 1000f;
		PublicCdForSlotType = abilityConfig.PublicCDForSlotType;
		AbilityTag = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		AbilityTag.AddTagListToContainer(world, abilityConfig.AbilityTagList);
		BlockTags = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		BlockTags.AddTagListToContainer(world, abilityConfig.BlockTagList);
		Level = abilityConfig.Level;
		TriggerPassiveID = abilityConfig.TriggerPassiveID;
		AbilityListenSPCondition = abilityConfig.AbilityListenSPCondition;
		AbilitySPConditionFallback = abilityConfig.AbilitySPConditionFallback;
		AbilitySPConditionSuccessLogic = abilityConfig.AbilitySPConditionSuccessLogic;
		InitPassiveGroupID.Clear();
		InitGamePlayTagList.Clear();
		OnRemovePassiveGroupID.Clear();
		ActiveTriggerPublicCdForID.Clear();
		ActiveTriggerPublicCdForSlot.Clear();
		AbilityRegisterSPCondition.Clear();
		InitGamePlayTagList.AddRange(abilityConfig.InitGamePlayTagList);
		InitPassiveGroupID.AddRange(abilityConfig.InitPassiveGroup);
		OnRemovePassiveGroupID.AddRange(abilityConfig.RemovePassiveGroupWhenSkillRemove);
		AbilityRegisterSPCondition.AddRange(abilityConfig.AbilityRegisterSPCondition);
		foreach (KeyValuePair<int, int> item in abilityConfig.ActiveTriggerPublicCDForID)
		{
			ActiveTriggerPublicCdForID.Add(item.Key, (float)item.Value / 1000f);
		}
		foreach (KeyValuePair<int, int> item2 in abilityConfig.ActiveTriggerPublicCDForSlot)
		{
			ActiveTriggerPublicCdForSlot.Add((EAbilitySlotType)item2.Key, (float)item2.Value / 1000f);
		}
		SkillPhaseIDList.AddRange(abilityConfig.SkillPhaseIDList);
	}

	public void Reset()
	{
		CommonObjectPool.Instance().RecycleToPool(ref BlockTags);
		CommonObjectPool.Instance().RecycleToPool(ref AbilityTag);
		AbilityID = -1;
		SlotType = EAbilitySlotType.None;
		InitPassiveGroupID.Clear();
		InitGamePlayTagList.Clear();
		OnRemovePassiveGroupID.Clear();
		CdTime = 0f;
		SkillPhaseIDList.Clear();
		TriggerPassiveID = 0;
		AbilityListenSPCondition = 0;
		AbilitySPConditionFallback = 0;
		AbilitySPConditionSuccessLogic = 0;
		AbilityRegisterSPCondition.Clear();
	}
}
