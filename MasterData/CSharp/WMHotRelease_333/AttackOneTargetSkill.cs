using System;
using System.Collections.Generic;
using UnityEngine;

public class AttackOneTargetSkill : ActiveSkillCtrl
{
	protected new Dictionary<string, BaseSkillLogic> _skillLogicDic = new Dictionary<string, BaseSkillLogic>();

	public override void Init(SkillInfo skill, BaseUnitCtrl unit)
	{
		UndoCtrl.inst.Add(this);
		SkillInfo = skill;
		_unit = unit;
		if (skill.skBase.CDType == SkillCDType.CD)
		{
			CDCtrl = new SkillCDCtrl();
		}
		else if (skill.skBase.CDType == SkillCDType.Charge2)
		{
			CDCtrl = new SkillCharge2Ctrl();
		}
		else
		{
			CDCtrl = new SkillChargeCtrl();
		}
		CDCtrl.Init(_unit.model.dynamicId, skill);
		for (int i = 0; i < skill.skBase.PerformData.Count; i++)
		{
			SkillPerformData skillPerformData = skill.skBase.PerformData.get_Item(i);
			BaseSkillLogic baseSkillLogic = Activator.CreateInstance(Type.GetType(skillPerformData.SkillPerformName)) as BaseSkillLogic;
			baseSkillLogic.Init(skillPerformData, unit, null);
			_skillLogicDic.Add(skillPerformData.Id, baseSkillLogic);
		}
		for (int j = 0; j < skill.skBase.PerformPhasesData.Count; j++)
		{
			SkillPerformData skillPerformData2 = skill.skBase.PerformPhasesData.get_Item(j);
			SkillPerformLogic skillPerformLogic = Activator.CreateInstance(Type.GetType(skillPerformData2.SkillPerformName)) as SkillPerformLogic;
			skillPerformLogic.Init(skillPerformData2, unit);
			_phaseLogicDic.Add(skillPerformData2.Id, skillPerformLogic);
		}
		RangeGrids.Clear();
		RangeGrids.AddRange(SkillInfo.skBase.rangeGrids);
		Active();
	}

	public override void Active()
	{
		if (_inActiveCount > 0)
		{
			_inActiveCount--;
			if (_inActiveCount == 0)
			{
				SkillDisabled = false;
			}
		}
	}

	public override void InActive()
	{
		_inActiveCount++;
		if (_inActiveCount == 1)
		{
			SkillDisabled = true;
		}
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		GetPerform(data, targets, hitPos);
	}

	public override void GetSkillPerform(PerformData data, List<MapGridItemCtrl> targets, SkillDynamicParam dynamicParam = null)
	{
		GetPerform(data, targets);
	}

	private void GetPerform(PerformData data, List<BaseUnitCtrl> targets, GridVector hitPos)
	{
		if (_skillLogicDic.Count > 0)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = _unit;
			battleData.Target = targets.get_Item(0);
			battleData.HitPos = hitPos;
			string text = "0";
			do
			{
				text = _skillLogicDic.get_Item(text).Excute(data, battleData);
			}
			while (!(text == "-1") && CheckNextPerformId(text));
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	private void GetPerform(PerformData data, List<MapGridItemCtrl> targets)
	{
		if (_skillLogicDic.Count > 0)
		{
			NodeInputData battleData = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData.Attacker = _unit;
			battleData.GridTarget = targets.get_Item(0);
			string text = "0";
			do
			{
				text = _skillLogicDic.get_Item(text).Excute(data, battleData);
			}
			while (!(text == "-1") && CheckNextPerformId(text));
			BattleDataPool.Inst.ClearBattleData(battleData);
		}
	}

	protected new bool CheckNextPerformId(string performId)
	{
		if (!_skillLogicDic.ContainsKey(performId))
		{
			Debug.LogError("严重错误：技能" + SkillInfo.ID + "的perform_info配置错误，nextperform id " + performId + " 不存在");
			return false;
		}
		string[] nextPerform = _skillLogicDic.get_Item(performId).PerformData.NextPerform;
		for (int i = 0; i < nextPerform.Length; i++)
		{
			if (nextPerform[i] == performId)
			{
				Debug.LogError("严重错误：技能" + SkillInfo.ID + "的perform_info配置错误，nextperform id不能配置和当前一样");
				return false;
			}
		}
		return true;
	}

	public override void Clear()
	{
		base.Clear();
		foreach (KeyValuePair<string, BaseSkillLogic> item in _skillLogicDic)
		{
			item.Value.Clear();
		}
	}
}
