using System.Collections.Generic;
using UnityEngine;

public class Skill40152 : PassiveSkillCtrl
{
	private float _eachAddPercent = 30f;

	private int _maxLayer = 5;

	private SkillCounter _layerCounter;

	private float _baseForce;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_eachAddPercent = float.Parse(_skill.skBase.SkillParameter[0]);
		_maxLayer = int.Parse(_skill.skBase.SkillParameter[1]);
		if (GameCtrl.inst.MapInfo.climate == Climate.Frigid)
		{
			_eachAddPercent *= 2f;
		}
		_baseForce = _unit.model.GetOrigin(AttributeType.WeaponForce);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(0, OnBattleRound, this);
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
		_layerCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_layerCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
		_skillEventListener.RawAddListener(performData, 0);
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnBattleRound(int id, IParam param)
	{
		if (_layerCounter.GetCounterTimes() < _maxLayer)
		{
			if (_layerCounter.GetCounterTimes() > 0)
			{
				int originChangeVal = Mathf.FloorToInt(_baseForce * (float)_layerCounter.GetCounterTimes() * _eachAddPercent * 0.01f);
				SetUnitAttribute.RevertAttributeChange(_unit, AttributeType.WeaponForce, originChangeVal, _unit.model.dynamicId);
			}
			_layerCounter.SetTimes(_layerCounter.GetCounterTimes() + 1);
			int changeVal = Mathf.FloorToInt(_baseForce * (float)_layerCounter.GetCounterTimes() * _eachAddPercent * 0.01f);
			SetUnitAttribute.ChangeAttribute(_unit, AttributeType.WeaponForce, changeVal, _unit.model.dynamicId);
		}
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || performCheckParam.Type != PerformProcessType.Skill || _layerCounter.GetCounterTimes() == 0)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		bool flag = false;
		List<SkillInfo> activeSkill = _unit.model.ActiveSkill;
		for (int i = 0; i < activeSkill.Count; i++)
		{
			if (activeSkill.get_Item(i).ID == skillCheckParam.SkillInfo.ID)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			int changeValue = Mathf.FloorToInt(_baseForce * (float)_layerCounter.GetCounterTimes() * _eachAddPercent * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performCheckParam.PerformData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, changeValue);
			_layerCounter.RawChangeCount(performCheckParam.PerformData, isSet: true, 0);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, _skill.skBase.BuffData.get_Item(0).Id);
		if (_layerCounter.GetCounterTimes() > 0)
		{
			int changeValue = Mathf.FloorToInt(_baseForce * (float)_layerCounter.GetCounterTimes() * _eachAddPercent * 0.01f);
			RawRevertAttributeCommand.CreateAndExcute(performData, _unit.model.dynamicId, _unit, AttributeType.WeaponForce, changeValue);
			_layerCounter.RawChangeCount(performData, isSet: true, 0);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 0);
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_layerCounter.Clear();
	}
}
