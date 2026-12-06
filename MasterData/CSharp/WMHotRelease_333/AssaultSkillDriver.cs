using System;
using System.Collections.Generic;
using UnityEngine;

public class AssaultSkillDriver : AssaultSkillCtrl
{
	protected new Dictionary<string, BaseSkillLogic> _skillLogicDic = new Dictionary<string, BaseSkillLogic>();

	private bool _isField;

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
		Dictionary<string, object> driverInfo = SkillInfo.skBase.DriverInfo;
		if (driverInfo.ContainsKey("is_field"))
		{
			_isField = driverInfo.get_Item("is_field").ToString() == "1";
		}
		RangeGrids.Clear();
		RangeGrids.AddRange(SkillInfo.skBase.rangeGrids);
		Active();
	}

	public override void GetSkillPerform(PerformData data, List<BaseUnitCtrl> targets, SkillDynamicParam dynamicParam, GridVector hitPos)
	{
		SetTargets(targets);
		GetAssaultPerform(data);
	}

	protected override void GetAssaultPerform(PerformData data)
	{
		GetPhases(data, _targets, null);
		string skillPerform = SkillInfo.skBase.skillPerform;
		DamageType damageType = DamageType.SkillDamage;
		BaseUnitCtrl target = ((_targets == null || _targets.Count <= 0) ? null : _targets.get_Item(0));
		PlayTimeLineData playTimeLineData = RawPlayTimeLineCommand.CreateAndExcute(data, _unit, target, skillPerform, damageType);
		_phaseList.Clear();
		PerformMoveData battleData = BattleDataPool.Inst.GetBattleData<PerformMoveData>();
		battleData.DataType = PerformDataType.None;
		battleData.TimelineEvent = "setMove";
		battleData.BeMovedUnit = _unit;
		GridVector pos = _unit.model.pos;
		GridVector moveToPos = _moveToPos;
		battleData.SetMovePos(pos, moveToPos);
		_unit.model.UpdatePosition(moveToPos);
		data.AppendPerform(battleData);
		if (SkillInfo.skBase.NeedGridBombPerform)
		{
			GridBombPerformData battleData2 = BattleDataPool.Inst.GetBattleData<GridBombPerformData>();
			battleData2.TimelineEvent = "bombOnGrids";
			battleData2.CreateLinePathBomb(_unit, pos, moveToPos);
			data.AppendPerform(battleData2);
		}
		if (_targets.Count == 0)
		{
			return;
		}
		if (_skillLogicDic.Count > 0)
		{
			NodeInputData battleData3 = BattleDataPool.Inst.GetBattleData<NodeInputData>();
			battleData3.Attacker = _unit;
			if (_isField)
			{
				battleData3.Targets.AddRange(_targets);
			}
			else
			{
				battleData3.Target = _targets.get_Item(0);
			}
			string text = "0";
			do
			{
				text = _skillLogicDic.get_Item(text).Excute(data, battleData3);
			}
			while (!(text == "-1") && CheckNextPerformId(text));
			BattleDataPool.Inst.ClearBattleData(battleData3);
		}
		RawTimeLineFinishCommand.CreateAndExcute(data, _unit.model.dynamicId, needWaitFinish: true);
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
}
