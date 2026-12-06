using System.Collections.Generic;

public class Skill40038Buff : PassiveSkillCtrl, IPassiveSkillCD
{
	private int _distance;

	private int _unitCount;

	private int _statusCount;

	private int _specialUnitID;

	private SkillCDCtrl _cdCtrl;

	private List<BaseUnitCtrl> _result = new List<BaseUnitCtrl>();

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_unitCount = int.Parse(_skill.skBase.SkillParameter[1]);
		_statusCount = int.Parse(_skill.skBase.SkillParameter[2]);
		_specialUnitID = int.Parse(_skill.skBase.SkillParameter[3]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(10, OnBattleTurnBegin, this);
		_cdCtrl = new SkillCDCtrl();
		_cdCtrl.Init(_dynamicId, skill);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 10);
	}

	private void OnBattleTurnBegin(int id, IParam param)
	{
		if (_cdCtrl.CooldownRound > 0)
		{
			return;
		}
		BattleTurnEvtParam battleTurnEvtParam = param as BattleTurnEvtParam;
		if (battleTurnEvtParam.turn != _unit.model.unitForce)
		{
			return;
		}
		_result.Clear();
		List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce, exceptBlock: true);
		for (int i = 0; i < allAliveUnitByType.Count; i++)
		{
			BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
			if (baseUnitCtrl.model.ArmyTypes.Contains(ArmyType.Land) && _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) <= _distance)
			{
				_result.Add(baseUnitCtrl);
			}
		}
		for (int j = 0; j < _result.Count; j++)
		{
			List<BaseSkillStatus> canDisperseStatus = _result.get_Item(j).BuffContainer.GetCanDisperseStatus(isPositive: false);
			if (canDisperseStatus.Count > 0)
			{
				break;
			}
			if (j == _result.Count - 1)
			{
				return;
			}
		}
		BaseUnitCtrl unitCtrlByCardId = UnitManager.Inst.GetUnitCtrlByCardId(_specialUnitID);
		if (_result.Contains(unitCtrlByCardId))
		{
			_result.Remove(unitCtrlByCardId);
			RandomTargetStatus(battleTurnEvtParam, unitCtrlByCardId, 2);
		}
		_result.Remove(_unit);
		RandomTargetStatus(battleTurnEvtParam, _unit, _statusCount);
		if (_result.Count <= _unitCount)
		{
			for (int k = 0; k < _result.Count; k++)
			{
				RandomTargetStatus(battleTurnEvtParam, _result.get_Item(k), _statusCount);
			}
		}
		else
		{
			for (int l = 0; l < _unitCount; l++)
			{
				ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(battleTurnEvtParam.PerformData);
				int randomInt = probabilityTriggerData.GetRandomInt(0, _result.Count);
				RandomTargetStatus(battleTurnEvtParam, _result.get_Item(randomInt), _statusCount);
				_result.RemoveAt(randomInt);
			}
		}
		RawTriggerCommand.CreateAndExcute(battleTurnEvtParam.PerformData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
	}

	private void RandomTargetStatus(BattleTurnEvtParam data, BaseUnitCtrl target, int _statusCount)
	{
		List<BaseSkillStatus> canDisperseStatus = target.BuffContainer.GetCanDisperseStatus(isPositive: false);
		if (canDisperseStatus.Count == 0)
		{
			return;
		}
		if (canDisperseStatus.Count <= _statusCount)
		{
			for (int i = 0; i < canDisperseStatus.Count; i++)
			{
				RawRemoveBuffCommand.CreateAndExcute(data.PerformData, target, null, canDisperseStatus.get_Item(i).StatusId);
			}
			return;
		}
		for (int j = 0; j < _statusCount; j++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data.PerformData);
			int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
			RawRemoveBuffCommand.CreateAndExcute(data.PerformData, target, null, canDisperseStatus.get_Item(j).StatusId);
			canDisperseStatus.RemoveAt(randomInt);
		}
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		_cdCtrl.AfterSkillTrigger();
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		_cdCtrl.SetSkillReady();
	}

	public SkillCDCtrl GetCDCtrl()
	{
		return _cdCtrl;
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
		_skillEventListener.RawRemoveListener(performData, 10);
	}

	public override void Clear()
	{
		base.Clear();
		_cdCtrl.Clear();
		_skillEventListener.Clear();
	}
}
