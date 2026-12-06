using System.Collections.Generic;
using UnityEngine;

public class Skill40092Buff : PassiveSkillCtrl, IDefenseAreaSkill
{
	private int _percent;

	private int _count;

	private DefenceArea _area;

	private int _distance;

	private SkillFlag _ignoreAreaLimit;

	private SkillSearchUnitAroundPos _searchComponent;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_percent = int.Parse(_skill.skBase.SkillParameter[0]);
		_count = int.Parse(_skill.skBase.SkillParameter[1]);
		_area = (DefenceArea)int.Parse(_skill.skBase.SkillParameter[2]);
		_distance = int.Parse(_skill.skBase.SkillParameter[3]);
		_searchComponent = new SkillSearchUnitAroundPos(_distance, isManhattan: true);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_ignoreAreaLimit = SkillComponentManager.Inst.GetComponent<SkillFlag>();
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void ReqairTarget(BaseUnitCtrl target, PerformData data)
	{
		if (!string.IsNullOrEmpty(_skill.skBase.skillPerform) && target.model.dynamicId == _dynamicId)
		{
			RawOnlyPerformCommand.CreateAndExcute(data, _unit, _skill.skBase.skillPerform, needInterceptPerform: false);
		}
		int value = Mathf.FloorToInt((float)((int)target.model.MaxArmor * _percent) * 0.01f);
		if ((int)target.model.Armor <= 0)
		{
			RawPassiveRepairCommand.CreateAndExcute(data, _unit, target, value, onlyArmor: true);
			if (target.model.dynamicId == _unit.model.dynamicId)
			{
				RawTriggerCommand.CreateAndExcute(data, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
			}
		}
		else
		{
			RawPassiveRepairCommand.CreateAndExcute(data, _unit, target, value, onlyArmor: true);
		}
		List<BaseSkillStatus> canDisperseStatus = target.BuffContainer.GetCanDisperseStatus(isPositive: false);
		if (canDisperseStatus == null || canDisperseStatus.Count == 0)
		{
			return;
		}
		int count = canDisperseStatus.Count;
		if (count <= _count)
		{
			for (int i = 0; i < count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(i).StatusId);
			}
			return;
		}
		for (int j = 0; j < _count; j++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
			RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(randomInt).StatusId);
			canDisperseStatus.RemoveAt(randomInt);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.view.shieldCtrl.ShowShieldRepairEffect();
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId)
		{
			CheckSelfTrigger(battleUnitActEndAddBuff);
		}
		else
		{
			CheckFriendsTrigger(battleUnitActEndAddBuff);
		}
	}

	private void CheckSelfTrigger(BattleUnitActEndAddBuff data)
	{
		if (data.Type == PerformProcessType.Idle || data.Type == PerformProcessType.Move)
		{
			ReqairTarget(_unit, data.PerformData);
		}
	}

	private void CheckFriendsTrigger(BattleUnitActEndAddBuff data)
	{
		List<int> list = _searchComponent.OnSearch(_unit.model.pos);
		if (!UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, data.ProcessAttacker.model.unitForce) && data.ProcessAttacker.model.ArmySoldier == ArmySoldier.LandTanks && data.ProcessAttacker.model.ArmySpecify == ArmySpecify.Medium && list.Contains(data.ProcessAttacker.model.dynamicId) && data.ProcessAttacker.model.dynamicId != _unit.model.dynamicId)
		{
			RawAddBuffCommand.CreateAndExcute(data.PerformData, _unit, data.ProcessAttacker, _skill.skBase.BuffData.get_Item(0));
		}
		if ((data.ProcessAttacker.model.DefenceArea == _area || _ignoreAreaLimit.GetFlag()) && !UnitForcesManager.Inst.IsEnemy(_unit.model.unitForce, data.ProcessAttacker.model.unitForce) && list.Contains(data.ProcessAttacker.model.dynamicId) && data.ProcessAttacker.model.dynamicId != _unit.model.dynamicId)
		{
			ReqairTarget(data.ProcessAttacker, data.PerformData);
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
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		_ignoreAreaLimit.Clear();
	}

	public void UnlockLimit()
	{
		_ignoreAreaLimit.SetFlag(flag: true);
	}

	public void UnlockLimitInBattle(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: true);
	}

	public void RevertLimit(PerformData performData)
	{
		_ignoreAreaLimit.RawSetFlag(performData, value: false);
	}
}
