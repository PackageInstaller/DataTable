using System.Collections.Generic;
using UnityEngine;

public class Skill40240 : PassiveSkillCtrl
{
	private SkillEventListener _skillEventListener;

	private int[] _debuffArr = new int[3] { 20, 119, 116 };

	private int _addPercent = 6;

	private int _threshold = 70;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addPercent = int.Parse(_skill.skBase.SkillParameter[0]);
		_threshold = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(81, OnBeforeAddStatus, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(46, OnFirstStrikeCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 81);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 46);
	}

	private void OnBattleRound(int id, IParam param)
	{
		BattleRoundEvtParam battleRoundEvtParam = param as BattleRoundEvtParam;
		List<int> list = new List<int>();
		int[] debuffArr = _debuffArr;
		foreach (int num in debuffArr)
		{
			if (!_unit.BuffContainer.CheckHadBuff(num))
			{
				list.Add(num);
			}
		}
		if (list.Count == 0)
		{
			list.AddRange(_debuffArr);
		}
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleRoundEvtParam.PerformData);
		int num2 = list.get_Item(probabilityTriggerData.GetRandomInt(0, list.Count));
		int num3 = -1;
		for (int j = 0; j < _debuffArr.Length; j++)
		{
			if (_debuffArr[j] == num2)
			{
				num3 = j;
				break;
			}
		}
		if (num3 != -1)
		{
			StatusData status = _skill.skBase.BuffData.get_Item(num3);
			RawAddBuffCommand.CreateAndExcute(battleRoundEvtParam.PerformData, _unit, _unit, status);
		}
		else
		{
			Debug.LogError("error in Skill40240");
		}
	}

	private void OnBeforeAddStatus(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _dynamicId)
		{
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(onStatusAddParam.StatusId);
			if (!skillStatusInfo.IsPositive && !_unit.BuffContainer.CheckHadBuff(onStatusAddParam.StatusId))
			{
				int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.WeaponForce) * _addPercent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _dynamicId, _unit, AttributeType.WeaponForce, changeValue);
				int changeValue2 = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.MotorValue) * _addPercent) * 0.01f);
				RawChangeAttributeCommand.CreateAndExcute(onStatusAddParam.PerformData, _dynamicId, _unit, AttributeType.MotorValue, changeValue2);
			}
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _dynamicId)
		{
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(onStatusEndParam.StatusId);
			if (!skillStatusInfo.IsPositive)
			{
				int changeValue = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.WeaponForce) * _addPercent) * 0.01f);
				RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _dynamicId, _unit, AttributeType.WeaponForce, changeValue);
				int changeValue2 = Mathf.FloorToInt((float)(_unit.model.GetOrigin(AttributeType.MotorValue) * _addPercent) * 0.01f);
				RawRevertAttributeCommand.CreateAndExcute(onStatusEndParam.PerformData, _dynamicId, _unit, AttributeType.MotorValue, changeValue2);
			}
		}
	}

	private void OnFirstStrikeCheck(int id, IParam param)
	{
		FirstStrikeCheckParam firstStrikeCheckParam = param as FirstStrikeCheckParam;
		if (firstStrikeCheckParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			int num = (int)_unit.model.MaxArmor + (int)_unit.model.MaxHp;
			int num2 = (int)_unit.model.Armor + (int)_unit.model.Hp;
			if (num2 * 100 / num < _threshold && WeaponSelectAndAttackHelper.CheckTargetIsValid(_unit, firstStrikeCheckParam.Attacker, firstStrikeCheckParam.Attacker.model.pos, attackBack: true))
			{
				firstStrikeCheckParam.PerformData.IsFirstStrike = true;
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 81);
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 46);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
