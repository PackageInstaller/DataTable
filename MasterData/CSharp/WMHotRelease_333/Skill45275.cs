public class Skill45275 : PassiveSkillCtrl
{
	private int _moveRange = 1;

	private int _hideSkill = 20101;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_hideSkill = int.Parse(_skill.skBase.SkillParameter[0]);
		_moveRange = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		SPGSetupData battleData = BattleDataPool.Inst.GetBattleData<SPGSetupData>();
		battleData.Unit = _unit;
		battleData.PreExcute();
		performData.AppendPerform(battleData);
		if (_unit.model.CommandSkill != null)
		{
			ChangeActiveSkillData.RawChangeActiveSkillData(performData, _unit, _unit.model.CommandSkill.ID, 20101, refreshSkilCD: false, SkillMode.Command);
		}
		_skillEventListener.RawAddListener(performData, 50);
	}

	private void OnAfterPerformCheck(int id, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && performCheckParam.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = performCheckParam.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID == _hideSkill)
			{
				ExtraMoveEventParam extraMoveEventParam = new ExtraMoveEventParam();
				extraMoveEventParam.SkillId = _skill.ID;
				extraMoveEventParam.Attacker = performCheckParam.ProcessAttacker;
				extraMoveEventParam.MoveValue = _moveRange;
				performCheckParam.PerformData.AddExtraAction(BattleStateType.ExtraMovePerformState, extraMoveEventParam);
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
		_skillEventListener.RawRemoveListener(performData, 50);
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
