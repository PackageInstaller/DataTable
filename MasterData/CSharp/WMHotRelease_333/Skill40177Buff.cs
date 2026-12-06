using System.Collections.Generic;

public class Skill40177Buff : PassiveSkillCtrl
{
	private int _moveRange = 1;

	private int _removeCount = 1;

	private int _distance = 1;

	private int _setUpSkill = 20100;

	private int _hideSkill = 20101;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_distance = int.Parse(_skill.skBase.SkillParameter[0]);
		_removeCount = int.Parse(_skill.skBase.SkillParameter[1]);
		_moveRange = int.Parse(_skill.skBase.SkillParameter[2]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || performCheckParam.Type != PerformProcessType.Skill)
		{
			return;
		}
		SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
		if (skillCheckParam.SkillInfo.ID == _setUpSkill)
		{
			List<BaseUnitCtrl> allAliveUnitByType = UnitManager.Inst.GetAllAliveUnitByType(_unit.model.unitForce, exceptBlock: true);
			for (int i = 0; i < allAliveUnitByType.Count; i++)
			{
				BaseUnitCtrl baseUnitCtrl = allAliveUnitByType.get_Item(i);
				if (baseUnitCtrl.model.dynamicId == _dynamicId || _unit.model.pos.ManhattanDistanceTo(baseUnitCtrl.model.pos) > _distance)
				{
					continue;
				}
				List<BaseSkillStatus> canDisperseStatus = baseUnitCtrl.BuffContainer.GetCanDisperseStatus(isPositive: false);
				if (canDisperseStatus.Count == 0)
				{
					continue;
				}
				if (canDisperseStatus.Count <= _removeCount)
				{
					for (int j = 0; j < canDisperseStatus.Count; j++)
					{
						RawRemoveBuffCommand.CreateAndExcute(performCheckParam.PerformData, baseUnitCtrl, null, canDisperseStatus.get_Item(j).StatusId);
					}
					continue;
				}
				for (int k = 0; k < _removeCount; k++)
				{
					ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(performCheckParam.PerformData);
					int randomInt = probabilityTriggerData.GetRandomInt(0, canDisperseStatus.Count);
					RawRemoveBuffCommand.CreateAndExcute(performCheckParam.PerformData, baseUnitCtrl, null, canDisperseStatus.get_Item(randomInt).StatusId);
					canDisperseStatus.RemoveAt(randomInt);
				}
			}
		}
		if (skillCheckParam.SkillInfo.ID == _hideSkill)
		{
			ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
			extraMoveEventParam.SkillId = _skill.ID;
			extraMoveEventParam.Attacker = performCheckParam.ProcessAttacker;
			extraMoveEventParam.MoveValue = _moveRange;
			performCheckParam.PerformData.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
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
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
