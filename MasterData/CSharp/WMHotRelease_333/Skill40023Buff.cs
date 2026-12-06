using UnityEngine;

public class Skill40023Buff : PassiveSkillCtrl
{
	private int _count;

	private int _hpPercent;

	private int _distanceCount;

	private int _probability;

	private SkillCounter _distanceCounter;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_count = int.Parse(_skill.skBase.SkillParameter[0]);
		_hpPercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_distanceCount = int.Parse(_skill.skBase.SkillParameter[2]);
		_probability = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(67, OnStatusAdd, this);
		_skillEventListener.AddEventInfo(68, OnStatusEnd, this);
		_skillEventListener.AddEventInfo(3, OnUnitReachGrid, this);
		_skillEventListener.AddEventInfo(1, OnUnitHPAndArmorChange, this);
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		_distanceCounter = SkillComponentManager.Inst.GetComponent<SkillCounter>();
		_distanceCounter.SetTimes(0);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 67);
		_skillEventListener.RawAddListener(performData, 68);
		_skillEventListener.RawAddListener(performData, 3);
		_skillEventListener.RawAddListener(performData, 1);
		_skillEventListener.RawAddListener(performData, 85);
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 67);
		_skillEventListener.RawRemoveListener(performData, 68);
		_skillEventListener.RawRemoveListener(performData, 3);
		_skillEventListener.RawRemoveListener(performData, 1);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	private void OnStatusAdd(int id, IParam param)
	{
		OnStatusAddParam onStatusAddParam = param as OnStatusAddParam;
		if (!(onStatusAddParam.Target == null) && onStatusAddParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(onStatusAddParam.StatusId);
			if (!skillStatusInfo.IsPositive && !_unit.BuffContainer.CheckHadBuff(170) && _unit.BuffContainer.GetIsPositiveStatus(isPositive: false).Count >= _count)
			{
				StatusData status = _skill.skBase.BuffData.get_Item(0);
				RawAddBuffCommand.CreateAndExcute(onStatusAddParam.PerformData, _unit, _unit, status);
			}
		}
	}

	private void OnStatusEnd(int id, IParam param)
	{
		OnStatusEndParam onStatusEndParam = param as OnStatusEndParam;
		if (!(onStatusEndParam.Target == null) && onStatusEndParam.Target.model.dynamicId == _unit.model.dynamicId)
		{
			SkillStatusInfo skillStatusInfo = SkillStatusInfoCache.inst.Get(onStatusEndParam.StatusId);
			if (!skillStatusInfo.IsPositive)
			{
				CheckRemoveBuff(onStatusEndParam.PerformData);
			}
		}
	}

	private void OnUnitHPAndArmorChange(int id, IParam param)
	{
		UnitHpAndArmorChangeEvtParam unitHpAndArmorChangeEvtParam = param as UnitHpAndArmorChangeEvtParam;
		if (unitHpAndArmorChangeEvtParam.DynamicId == _dynamicId && unitHpAndArmorChangeEvtParam.NewHp != unitHpAndArmorChangeEvtParam.OldHp)
		{
			int num = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _hpPercent) * 0.01f);
			if (unitHpAndArmorChangeEvtParam.OldHp >= num && unitHpAndArmorChangeEvtParam.NewHp < num)
			{
				StatusData status = _skill.skBase.BuffData.get_Item(0);
				RawAddBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, _unit, status);
			}
			else if (unitHpAndArmorChangeEvtParam.OldHp < num && unitHpAndArmorChangeEvtParam.NewHp >= num && _unit.BuffContainer.CheckHadBuff(170) && _unit.BuffContainer.GetIsPositiveStatus(isPositive: false).Count < _count)
			{
				StatusData statusData = _skill.skBase.BuffData.get_Item(0);
				RawRemoveBuffCommand.CreateAndExcute(unitHpAndArmorChangeEvtParam.PerformData, _unit, null, statusData.Id);
			}
		}
	}

	private void OnUnitReachGrid(int id, IParam param)
	{
		BattleReachGridEvtParam battleReachGridEvtParam = param as BattleReachGridEvtParam;
		if (battleReachGridEvtParam.dynamicId == _dynamicId && battleReachGridEvtParam.isChangePos && _distanceCounter.GetCounterTimes() <= _distanceCount)
		{
			int value = battleReachGridEvtParam.toPos.ManhattanDistanceTo(battleReachGridEvtParam.leavePos);
			_distanceCounter.RawChangeCount(battleReachGridEvtParam.PerformData, isSet: false, value);
		}
	}

	private void OnAfterActedAddBuff(int eventId, IParam param)
	{
		if (_distanceCounter.GetCounterTimes() <= _distanceCount)
		{
			return;
		}
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type == PerformProcessType.AttackBack || battleUnitActEndAddBuff.Type == PerformProcessType.SkillBack)
		{
			return;
		}
		BaseUnitCtrl processAttacker = battleUnitActEndAddBuff.ProcessAttacker;
		if (processAttacker.model.dynamicId == _unit.model.dynamicId)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleUnitActEndAddBuff.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(_probability))
			{
				StatusData status = _skill.skBase.BuffData.get_Item(1);
				RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, _unit, status);
			}
		}
	}

	private void CheckRemoveBuff(PerformData performData)
	{
		if (_unit.BuffContainer.CheckHadBuff(170))
		{
			int num = 0;
			if (_unit.BuffContainer.GetIsPositiveStatus(isPositive: false).Count < _count)
			{
				num++;
			}
			int num2 = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _hpPercent) * 0.01f);
			if ((int)_unit.model.Hp >= num2)
			{
				num++;
			}
			if (num == 2)
			{
				StatusData statusData = _skill.skBase.BuffData.get_Item(0);
				RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, statusData.Id);
			}
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		if (_unit.BuffContainer.CheckHadBuff(170))
		{
			StatusData statusData = _skill.skBase.BuffData.get_Item(0);
			RawRemoveBuffCommand.CreateAndExcute(performData, _unit, null, statusData.Id);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		if (_unit.BuffContainer.GetIsPositiveStatus(isPositive: false).Count >= _count)
		{
			StatusData status = _skill.skBase.BuffData.get_Item(0);
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, status);
			return;
		}
		int num = Mathf.FloorToInt((float)((int)_unit.model.MaxHp * _hpPercent) * 0.01f);
		if ((int)_unit.model.Hp < num)
		{
			StatusData status2 = _skill.skBase.BuffData.get_Item(0);
			RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, status2);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
		SkillComponentManager.Inst.ClearComponent(_distanceCounter);
	}
}
