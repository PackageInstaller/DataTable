public class Skill40056Buff : PassiveSkillCtrl
{
	private int _probability;

	private int _count;

	private int _percent;

	private int _statusId;

	private SkillEventListener _skillEventListener;

	public override void Init(BaseUnitCtrl unit, SkillInfo skill)
	{
		base.Init(unit, skill);
		_probability = int.Parse(_skill.skBase.SkillParameter[0]);
		_count = int.Parse(_skill.skBase.SkillParameter[1]);
		_percent = int.Parse(_skill.skBase.SkillParameter[2]);
		_statusId = int.Parse(_skill.skBase.SkillParameter[3]);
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
		if (performCheckParam.Type != PerformProcessType.Attack)
		{
			return;
		}
		AttackCheckParam attackCheckParam = performCheckParam.CheckParm as AttackCheckParam;
		BaseUnitCtrl target = attackCheckParam.Target;
		if (performCheckParam.ProcessAttacker.model.dynamicId != _unit.model.dynamicId || target.model.IsDead || (int)target.model.Hp <= 0)
		{
			return;
		}
		ProbabilityTriggerData probabilityTriggerData = ProbabilityTriggerData.CreateAndExcute(performCheckParam.PerformData);
		if (probabilityTriggerData.GetIsTriggerByProbability(_probability) || target.BuffContainer.CheckHadBuff(_statusId))
		{
			for (int i = 0; i < _count; i++)
			{
				RawAttackCommand.CreateAndExcute(performCheckParam.PerformData, _unit, target, _percent, DamageType.AttackDamage, string.Empty, needCheckTargetDead: true);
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
