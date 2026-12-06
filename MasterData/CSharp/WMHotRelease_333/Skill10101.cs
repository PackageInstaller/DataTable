using System.Collections.Generic;
using UnityEngine;

public class Skill10101 : ActiveSkillCtrl
{
	private int _totalForcePercent = 100;

	private int _addDamage;

	private int _lightAddPercent;

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		base.Init(skill, unit);
		_totalForcePercent = int.Parse(skill.skBase.SkillParameter[0]);
		if (SkillInfo.Lv > 1)
		{
			_addDamage = int.Parse(skill.skBase.SkillParameter[1]);
			BattleEventSystem.Inst.AddEventListener(43, OnBeforeDamage, this);
		}
		if (SkillInfo.Lv > 3)
		{
			_lightAddPercent = int.Parse(skill.skBase.SkillParameter[2]);
		}
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		if (targets.Count == 0)
		{
			return;
		}
		int forcePercent = Mathf.FloorToInt((float)_totalForcePercent * 1f / (float)targets.Count);
		List<BaseUnitCtrl> list = new List<BaseUnitCtrl>();
		List<BaseUnitCtrl> list2 = new List<BaseUnitCtrl>();
		foreach (BaseUnitCtrl target in targets)
		{
			if (target.model.ArmyTypes.Contains(ArmyType.Air))
			{
				list.Add(target);
			}
			else
			{
				list2.Add(target);
			}
		}
		_phaseList.Add("Phase_ready");
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		if (list.Count == 0 || list2.Count == 0)
		{
			if (list.Count > 0)
			{
				_phaseList.Add("Phase_1");
			}
			else
			{
				_phaseList.Add("Phase_2");
			}
			RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), skillPerform, damageType, _phaseList);
			_phaseList.Clear();
			GetGridBombPerformData(data, targets);
			if (targets.Count > 1)
			{
				HitEffectData battleData = BattleDataPool.Inst.GetBattleData<HitEffectData>();
				battleData.Init(_unit, targets, "hit", isRepair: false);
				data.AppendPerform(battleData);
			}
			DamageCheck.GetSkillFieldDamageData(data, _unit, targets, forcePercent, 0, SkillInfo.ID);
		}
		else
		{
			_phaseList.Add("Phase_3");
			RawPlayTimeLineCommand.CreateAndExcute(data, _unit, targets.get_Item(0), skillPerform, damageType, _phaseList);
			_phaseList.Clear();
			GetGridBombPerformData(data, list);
			HitEffectData battleData2 = BattleDataPool.Inst.GetBattleData<HitEffectData>();
			battleData2.Init(_unit, list, "hit", isRepair: false);
			data.AppendPerform(battleData2);
			DamageCheck.GetSkillFieldDamageData(data, _unit, list, forcePercent, 0, SkillInfo.ID);
			GetGridBombPerformData(data, list2);
			HitEffectData battleData3 = BattleDataPool.Inst.GetBattleData<HitEffectData>();
			battleData3.Init(_unit, list2, "hit", isRepair: false);
			data.AppendPerform(battleData3);
			DamageCheck.GetSkillFieldDamageData(data, _unit, list2, forcePercent, 0, SkillInfo.ID);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
	}

	private void OnBeforeDamage(int id, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && beforeDamageParam.Type == DamageType.SkillDamage && beforeDamageParam.SkillId == SkillInfo.ID && beforeDamageParam.Target.model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.IsEnemyForce(beforeDamageParam.Target.model))
		{
			PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(beforeDamageParam.AttackerId);
			if (_addDamage > 0 && beforeDamageParam.Target.model.ArmySpecify == ArmySpecify.Heavy)
			{
				previewUnit.DamageChangePercent += _addDamage;
			}
			if (_lightAddPercent > 0 && beforeDamageParam.Target.model.ArmySpecify == ArmySpecify.Light)
			{
				previewUnit.DamageChangePercent += _lightAddPercent;
			}
		}
	}

	public override void Clear()
	{
		base.Clear();
		if (SkillInfo.Lv > 1)
		{
			BattleEventSystem.Inst.RemoveEventListener(43, OnBeforeDamage, this);
		}
	}
}
