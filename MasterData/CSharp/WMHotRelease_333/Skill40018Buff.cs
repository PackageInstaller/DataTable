using System.Collections.Generic;

public class Skill40018Buff : PassiveSkillCtrl
{
	private int _distance;

	private int _removeStatusCount = 1;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_removeStatusCount = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.Type != PerformProcessType.Skill || battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId != _unit.model.dynamicId)
		{
			return;
		}
		SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
		if (_unit.model.CommandSkill != null && skillCheckParam.SkillInfo.ID == _unit.model.CommandSkill.ID)
		{
			return;
		}
		List<GridVector> list;
		if (_skill.Lv == 2)
		{
			list = GridVectorHelper.GetSudokuGrids(_distance, _unit.model.pos);
		}
		else
		{
			list = GridVectorHelper.GetRangeGrids(_distance, _unit.model.pos);
			list.Add(_unit.model.pos);
		}
		for (int i = 0; i < _skill.skBase.BuffData.Count; i++)
		{
			for (int j = 0; j < list.Count; j++)
			{
				MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(list.get_Item(j));
				if (byPos != null && byPos.data.isAttackRange)
				{
					RawAddBuffCommand.CreateAndExcute(battleUnitActEndAddBuff.PerformData, _unit, byPos, _skill.skBase.BuffData.get_Item(i));
					if (byPos.hasUnit && IsCharacterLandUnit(byPos.curUnit))
					{
						BaseUnitCtrl unitCtrl = UnitManager.Inst.GetUnitCtrl(byPos.curUnit.dynamicId);
						RandomRemoveStatus(battleUnitActEndAddBuff.PerformData, unitCtrl);
					}
				}
			}
		}
	}

	private bool IsCharacterLandUnit(BaseUnitModel model)
	{
		return !_unit.model.IsEnemyForce(model) && model.ArmyTypes.Contains(ArmyType.Land);
	}

	private void RandomRemoveStatus(PerformData data, BaseUnitCtrl target)
	{
		List<BaseSkillStatus> canDisperseStatus = target.BuffContainer.GetCanDisperseStatus(isPositive: false);
		if (canDisperseStatus == null || canDisperseStatus.Count == 0)
		{
			return;
		}
		int count = canDisperseStatus.Count;
		if (count <= _removeStatusCount)
		{
			for (int i = 0; i < count; i++)
			{
				if (canDisperseStatus.get_Item(i).GetCanDisperse())
				{
					RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(i).StatusId);
				}
			}
			return;
		}
		for (int j = 0; j < _removeStatusCount; j++)
		{
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(data);
			int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
			RawRemoveBuffCommand.CreateAndExcute(data, target, null, canDisperseStatus.get_Item(randomInt).StatusId);
			canDisperseStatus.RemoveAt(randomInt);
		}
	}

	public override void Disable(PerformData performData)
	{
		base.Disable(performData);
		_skillEventListener.RawRemoveListener(performData, 85);
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
