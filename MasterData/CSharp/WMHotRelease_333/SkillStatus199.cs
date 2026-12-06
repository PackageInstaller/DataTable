using System.Collections.Generic;
using UnityEngine;

public class SkillStatus199 : BaseSkillStatus
{
	private int _changeDestroyPercent;

	private int _splashForcePercent;

	private int _calcDefensePercent;

	public override void InitStatus(BaseUnitCtrl attacker, BaseUnitCtrl target, MapGridItemCtrl gridTarget, StatusData statusData, SkillStatusInfo statusInfo)
	{
		base.InitStatus(attacker, target, gridTarget, statusData, statusInfo);
		_changeDestroyPercent = int.Parse(_statusInfo.ParamArr[0]);
		_splashForcePercent = int.Parse(_statusInfo.ParamArr[1]);
		_calcDefensePercent = int.Parse(_statusInfo.ParamArr[2]);
		InitEventListenerInfo(43, OnBeforeDamage, this);
		InitEventListenerInfo(59, OnAfterDamage, this);
	}

	public override void Execute(PerformData performData)
	{
		base.Execute(performData);
		AddEventListener(performData, 43);
		AddEventListener(performData, 59);
	}

	public override void OnDisable(PerformData performData)
	{
		base.OnDisable(performData);
		RemoveEventListener(performData, 43);
		RemoveEventListener(performData, 59);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == Target.model.dynamicId && beforeDamageParam.Type == DamageType.SkillDamage)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			int num = Mathf.RoundToInt((float)(Target.model.GetOrigin(AttributeType.Destroy) * _changeDestroyPercent) * 0.01f);
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) += num;
			if (beforeDamageParam.Target.model.isBigUnit)
			{
				previewUnit.TargetDefenseChangePercent = -_calcDefensePercent;
			}
		}
	}

	private void OnAfterDamage(int id, IParam param)
	{
		OnAfterDamageEventParam onAfterDamageEventParam = param as OnAfterDamageEventParam;
		if (onAfterDamageEventParam.attacker == null || onAfterDamageEventParam.attacker.model.dynamicId != Target.model.dynamicId || onAfterDamageEventParam.damageType != DamageType.SkillDamage || onAfterDamageEventParam.target.model.isBigUnit)
		{
			return;
		}
		SkillSearchUnitAroundPos skillSearchUnitAroundPos = new SkillSearchUnitAroundPos(1, isManhattan: false);
		List<int> list = skillSearchUnitAroundPos.OnSearch(onAfterDamageEventParam.target.model.pos);
		if (list.Count == 0)
		{
			return;
		}
		List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
		foreach (int item in list)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item);
			if (unitCtrl.model.IsEnemyForce(Target.model) && unitCtrl.model.ArmyTypes.Contains(ArmyType.Land))
			{
				list2.Add(unitCtrl);
			}
		}
		if (list2.Count != 0)
		{
			HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
			battleData.Init(Target, list2, "hitSplash", isRepair: false);
			onAfterDamageEventParam.PerformData.AppendPerform(battleData);
			PreviewUnit previewUnit = onAfterDamageEventParam.PerformData.PreviewUnits.get_Item(Target.model.dynamicId);
			previewUnit.AttributeDic.set_Item(AttributeType.ForcePercent, (float)_splashForcePercent);
			for (int i = 0; i < list2.Count; i++)
			{
				RawSplashAttackCommand.CreateAndExcute(onAfterDamageEventParam.PerformData, onAfterDamageEventParam.attacker, list2.get_Item(i), needTimelineEvent: true, string.Empty);
			}
		}
	}
}
