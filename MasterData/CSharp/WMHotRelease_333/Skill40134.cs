public class Skill40134 : PassiveSkillCtrl
{
	private int _probabilityEachGrid = 15;

	private int _addForcePercent = 50;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_probabilityEachGrid = int.Parse(_skill.skBase.SkillParameter[0]);
		_addForcePercent = int.Parse(_skill.skBase.SkillParameter[1]);
		_skillEventListener = SkillComponentManager.Inst.GetComponent<SkillEventListener>();
		_skillEventListener.AddEventInfo(50, OnAfterPerformCheck, this);
		if (skill.Lv == 2)
		{
			_skillEventListener.AddEventInfo(85, OnAfterActedAddBuff, this);
		}
	}

	public override void Start(PerformData performData)
	{
		base.Start(performData);
		_skillEventListener.RawAddListener(performData, 50);
		if (_skill.Lv == 2)
		{
			_skillEventListener.RawAddListener(performData, 85);
		}
	}

	private void OnAfterPerformCheck(int eventId, IParam param)
	{
		PerformCheckParam performCheckParam = param as PerformCheckParam;
		if (performCheckParam.Type != PerformProcessType.Attack)
		{
			return;
		}
		AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
		BaseUnitCtrl target = attackCheckParam.Target;
		if (performCheckParam.ProcessAttacker.model.dynamicId == _unit.model.dynamicId && !target.model.IsDead && (int)target.model.Hp > 0)
		{
			int num = _probabilityEachGrid * _unit.model.OriginPos.ManhattanDistanceTo(_unit.model.pos);
			ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(performCheckParam.PerformData);
			if (probabilityTriggerData.GetIsTriggerByProbability(num))
			{
				RawAttackCommand.CreateAndExcute(performCheckParam.PerformData, _unit, target, _addForcePercent, DamageType.AttackDamage, string.Empty, needCheckTargetDead: true);
			}
		}
	}

	private void OnAfterActedAddBuff(int id, IParam param)
	{
		BattleUnitActEndAddBuff battleUnitActEndAddBuff = param as BattleUnitActEndAddBuff;
		if (battleUnitActEndAddBuff.ProcessAttacker.model.dynamicId == _dynamicId && battleUnitActEndAddBuff.Type == PerformProcessType.Skill)
		{
			SkillCheckParam skillCheckParam = battleUnitActEndAddBuff.CheckParm as SkillCheckParam;
			if (skillCheckParam.SkillInfo.ID == 10102 && skillCheckParam.SkillTargets.get_Item(0).model.IsDead)
			{
				EnterExtraActionParam enterExtraActionParam = new EnterExtraActionParam();
				enterExtraActionParam.Attacker = _unit;
				battleUnitActEndAddBuff.PerformData.AddExtraAction(BattleStateType.ExtraActionPerformState, enterExtraActionParam);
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
		if (_skill.Lv == 2)
		{
			_skillEventListener.RawRemoveListener(performData, 85);
		}
	}

	public override void Clear()
	{
		base.Clear();
		_skillEventListener.Clear();
	}
}
