using System.Collections.Generic;
using UnityEngine;

public class Skill45262 : PassiveSkillCtrl
{
	private int _statusId = 478;

	private int _addBuffPercentage;

	private int _distance;

	private int _recoverPercent;

	private SkillEventListener _skillEventListener;

	private SkillSearchUnitAroundPos _searchComponent;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_addBuffPercentage = int.Parse(_skill.skBase.SkillParameter[0]);
		_distance = int.Parse(_skill.skBase.SkillParameter[1]);
		_recoverPercent = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(43, OnBeforeDamage, this);
		_skillEventListener.AddEventInfo(15, OnUnitActEnd, this);
		_searchComponent = new SkillSearchUnitAroundPos(_distance, isManhattan: true);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 43);
		_skillEventListener.RawAddListener(performData, 15);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnBeforeDamage(int eventId, IParam param)
	{
		BeforeDamageParam beforeDamageParam = param as BeforeDamageParam;
		if (beforeDamageParam.AttackerId == _unit.model.dynamicId && (beforeDamageParam.Type == DamageType.AttackDamage || beforeDamageParam.Type == DamageType.AttackBackDamage))
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(beforeDamageParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_addBuffPercentage))
			{
				PreviewUnit previewUnit = beforeDamageParam.PerformData.PreviewUnits.get_Item(_unit.model.dynamicId);
				previewUnit.DamageAppendBuff.Add(_skill.skBase.BuffData.get_Item(1));
			}
		}
	}

	public void OnUnitActEnd(int id, IParam param)
	{
		BattleUnitActEndEvtParam battleUnitActEndEvtParam = param as BattleUnitActEndEvtParam;
		if (battleUnitActEndEvtParam.dynamicId != _dynamicId)
		{
			return;
		}
		int num = 0;
		List<int> list = _searchComponent.OnSearch(_unit.model.pos);
		foreach (int item in list)
		{
			BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(item);
			if (!unitCtrl.model.IsDead && UnitForcesManager.Inst.IsEnemy(unitCtrl.model.unitForce, _unit.model.unitForce) && unitCtrl.BuffContainer.CheckHadBuff(_statusId))
			{
				num++;
			}
		}
		if (num != 0)
		{
			StatusData statusData = new StatusData(_skill.skBase.BuffData.get_Item(2));
			statusData.Layer = num;
			RawAddBuffCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, _unit, statusData);
			int value = Mathf.FloorToInt((float)((int)_unit.model.MaxArmor * _recoverPercent) * 0.01f * (float)num);
			RawPassiveRepairCommand.CreateAndExcute(battleUnitActEndEvtParam.PerformData, _unit, _unit, value, onlyArmor: true);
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
		_skillEventListener.RawRemoveListener(performData, 43);
		_skillEventListener.RawRemoveListener(performData, 15);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
