using System.Collections.Generic;
using UnityEngine;

public class Skill10164 : ActiveSkillCtrl
{
	private int _forcePercent = 180;

	private int _destroySubPercent = 30;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_forcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		_destroySubPercent = int.Parse(skill.skBase.SkillParameter[1]);
		BattleEventSystem.Inst.AddEventListener(49, OnBeforePerformCheck, this);
		BattleEventSystem.Inst.AddEventListener(43, OnBeforeDamage, this);
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		RawPlayTimeLineCommand.CreateAndExcute(data, _unit, null, GetTimelineName(SkillInfo), DamageType.SkillDamage);
		GetGridBombPerformData(data, targets);
		HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
		battleData.Init(_unit, targets, "hit", isRepair: false);
		data.AppendPerform(battleData);
		int num = _forcePercent + Mathf.FloorToInt((float)(int)_unit.model.Armor / (float)(int)_unit.model.MaxArmor * 100f);
		int forcePercent = Mathf.FloorToInt((float)num / (float)targets.Count);
		DamageCheck.GetSkillFieldDamageData(data, _unit, targets, forcePercent, 0, SkillInfo.ID);
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnBeforePerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (SkillInfo.ID == skillCheckParam.SkillInfo.ID)
			{
				RawAddBuffCommand.CreateAndExcute(performCheckParam.PerformData, _unit, _unit, SkillInfo.skBase.BuffData.get_Item(0));
			}
		}
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && beforeDamageParam.Type == DamageType.SkillDamage && beforeDamageParam.SkillId == SkillInfo.ID)
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			int origin = _unit.model.GetOrigin(AttributeType.Destroy);
			int num = Mathf.FloorToInt((float)(origin * _destroySubPercent) * 0.01f);
			previewUnit.AttributeDic.get_Item(AttributeType.Destroy) -= num;
		}
	}

	protected override void CheckAddBuff(PerformData data, List<BaseUnitCtrl> targets)
	{
	}

	public override void Clear()
	{
		base.Clear();
		BattleEventSystem.Inst.RemoveEventListener(49, OnBeforePerformCheck, this);
		BattleEventSystem.Inst.RemoveEventListener(43, OnBeforeDamage, this);
	}
}
