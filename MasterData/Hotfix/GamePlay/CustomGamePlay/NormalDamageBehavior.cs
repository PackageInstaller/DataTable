#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using cfg;
using cfg.common;

namespace CustomGamePlay;

public class NormalDamageBehavior
{
	private bool isInit;

	public DamageParams DamageParams;

	public DamageEffectParams DamageEffectParams;

	public bool IsOverrideFilterRadius;

	public int TargetFilterType;

	public bool IgnoreDamageRediusCheck;

	public List<int> TbDamageTag;

	public List<int> TbIgnoreTags;

	public List<int> TbAddPassiveGroupList;

	public List<int> TbAddPassiveGroupProbabilityList_Thousand;

	public List<int> TbAddPassiveList;

	public List<int> TbAddPassiveProbabilityList_Thousand;

	public List<int> TbEffectBindModes;

	public List<ENormalDamageBehaviorHitAction> OnHitAction = new List<ENormalDamageBehaviorHitAction>();

	public int MoveConfigID;

	public int MoveDirectionType;

	public List<int> TbMoveParamsB;

	public string AudioEventName;

	public string CreateCameraShake;

	public GamePlayTagContainerCfg GamePlayTagContainer;

	public bool EnableAddDamageOnHit => OnHitAction.Contains(ENormalDamageBehaviorHitAction.AddDamageOnHit);

	public bool EnableAddPassiveGroupOnHit => OnHitAction.Contains(ENormalDamageBehaviorHitAction.AddPassiveGroupOnHit);

	public void OnReset()
	{
		CommonObjectPool.Instance().RecycleToPool(ref GamePlayTagContainer);
		TargetFilterType = 0;
		isInit = false;
		IgnoreDamageRediusCheck = false;
		DamageParams.OnReset();
		DamageEffectParams.OnReset();
		IsOverrideFilterRadius = false;
		TbDamageTag = null;
		TbIgnoreTags = null;
		TbAddPassiveGroupList = null;
		TbAddPassiveGroupProbabilityList_Thousand = null;
		TbAddPassiveList = null;
		TbAddPassiveProbabilityList_Thousand = null;
		TbEffectBindModes = null;
		OnHitAction.Clear();
		MoveConfigID = 0;
		MoveDirectionType = 0;
		TbMoveParamsB = null;
		AudioEventName = string.Empty;
		CreateCameraShake = string.Empty;
	}

	public static Tables CheckAnalysisParam(World world, int damageCfgID)
	{
		Tables tables = world?.GetService<IPbConfigService>(EServiceType.PbConfig).GetTables();
		if (tables == null)
		{
			Log.Error($"[SkillDamage.xlsx]:{damageCfgID} AnalysisParam 初始化流程异常");
			return null;
		}
		if (!tables.TbSkillDamageCfg.DataMap.ContainsKey(damageCfgID))
		{
			return null;
		}
		return tables;
	}

	public void AnalysisParam(World world, Tables tables, int damageCfgID)
	{
		SkillDamageCfg skillDamageCfg = tables.TbSkillDamageCfg.DataMap[damageCfgID];
		TargetFilterType = skillDamageCfg.FilterType;
		TbTargetFilterConfig tbTargetFilterConfig = tables.TbTargetFilterConfig;
		if (!tbTargetFilterConfig.DataMap.ContainsKey(TargetFilterType))
		{
			IgnoreDamageRediusCheck = false;
		}
		else
		{
			TargetFilterConfig targetFilterConfig = tbTargetFilterConfig.DataMap[TargetFilterType];
			IgnoreDamageRediusCheck = targetFilterConfig.ColliderCheckType;
			_ = IgnoreDamageRediusCheck;
		}
		int num = 0;
		int num2 = 3;
		for (int i = 0; i < skillDamageCfg.OnHitAction.Count; i++)
		{
			if (skillDamageCfg.OnHitAction[i] > num && skillDamageCfg.OnHitAction[i] < num2)
			{
				OnHitAction.Add((ENormalDamageBehaviorHitAction)skillDamageCfg.OnHitAction[i]);
			}
		}
		DamageParams = default;
		if (skillDamageCfg.OnDamageParamA.Count >= 3)
		{
			DamageParams.DamageNum = (float)skillDamageCfg.OnDamageParamA[0] / 1000f;
			DamageParams.DamageRateToPlayer = 1f + (float)skillDamageCfg.OnDamageParamA[1] / 1000f;
			DamageParams.DamageRateToMonster = 1f + (float)skillDamageCfg.OnDamageParamA[2] / 1000f;
		}
		TbIgnoreTags = skillDamageCfg.OnDamageParamB;
		DamageParams.bIsCanAttackTeamMate = skillDamageCfg.OnDamageParamC.Count >= 1 && skillDamageCfg.OnDamageParamC[0] == 1;
		DamageParams.IsMaxHealthDamage = skillDamageCfg.OnDamageParamC.Count >= 2 && skillDamageCfg.OnDamageParamC[1] == 1;
		DamageParams.IsRealDamage = skillDamageCfg.OnDamageParamC.Count >= 3 && skillDamageCfg.OnDamageParamC[2] == 1;
		TbDamageTag = skillDamageCfg.OnDamageParamD;
		GamePlayTagContainer = CommonObjectPool.Instance().GetOneObject<GamePlayTagContainerCfg>();
		GamePlayTagContainer.AddTagListToContainer(world, skillDamageCfg.DamageTagList);
		isInit = true;
		DamageEffectParams = new DamageEffectParams
		{
			DamageRadius = (float)skillDamageCfg.DamageRadius * 0.001f,
			EffectIndex = skillDamageCfg.EffectIndex,
			SocketNameIndex = skillDamageCfg.SocketNameIndex,
			HitEffectIndex = skillDamageCfg.HitEffect
		};
		IsOverrideFilterRadius = skillDamageCfg.IsOverrideFilterRadius != 0;
		TbAddPassiveGroupList = skillDamageCfg.OnAddPassiveGroupParamA;
		TbAddPassiveGroupProbabilityList_Thousand = skillDamageCfg.OnAddPassiveGroupParamB;
		TbAddPassiveList = skillDamageCfg.OnAddPassiveParamA;
		TbAddPassiveProbabilityList_Thousand = skillDamageCfg.OnAddPassiveParamB;
		MoveConfigID = ((skillDamageCfg.OnMoveParamA.Count > 0) ? skillDamageCfg.OnMoveParamA[0] : 0);
		MoveDirectionType = ((skillDamageCfg.OnMoveParamA.Count > 1) ? skillDamageCfg.OnMoveParamA[1] : 0);
		TbMoveParamsB = skillDamageCfg.OnMoveParamB;
		AudioEventName = skillDamageCfg.SoundEffectFadein;
		CreateCameraShake = skillDamageCfg.CreateCameraShake;
		TbEffectBindModes = skillDamageCfg.EffectBindMode;
	}
}
