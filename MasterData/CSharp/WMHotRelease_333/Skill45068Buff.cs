public class Skill45068Buff : PassiveSkillCtrl
{
	private int _moveValue;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_moveValue = int.Parse(_skill.skBase.SkillParameter[0]);
		unit.SetCanWalkOnTheSea(canWalkOnTheSea: true);
		unit.SetImmuneSnowfield(immune: true);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 85);
		RawAddBuffCommand.CreateAndExcute(performData, _unit, _unit, _skill.skBase.BuffData.get_Item(0));
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
			extraMoveEventParam.SkillId = _skill.ID;
			extraMoveEventParam.Attacker = _unit;
			extraMoveEventParam.MoveValue = _moveValue;
			battleUnitActEndAddBuff.PerformData.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
		}
	}

	public override void OnPause(PerformData performData)
	{
		_skillEventListener.Pause(performData);
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 0, null, finishOnTrigger: false);
		MapGridItemCtrl byPos = MapGridLayout.inst.GetByPos(_unit.model.pos);
		if (byPos.data.IsCannotStay(_unit.model))
		{
			RawUnitDeadCommand.CreateAndExcute(performData, _unit, -1, DamageType.None, forceDead: true);
		}
	}

	public override void OnContinue(PerformData performData)
	{
		_skillEventListener.Continue(performData);
		RawTriggerCommand.CreateAndExcute(performData, _unit, TriggerFrom.PassiveSkill, _skill.ID, 1, null, finishOnTrigger: false);
	}

	public override void PreExcuteTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.SetCanWalkOnTheSea(canWalkOnTheSea: false);
			_unit.SetImmuneSnowfield(immune: false);
		}
		else
		{
			_unit.SetCanWalkOnTheSea(canWalkOnTheSea: true);
			_unit.SetImmuneSnowfield(immune: true);
		}
	}

	public override void RevertTrigger(int index, TriggerParam param)
	{
		if (index == 0)
		{
			_unit.SetCanWalkOnTheSea(canWalkOnTheSea: true);
			_unit.SetImmuneSnowfield(immune: true);
		}
		else
		{
			_unit.SetCanWalkOnTheSea(canWalkOnTheSea: false);
			_unit.SetImmuneSnowfield(immune: false);
		}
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
	}
}
